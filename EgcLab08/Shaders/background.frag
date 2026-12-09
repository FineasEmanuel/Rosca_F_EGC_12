#version 330 core

// Fundalul ferestrei, calculat pentru fiecare pixel (exemplu complet, sectiunea 4.4).
// gl_FragCoord.xy = pozitia pixelului in fereastra, in pixeli (0, 0 = coltul stanga-jos).
// Impartita la uResolution (latimea si inaltimea ferestrei) devine o coordonata in [0, 1].

uniform vec2 uResolution;   // dimensiunea ferestrei, in pixeli (din C#: ClientSize)
uniform bool uNightMode;    // fundal adaptat scenei de noapte

out vec4 FragColor;

void main()
{
    vec2 uv = clamp(gl_FragCoord.xy / max(uResolution, vec2(1.0)), 0.0, 1.0);

    // Degrade vertical: mai deschis sus, mai inchis jos.
    vec3 top = uNightMode ? vec3(0.025, 0.045, 0.11) : vec3(0.17, 0.20, 0.27);
    vec3 bottom = uNightMode ? vec3(0.004, 0.008, 0.025) : vec3(0.06, 0.07, 0.09);
    vec3 color = mix(bottom, top, uv.y);

    if (uNightMode)
    {
        // Stele discrete, generate procedural in fundal.
        float cell = fract(sin(dot(floor(gl_FragCoord.xy / 3.0), vec2(12.9898, 78.233))) * 43758.5453);
        float star = step(0.9985, cell) * smoothstep(0.15, 0.9, uv.y);
        color += star * vec3(0.55, 0.62, 0.85);
    }

    // Vigneta: colturile ecranului putin mai intunecate.
    float d = distance(uv, vec2(0.5));
    color *= 1.0 - 0.6 * smoothstep(0.4, 0.9, d);

    FragColor = vec4(color, 1.0);
}
