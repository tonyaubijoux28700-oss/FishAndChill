// Le ciel et la mer vus du phare (UI/LighthouseLookout), calculés à chaque image puis affichés en gros pixels.
// La houle avance vraiment (hauteur de vague + pente), en neuf tons tramés ; lune ou soleil, nuages, étoiles, chemin de lumière.
Shader "FishAndChill/Mer du phare"
{
    Properties { _MainTex ("Inutile", 2D) = "black" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float _Clock, _Hour, _Horizon, _Zoom, _DiscRadius, _Shade, _Flash, _Shift;
            float4 _Disc, _Swimmer;

            float md(float a, float b) { return a - b * floor(a / b); }
            float h2(float2 p) { p = frac(p * float2(.1031, .1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
            float n2(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3. - 2. * f);
                return lerp(lerp(h2(i), h2(i + float2(1, 0)), f.x), lerp(h2(i + float2(0, 1)), h2(i + float2(1, 1)), f.x), f.y);
            }
            float fb(float2 p) { return n2(p) * .55 + n2(p * 2.1 + 7.) * .28 + n2(p * 4.3 + 3.) * .17; }

            // Trame de 4×4 (Bayer).
            float bay(float2 p)
            {
                float2 q = float2(md(p.x, 4.), md(p.y, 4.));
                float a = md(q.x, 2.), b = md(q.y, 2.), c = floor(q.x / 2.), d = floor(q.y / 2.);
                float m1 = md(a + b, 2.) * 2. + b, m2 = md(c + d, 2.) * 2. + d;
                return (m1 * 4. + m2 + .5) / 16.;
            }

            // Jour, soir ou nuit.
            float3 S(float3 a, float3 b, float3 c) { return _Hour < .5 ? a : _Hour < 1.5 ? b : c; }

            // Hauteur de la vague.
            float hh(float2 p)
            {
                float a = _Clock * .55;
                p += float2(n2(p * .35 + a * .12), n2(p * .35 + 9. - a * .1)) * 1.1;
                return .42 * sin(p.y * 1.15 + p.x * .22 + a * 1.5) + .26 * sin(p.y * 2.3 - p.x * .55 + a * 2.1)
                    + .34 * (n2(float2(p.x * .8, p.y * 2.2) + float2(a * .5, a)) - .5) * 2.
                    + .2 * (n2(float2(p.x * 2.1, p.y * 5.) - float2(a * .6, -a * 1.4)) - .5) * 2.;
            }

            float4 frag(v2f_img i) : SV_Target
            {
                float2 p = floor(float2(i.uv.x * 960., (1. - i.uv.y) * 540.));
                float B = bay(p) - .5, wx = p.x + _Shift;
                float2 disc = _Disc.xy;
                float3 c;
                float3 top = S(float3(.20, .47, .84), float3(.20, .20, .46), float3(.025, .045, .13));
                float3 mid = S(float3(.48, .74, .95), float3(.80, .42, .45), float3(.07, .12, .28));
                float3 haze = S(float3(.83, .94, 1.), float3(1., .74, .44), float3(.20, .29, .47));
                float m = distance(p, disc);
                if (p.y < _Horizon)
                {
                    float k = (_Horizon - p.y) / _Horizon;
                    k = floor(k * 15. + B) / 15.;
                    c = k < .35 ? lerp(haze, mid, saturate(k / .35)) : lerp(mid, top, (k - .35) / .65);
                    if (_Hour > 1.5)
                    {
                        float2 sp = float2(wx, p.y), g = floor(sp / 3.);
                        float s = h2(g + 3.);
                        float2 o = floor(float2(h2(g + 1.), h2(g + 2.)) * 3.), r = sp - g * 3.;
                        if (s > .988 && abs(r.x - o.x) < .5 && abs(r.y - o.y) < .5)
                            c = lerp(c, float3(.86, .92, 1.), (s > .996 ? 1. : .55) * (.55 + .45 * sin(_Clock * 2. + s * 900.)));
                    }

                    float hal = max(0., 1. - (m - _DiscRadius) / (_DiscRadius * 2.6));
                    hal = floor(hal * 6. + B) / 6.;
                    float3 hc = S(float3(1., 1., .94), float3(1., .72, .40), float3(.46, .58, .84));
                    c += hc * hal * hal * .42;
                    if (m < _DiscRadius)
                    {
                        float2 q = (p - disc) / _DiscRadius;
                        c = S(float3(1., .99, .88), float3(1., .84, .50), float3(.95, .94, .86));
                        if (_Hour > 1.5)
                        {
                            c = lerp(c, float3(.72, .75, .78), step(.54, fb(q * 2.3 + 4.)) * .75);
                            c *= 1. - .22 * step(.85, length(q - float2(-.25, -.2)));
                            for (int j = 0; j < 4; j++)
                            {
                                float2 o = j == 0 ? float2(.35, .3) : j == 1 ? float2(-.4, .45) : j == 2 ? float2(.1, -.55) : float2(.6, -.2);
                                float d = length(q - o), r = j == 0 ? .17 : .1;
                                if (d < r) c *= .86;
                                if (abs(d - r) < .02) c *= 1.1;
                            }
                        }
                    }

                    float2 cp = float2(wx * .0065 + _Clock * .010, p.y * .024);
                    float cl = fb(cp) + .28 * fb(cp * 2.7 + 5.) - .08 * abs(p.y / _Horizon - .62) * 3., cv = cl - .70;
                    if (cv > 0.)
                    {
                        float3 a = S(float3(1., 1., 1.), float3(1., .66, .52), float3(.23, .29, .45)), b = S(float3(.80, .89, .97), float3(.62, .34, .46), float3(.12, .16, .29));
                        float3 cc = lerp(b, a, step(cv * .7, (cl - fb(cp - float2(0., .10))) * 1.2 + .05 + B * .08));
                        if (m < _DiscRadius * 3.) cc += hc * .18 * (1. - m / (_DiscRadius * 3.));
                        c = lerp(c, cc, cv > .03 ? .94 : step(0., B + .1) * .8);
                    }
                }
                else
                {
                    float dy = p.y - _Horizon + 1., z = 300. / dy;
                    float2 q = float2((wx - 480.) * z * .045, z * 7.) * _Zoom;
                    float s = (hh(q) - hh(q + float2(.12, .34 + z * .05))) * 1.3, det = smoothstep(0., 26., dy);
                    float ho = sin(q.y * .42 + _Clock * .5 + n2(q * .12) * 5.) * .30;   // seconde houle, longue
                    float fr = saturate(dy / (540. - _Horizon));
                    float3 c0 = S(float3(.03, .20, .38), float3(.10, .10, .24), float3(.012, .030, .085));
                    float3 c1 = S(float3(.05, .33, .54), float3(.24, .18, .36), float3(.030, .070, .165));
                    float3 c2 = S(float3(.12, .49, .69), float3(.48, .30, .42), float3(.065, .135, .27));
                    float3 c3 = S(float3(.34, .71, .83), float3(.88, .52, .42), float3(.14, .25, .42));
                    float3 c4 = S(float3(.78, .94, .97), float3(1., .80, .56), float3(.40, .55, .75));
                    float v = .50 + s * .62 * det + ho * det - .24 * fr + (1. - fr) * (1. - fr) * .26 + B * .10;
                    float ex = (p.x - _Swimmer.x) / 150., ey = (p.y - _Swimmer.y) / 38.;
                    v -= _Shade * .35 * exp(-ex * ex - ey * ey);   // la bête qui approche sous l'eau
                    float t5 = floor(clamp(v, 0., .999) * 9.) / 8.;
                    c = t5 < .25 ? lerp(c0, c1, t5 * 4.) : t5 < .5 ? lerp(c1, c2, t5 * 4. - 1.) : t5 < .75 ? lerp(c2, c3, t5 * 4. - 2.) : lerp(c3, c4, t5 * 4. - 3.);
                    c = lerp(haze, c, smoothstep(0., .13, fr + B * .03) * .75 + .25);

                    // Chemin de lumière sous la lune ou le soleil.
                    float mx = abs(p.x - disc.x + sin(p.y * .21 + _Clock) * 3.) / (_DiscRadius * (.55 + fr * 2.4));
                    float gg = n2(float2(q.x * 2.6, q.y * 4. + _Clock * 1.5)), thr = .40 + mx * .42 + fr * .06;
                    if (mx < 1.25 && s + gg * .9 > thr + .42) c = S(float3(1., 1., .96), float3(1., .84, .54), float3(.86, .90, .92));
                    else if (mx < 1.4 && s + gg * .8 > thr + .24) c = lerp(c, S(float3(.72, .93, 1.), float3(1., .66, .40), float3(.44, .56, .72)), .62);

                    // Un peu d'écume sur les crêtes.
                    if (n2(q * float2(.55, 1.5) + float2(0., _Clock * .25)) > .70 && s > .34 && fr > .05)
                        c = lerp(c, S(float3(.96, 1., 1.), float3(1., .86, .76), float3(.60, .71, .86)), .85);
                    if (p.y < _Horizon + 1.5) c = lerp(c, haze, .6);
                }

                c = saturate(c + _Flash * float3(.20, .34, .46));
                #ifndef UNITY_COLORSPACE_GAMMA
                c = GammaToLinearSpace(c);
                #endif
                return float4(c, 1.);
            }
            ENDHLSL
        }
    }
}
