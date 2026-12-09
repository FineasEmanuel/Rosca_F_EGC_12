using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

/// <summary>
/// Tema laboratorului 8, varianta A: piațetă noaptea, iluminată de lună, patru felinare
/// punctiforme cu atenuare și o lanternă spot legată de cameră.
/// </summary>
public sealed class NightScene : Scene
{
    private const string ToggleLamps = "felinare: aprindere/stingere în lanț";
    private const string ToggleSpot = "lanterna: pornit/oprit";

    private static readonly Vector3[] LampPositions =
    {
        new(-3.2f, 3.0f, -6.0f),
        new(-3.2f, 3.0f,  2.0f),
        new( 3.2f, 3.0f, -6.0f),
        new( 3.2f, 3.0f,  2.0f),
    };

    private readonly float[] _lampPower = new float[4];
    private readonly Tween[] _lampTweens = new Tween[4];
    private readonly SceneObject[] _bulbs = new SceneObject[4];
    private bool _lampsOn = true;
    private bool _spotOn = true;

    private Material _night = null!;
    private Mesh _cube = null!, _cylinder = null!, _sphere = null!;

    public override string Name => "tema - noapte";
    public override IEnumerable<string> ActionNames => new[] { ToggleLamps, ToggleSpot };

    public override string Status =>
        $"felinare {(_lampsOn ? "pornite" : "stinse")} | lanternă {(_spotOn ? "pornită" : "oprită")}";

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0.0f, 5.4f, 12.5f);
        CameraTarget = new Vector3(0.0f, 1.3f, -1.0f);

        input.Bind(ToggleLamps, Keys.J);
        input.Bind(ToggleSpot, Keys.T);

        _night = AddMaterial("noapte", "night.vert", "night.frag")
            .Param("uAmbientStrength", 0.0f, 0.5f, 0.16f)
            .Param("uMoonStrength", 0.0f, 1.5f, 0.38f)
            .Param("uKs", 0.0f, 1.5f, 0.55f)
            .Param("uShininess", 2.0f, 128.0f, 32.0f);

        _cube = AddMesh(Shapes.Cube());
        _cylinder = AddMesh(Shapes.Cylinder(1.0f, 1.0f, 20));
        _sphere = AddMesh(Shapes.Sphere(1.0f, 24, 16));
        Mesh floor = AddMesh(Shapes.Quad(24.0f, 20.0f));

        // Piațeta și drumul central.
        SceneObject ground = AddObject("pavaj", floor, _night);
        ground.Transform.Rotation = new Vector3(-90, 0, 0);
        ground.Transform.Position = new Vector3(0, -0.03f, -1.0f);
        ground.Tint = new Color4(0.32f, 0.36f, 0.43f, 1);

        AddBox("drum", new Vector3(0, 0.015f, -1.0f), new Vector3(5.2f, 0.035f, 15.0f),
            new Color4(0.12f, 0.14f, 0.19f, 1));
        AddBox("bordură stânga", new Vector3(-2.75f, 0.07f, -1.0f), new Vector3(0.18f, 0.14f, 15.0f),
            new Color4(0.48f, 0.49f, 0.52f, 1));
        AddBox("bordură dreapta", new Vector3(2.75f, 0.07f, -1.0f), new Vector3(0.18f, 0.14f, 15.0f),
            new Color4(0.48f, 0.49f, 0.52f, 1));

        // Clădiri joase, cu ferestre reprezentate prin panouri luminoase.
        AddBox("clădire stânga", new Vector3(-8.1f, 2.0f, -3.0f), new Vector3(4.0f, 4.0f, 10.0f),
            new Color4(0.20f, 0.23f, 0.31f, 1));
        AddBox("clădire dreapta", new Vector3(8.1f, 2.0f, -3.0f), new Vector3(4.0f, 4.0f, 10.0f),
            new Color4(0.20f, 0.23f, 0.31f, 1));
        for (int side = -1; side <= 1; side += 2)
        {
            for (int z = -6; z <= 0; z += 3)
            {
                AddBox("fereastră", new Vector3(side * 8.1f, 2.4f, z), new Vector3(0.06f, 0.85f, 1.0f),
                    new Color4(1.0f, 0.68f, 0.28f, 1));
            }
        }

        // Patru felinare: stâlp, braț, corp metalic și bec vizibil fără shader de iluminare.
        for (int i = 0; i < LampPositions.Length; i++)
        {
            Vector3 p = LampPositions[i];
            float poleX = p.X - 0.55f;
            AddCylinder("bază felinar", new Vector3(poleX, 0.18f, p.Z), new Vector3(0.24f, 0.36f, 0.24f),
                new Color4(0.16f, 0.18f, 0.22f, 1));
            AddCylinder("stâlp felinar", new Vector3(poleX, 1.58f, p.Z), new Vector3(0.075f, 2.8f, 0.075f),
                new Color4(0.12f, 0.14f, 0.18f, 1));
            AddBox("braț felinar", new Vector3(p.X - 0.27f, 2.93f, p.Z), new Vector3(0.65f, 0.09f, 0.10f),
                new Color4(0.12f, 0.14f, 0.18f, 1));
            AddBox("abajur", new Vector3(p.X, 2.83f, p.Z), new Vector3(0.42f, 0.18f, 0.38f),
                new Color4(0.25f, 0.22f, 0.16f, 1));

            _bulbs[i] = AddObject("bec felinar", _sphere);
            _bulbs[i].Transform.Position = new Vector3(p.X, 2.70f, p.Z);
            _bulbs[i].Transform.Scale = new Vector3(0.13f);
            _bulbs[i].Material = null; // becul este desenat fără iluminare
            _bulbs[i].Tint = new Color4(1.0f, 0.78f, 0.38f, 1);
            _lampPower[i] = 1.0f;
            _lampTweens[i] = Tween.Float(1.0f, 1.0f, 0.45f, Easing.EaseInOut);
        }

        // Luna este desenată ca obiect emisiv (shaderul de bază), separat de lumina direcțională.
        SceneObject moon = AddObject("lună", _sphere);
        moon.Transform.Position = new Vector3(-8.5f, 8.0f, -10.0f);
        moon.Transform.Scale = new Vector3(0.85f);
        moon.Tint = new Color4(0.78f, 0.84f, 1.0f, 1.0f);
        moon.ShowNormals = false;

        // Un obiect cu scalare neuniformă: verifică uNormalMatrix în scena temei.
        SceneObject monument = AddObject("monument", _sphere, _night);
        monument.Transform.Position = new Vector3(0, 0.72f, -7.0f);
        monument.Transform.Scale = new Vector3(0.55f, 1.25f, 0.55f);
        monument.Tint = new Color4(0.35f, 0.48f, 0.65f, 1);

        // Bănci simple pe marginea pieței.
        for (int side = -1; side <= 1; side += 2)
        {
            AddBox("șezut bancă", new Vector3(side * 4.2f, 0.55f, 1.5f), new Vector3(1.6f, 0.12f, 0.55f),
                new Color4(0.34f, 0.20f, 0.12f, 1));
            AddBox("spătar bancă", new Vector3(side * 4.2f, 0.95f, 1.75f), new Vector3(1.6f, 0.65f, 0.12f),
                new Color4(0.30f, 0.17f, 0.10f, 1));
        }
    }

    private SceneObject AddBox(string name, Vector3 position, Vector3 scale, Color4 tint)
    {
        SceneObject obj = AddObject(name, _cube, _night);
        obj.Transform.Position = position;
        obj.Transform.Scale = scale;
        obj.Tint = tint;
        return obj;
    }

    private SceneObject AddCylinder(string name, Vector3 position, Vector3 scale, Color4 tint)
    {
        SceneObject obj = AddObject(name, _cylinder, _night);
        obj.Transform.Position = position;
        obj.Transform.Scale = scale;
        obj.Tint = tint;
        return obj;
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);

        if (input.WasPressed(ToggleLamps))
        {
            _lampsOn = !_lampsOn;
            for (int i = 0; i < _lampTweens.Length; i++)
            {
                _lampTweens[i].GoTo(_lampsOn ? 1.0f : 0.0f, 0.65f);
            }
            ConsolePanel.PrintMessage(_lampsOn ? "felinarele se aprind pe rând" : "felinarele se sting pe rând");
        }
        if (input.WasPressed(ToggleSpot))
        {
            _spotOn = !_spotOn;
            ConsolePanel.PrintMessage($"lanterna: {(_spotOn ? "pornită" : "oprită")}");
        }

        // Pornirea/stingerea pe rând este decalată pentru fiecare felinar.
        for (int i = 0; i < _lampTweens.Length; i++)
        {
            float delayedDt = i == 0 || _lampTweens[i - 1].IsFinished ? dt : 0.0f;
            _lampTweens[i].Update(delayedDt);
            _lampPower[i] = _lampTweens[i].Scalar;
            float glow = 0.15f + 0.85f * _lampPower[i];
            _bulbs[i].Tint = new Color4(1.0f, 0.72f * glow, 0.30f * glow, 1.0f);
        }
    }

    public override void SetFrameUniforms(UniformSet frame)
    {
        frame.Set("uViewPos", Camera.Position);
        frame.Set("uAmbient", new Vector3(0.48f, 0.58f, 0.82f));
        frame.Set("uMoonDir", new Vector3(-0.35f, -1.0f, -0.25f).Normalized());
        frame.Set("uMoonColor", new Vector3(0.48f, 0.58f, 0.95f));
        frame.Set("uLampColor", new Vector3(1.0f, 0.70f, 0.34f));
        for (int i = 0; i < LampPositions.Length; i++)
        {
            frame.Set($"uLampPos[{i}]", LampPositions[i]);
            frame.Set($"uLampPower[{i}]", _lampPower[i]);
        }

        Vector3 spotDirection = (Camera.Target - Camera.Position).Normalized();
        frame.Set("uSpotPos", Camera.Position);
        frame.Set("uSpotDir", spotDirection);
        frame.Set("uSpotPower", _spotOn ? 1.0f : 0.0f);
        frame.Set("uSpotAngle", 22.0f);
    }

    public override IEnumerable<string> Describe()
    {
        yield return $"Obiecte        : {Objects.Count}   materiale: {Materials.Count}";
        yield return "Lună           : lumină direcțională albăstruie";
        yield return "Felinare       : 4 surse punctiforme cu atenuare";
        yield return $"Lanternă spot  : {(_spotOn ? "pornită" : "oprită")}, legată de cameră";
        yield return $"Felinare       : {(_lampsOn ? "aprinse" : "stinse")}";
    }
}
