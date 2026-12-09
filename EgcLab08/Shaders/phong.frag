#version 330 core

// Iluminarea PHONG: aceeasi formula ca in lit.vert, calculata pentru fiecare FRAGMENT,
// cu normala interpolata (sectiunea 5.2).

in vec3 vWorldPos;
in vec3 vNormal;
in vec3 vBase;

uniform vec3 uLightPos;
uniform vec3 uLightColor;
uniform vec3 uViewPos;
uniform vec3 uAttenuation;   // P6*: (kc, kl, kq); (1, 0, 0) = fara atenuare (tasta G)
uniform bool uBlinn;         // P6*: Blinn-Phong in loc de Phong (tasta B)

uniform float uKa;
uniform float uKd;
uniform float uKs;
uniform float uShininess;

out vec4 FragColor;

void main()
{
    vec3 N = normalize(vNormal);
    vec3 L = normalize(uLightPos - vWorldPos);
    vec3 V = normalize(uViewPos - vWorldPos);

    float diffuse = max(dot(N, L), 0.0);
    float distanceToLight = length(uLightPos - vWorldPos);
    float attenuation = 1.0 / (uAttenuation.x
                             + uAttenuation.y * distanceToLight
                             + uAttenuation.z * distanceToLight * distanceToLight);

    // Componenta ambientala nu depinde de distanta fata de sursa.
    vec3 color = uKa * vBase;

    // Atenuarea afecteaza difuza si speculara, nu si ambientala.
    color += attenuation * uKd * diffuse * vBase * uLightColor;

    if (diffuse > 0.0)
    {
        float specular;
        if (uBlinn)
        {
            vec3 H = normalize(L + V);
            specular = pow(max(dot(N, H), 0.0), 4.0 * uShininess);
        }
        else
        {
            vec3 R = reflect(-L, N);
            specular = pow(max(dot(R, V), 0.0), uShininess);
        }

        color += attenuation * uKs * specular * uLightColor;
    }

    FragColor = vec4(color, 1.0);
}
