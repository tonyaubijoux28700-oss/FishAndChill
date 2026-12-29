using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.PrehistoricArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// « Tuna », la anguille électrique géante de l'île Mahana, en pièces animées : nuque bombée de muscles, peau fauve couverte de taches noires
    /// comme la vraie murène javanaise, longue nageoire déchirée, gueule béante aux crocs recourbés et, au fond de la gorge, sa
    /// deuxième mâchoire. Une décharge court sous sa peau et claque entre ses crocs. Dessinée dans les mesures du corps (distance depuis le museau, écart à l'échine) puis posée sur sa vague.
    /// </summary>
    public static class TunaArt
    {
        public const int Width = 452;
        public const int Height = 216;
        private const float Length = 462f;
        private const float Hinge = 82f;

        private static readonly BodyWave Wave = new BodyWave { Center = 440f, Axis = 112f, Coil = 33f, Period = 268f, Phase = 0.5f, Girth = 124f };
        private static readonly Color Tawny = C(130, 112, 66);
        private static readonly Color Olive = C(74, 72, 44);
        private static readonly Color Blotch = C(22, 21, 20);
        private static readonly Color Belly = C(156, 142, 106);
        private static readonly Color Maw = C(112, 26, 36);
        private static readonly Color Gum = C(150, 66, 68);
        private static readonly Color Ink = C(10, 10, 12);
        private static readonly Color Glow = C(150, 238, 255);

        // Profil de la bête, en écart à l'échine.
        private static float Top(float s) => Curve(s, 0f, 6f, 3f, 12f, 9f, 16f, 22f, 18f, 36f, 21f, 50f, 28f, 66f, 39f, 84f, 48f, 102f, 50f, 124f, 45f, 160f, 36f, 220f, 30f, 300f, 24f, 360f, 17f, 410f, 10f, 446f, 4f, Length, 0.6f);
        private static float Bottom(float s) => Curve(s, 2f, -46f, 6f, -54f, 14f, -58f, 30f, -57f, 50f, -53f, 72f, -49f, 96f, -45f, 124f, -40f, 160f, -35f, 220f, -30f, 300f, -24f, 360f, -17f, 410f, -10f, 446f, -4f, Length, -0.6f);
        private static float UpperLip(float s) => Curve(s, 0f, -2f, 5f, -6.6f, 13f, -3.6f, 28f, 0.6f, 46f, 0f, 66f, -5f, Hinge, -14f);
        private static float LowerLip(float s) => Curve(s, 2f, -43f, 12f, -43f, 28f, -38f, 48f, -30f, 68f, -21f, Hinge, -14f);

        /// <summary>La découpe en pièces animées.</summary>
        public static BeastCutter Animated() => BeastCutter.Run(() => Draw());

        public static Color[,] Draw()
        {
            var p = new Color[Width, Height];
            var curve = new SerpentCurve(Wave);
            Fins(p, curve);
            Throat(p, curve, false);
            Still(p, "Nageoires et gorge");
            SecondJaw(p, curve);
            Swing(p, "Deuxième mâchoire", curve.ToImage(78f, -14f), 5f, 44f, 0.4f, 0.4f, 0f, 2f);

            // La mâchoire du bas et ses crocs, puis le corps et le crâne par-dessus.
            Throat(p, curve, true);
            Paint(p, curve, true);
            for (int i = 0; i < 13; i++)
            {
                float s = 7f + i * 5.2f;
                Fang(p, curve, s, LowerLip(s) - 1.5f, i == 1 ? 19f : i == 3 ? 14f : 7.5f + Hash(i, 4, 211) * 4f - i * 0.2f, 1f);
            }

            Hook(p, curve);
            if (Cutting)
                BeastCutter.Active.Cut(p, new BeastPart { Name = "Mâchoire", Move = BeastMove.Jaw, Pivot = curve.ToImage(Hinge, -14f), Amount = -17f, Soft = 22f, Flex = 0.42f });

            Paint(p, curve, false);
            for (int i = 0; i < 14; i++)
            {
                float s = 4f + i * 5f;
                Fang(p, curve, s, UpperLip(s) + 1.5f, i == 1 ? 21f : i == 3 ? 17f : 7.5f + Hash(i, 9, 223) * 4.4f - i * 0.2f, -1f);
            }

            Scars(p, curve);
            Barnacles(p, curve);
            Nostrils(p, curve);
            Veins(p, curve, 0, Length, false);
            Still(p, "Corps");
            Eye(p, curve);
            Still(p, "Pupille fixe");
            Discharge(p, curve);
            if (Cutting)
            {
                Still(p, "Reste");
                BeastCutter.Active.Wave = Wave;
                BeastCutter.Active.Ink = Ink;
                BeastCutter.Active.InkForce = 0.7f;
            }

            PixelArt.SelectiveOutline(p, Ink, 0.7f);
            return p;
        }

        /// <summary>
        /// Tuna tout droit, en quatre couches que <c>UI/SpyglassPainter</c> courbe et superpose quand il surgit devant le phare :
        /// 0 nageoires, gorge et deuxième mâchoire ; 1 mâchoire du bas ; 2 corps et crâne ; 3 décharge.
        /// </summary>
        public static Color[,] StrikeLayer(int layer)
        {
            var p = new Color[Width, Height];
            var curve = new SerpentCurve(new BodyWave { Center = 448f, Axis = 112f, Coil = 0f, Period = 268f, Phase = 0f, Girth = 124f });
            switch (layer)
            {
                case 0:
                    Fins(p, curve);
                    Throat(p, curve, false);
                    SecondJaw(p, curve);
                    break;
                case 1:
                    Throat(p, curve, true);
                    Paint(p, curve, true);
                    for (int i = 0; i < 13; i++)
                    {
                        float s = 7f + i * 5.2f;
                        Fang(p, curve, s, LowerLip(s) - 1.5f, i == 1 ? 19f : i == 3 ? 14f : 7.5f + Hash(i, 4, 211) * 4f - i * 0.2f, 1f);
                    }

                    Hook(p, curve);
                    break;
                default:
                    Paint(p, curve, false);
                    for (int i = 0; i < 14; i++)
                    {
                        float s = 4f + i * 5f;
                        Fang(p, curve, s, UpperLip(s) + 1.5f, i == 1 ? 21f : i == 3 ? 17f : 7.5f + Hash(i, 9, 223) * 4.4f - i * 0.2f, -1f);
                    }

                    Scars(p, curve);
                    Barnacles(p, curve);
                    Nostrils(p, curve);
                    Veins(p, curve, 0, Length, false);
                    Eye(p, curve);
                    break;
            }

            PixelArt.SelectiveOutline(p, Ink, 0.7f);
            if (layer < 3) return p;

            // La décharge seule : ce qui change quand les veines s'allument.
            var lit = (Color[,])p.Clone();
            Veins(lit, curve, 0, Length, true);
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                if (lit[x, y] == p[x, y]) lit[x, y] = Color.clear;
            return lit;
        }

        /// <summary>La nageoire charnue, du haut de la nuque au bout de la queue et dessous, au bord déchiqueté.</summary>
        private static void Fins(Color[,] p, SerpentCurve curve)
        {
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                curve.ToBody(x, y, out float s, out float d);
                if (s < 84f || s > Length + 8f) continue;
                bool up = d > 0f;
                if (!up && s < 236f) continue;
                float at = Mathf.Min(s, Length), edge = up ? Top(at) : -Bottom(at), out_ = Mathf.Abs(d) - edge;
                float tall = up ? Curve(s, 84f, 0f, 112f, 9f, 170f, 14f, 300f, 14f, 400f, 12f, 450f, 9f, Length + 8f, 1f) : Curve(s, 236f, 0f, 270f, 8f, 380f, 10f, 450f, 8f, Length + 8f, 1f);
                // Bord en dents irrégulières, avec quelques vraies déchirures.
                float notch = Mathf.PerlinNoise(s * 0.21f, up ? 3f : 8f), tear = Mathf.PerlinNoise(s * 0.085f, up ? 21f : 27f);
                tall *= 0.74f + notch * 0.42f;
                if (tear > 0.7f) tall *= Mathf.Lerp(1f, 0.3f, (tear - 0.7f) / 0.12f);
                if (out_ < -3f || out_ > tall) continue;
                float k = Mathf.Clamp01(out_ / Mathf.Max(1f, tall)), ray = Mathf.Repeat((s + out_ * 0.7f) / 5f, 1f);
                Color c = Color.Lerp(Olive, Blotch, 0.35f + 0.45f * Mathf.PerlinNoise(s * 0.1f, out_ * 0.16f + 5f));
                float light = 0.94f - 0.18f * (1f - k) + (ray < 0.24f ? -0.22f : ray < 0.44f ? 0.12f : 0f);
                if (k > 0.8f) c = Color.Lerp(c, Tawny, 0.5f);
                p[x, y] = Solid(Shade(c, light));
            }
        }

        /// <summary>
        /// Le fond de la gueule : chair rouge qui se perd dans le noir, plissée. Devant, la gueule est vide : la joue tendue d'une
        /// mâchoire à l'autre est creusée. Sa partie basse (<paramref name="jaw"/>) part avec la mâchoire.
        /// </summary>
        private static void Throat(Color[,] p, SerpentCurve curve, bool jaw)
        {
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                curve.ToBody(x, y, out float s, out float d);
                if (s < 7f || s > Hinge + 10f) continue;
                float at = Mathf.Min(s, Hinge), up = UpperLip(at) + 4f, low = LowerLip(at) - 4f;
                if (d > up || d < low) continue;
                float v = (d - low) / Mathf.Max(1f, up - low),
                    // Le bas qui ne suit pas la mâchoire reste au fond : sinon il pointe hors de la gueule grande ouverte.
                    rim = s - 9f - 41f * Mathf.Pow(Mathf.Sin((jaw ? v : Mathf.Max(v, 0.5f)) * Mathf.PI), 0.55f);
                if (rim < 0f || (jaw && (v > 0.32f || s > Hinge - 8f))) continue;
                float deep = Mathf.InverseLerp(0f, 26f, rim);
                Color c = Color.Lerp(Maw, C(20, 5, 12), Mathf.Clamp01(deep * 1.15f + 0.25f * Mathf.Sin(v * Mathf.PI) - 0.1f));
                float fold = Mathf.Repeat(rim / 5f, 1f);
                if (rim < 1.6f) c = Color.Lerp(Gum, Maw, 0.35f);
                p[x, y] = Solid(Shade(c, 0.92f + (rim < 1.6f ? 0.1f : fold < 0.25f ? -0.18f : fold < 0.5f ? 0.12f : 0f)));
            }
        }

        /// <summary>La mâchoire de la gorge, celle que la murène lance pour avaler sa proie.</summary>
        private static void SecondJaw(Color[,] p, SerpentCurve curve)
        {
            foreach (float way in new[] { 1f, -1f })
            {
                for (float k = 0f; k <= 1f; k += 0.012f)
                {
                    float s = Mathf.Lerp(80f, 37f, k), mid = -16f + way * Mathf.Sin(k * 2.2f) * 6.4f, half = Mathf.Lerp(4.2f, 1.5f, k);
                    for (float d = -half; d <= half; d += 0.5f)
                        Dot(p, curve.ToImage(s, mid + d), Shade(Color.Lerp(C(74, 22, 30), C(196, 112, 104), k), 0.9f + 0.26f * d / half));
                }

                for (int i = 0; i < 5; i++)
                {
                    float s = 38f + i * 5f, k = Mathf.InverseLerp(80f, 37f, s), mid = -16f + way * (Mathf.Sin(k * 2.2f) * 6.4f - 1.8f);
                    for (float q = 0f; q < 5f - i * 0.5f; q += 0.5f) Dot(p, curve.ToImage(s + q * 0.6f, mid - way * q), Shade(C(232, 222, 190), 1f - i * 0.08f));
                }
            }
        }

        private static void Paint(Color[,] p, SerpentCurve curve, bool jaw)
        {
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                curve.ToBody(x, y, out float s, out float d);
                if (s < 0f || s > Length) continue;
                float top = Top(s), bottom = s < 2f ? -46f : Bottom(s);
                if (d > top || d < bottom) continue;
                if (s < Hinge)
                {
                    if (jaw ? s < 4f + Mathf.Max(0f, Mathf.Abs(d + 48f) - 4f) * 0.5f || d > LowerLip(s) : d < UpperLip(s)) continue;
                }
                else if (jaw) continue;
                p[x, y] = Solid(Skin(s, d, top, bottom, jaw));
            }
        }

        private static Color Skin(float s, float d, float top, float bottom, bool jaw)
        {
            // v : 0 sous le ventre, 1 sur le dos, d'après le corps entier (gueule comprise).
            float v = (d - bottom) / (top - bottom);
            float cloud = Mathf.PerlinNoise(s * 0.035f + 3f, d * 0.05f + 40f) - 0.5f, grain = Mathf.PerlinNoise(s * 0.45f, d * 0.45f + 70f) - 0.5f;
            Color c = Color.Lerp(Tawny, Olive, Mathf.InverseLerp(0.42f, 0.95f, v + cloud * 0.5f));
            c = Color.Lerp(c, Belly, Mathf.InverseLerp(0.36f, 0.08f, v + cloud * 0.3f) * 0.85f * Mathf.InverseLerp(440f, 360f, s));

            // Les taches : larges sur le corps, fines sur le museau, serrées sur le dos et rares sous le ventre.
            float size = Curve(s, 0f, 5f, 40f, 7f, 90f, 11f, 200f, 12.5f, 320f, 10f, Length, 6f);
            float wobble = (Mathf.PerlinNoise(s * 0.16f, d * 0.16f + 9f) - 0.5f) * 7f;
            float near = Spots((s + wobble) / size, (d - wobble * 0.7f) / size, out float big);
            float wide = Mathf.Lerp(0.2f, 0.5f, Mathf.InverseLerp(0.1f, 0.7f, v)) * (0.72f + big * 0.5f);
            if (near < wide) c = Color.Lerp(Blotch, C(48, 42, 32), Mathf.Clamp01(0.2f + grain * 0.9f + 0.4f * v * big));
            else if (near < wide + 0.07f) c = Color.Lerp(c, Blotch, 0.45f);
            else if (near > wide + 0.2f) c = Color.Lerp(c, C(184, 162, 100), 0.22f);

            // Rond du corps, éclat mouillé du dos, ventre dans l'ombre.
            float round = Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI);
            float light = 0.56f + 0.44f * Mathf.Pow(round, 0.6f) + 0.16f * (v - 0.4f) + grain * 0.18f;
            light += 0.26f * Mathf.InverseLerp(0.1f, 0f, Mathf.Abs(v - 0.8f)) * Mathf.InverseLerp(0.42f, 0.62f, Mathf.PerlinNoise(s * 0.07f, d * 0.2f + 13f));

            // Les muscles de la nuque : de grands plis en arc, et des rides fines sur la gorge.
            if (s > 84f && s < 180f)
            {
                float bend = s + Mathf.Pow((v - 0.5f) * 2f, 2f) * 16f + cloud * 8f, fold = Mathf.Repeat(bend / 19f, 1f), force = Mathf.InverseLerp(180f, 140f, s) * Mathf.InverseLerp(84f, 94f, s) * round;
                light += (fold < 0.14f ? -0.34f : fold < 0.34f ? 0.16f : 0f) * force;
            }

            if (s < 104f && v < 0.28f && !(s < Hinge && !jaw))
                light += Mathf.Repeat((d + cloud * 8f) / 4.4f, 1f) < 0.24f ? -0.18f : 0.04f;

            if (s < Hinge + 6f)
            {
                // Les lèvres : un bourrelet, puis la gencive à vif au bord.
                float lip = jaw ? LowerLip(Mathf.Min(s, Hinge)) - d : d - UpperLip(Mathf.Min(s, Hinge));
                if (s < Hinge && lip < 2f) return Shade(Gum, 0.8f + 0.2f * lip + grain * 0.4f);
                if (lip > 2f && lip < 5.4f) light += 0.14f; else if (lip >= 5.4f && lip < 6.8f) light -= 0.22f;
            }

            // Arcade au-dessus de l'oeil, creux derrière, pores sensibles le long des mâchoires.
            float brow = Mathf.Abs(d - 16.6f - (s - 33f) * 0.2f);
            if (!jaw && s > 19f && s < 50f && brow < 1.8f && d < top - 1.5f) light += 0.2f;
            float socket = Mathf.Sqrt((s - 33f) * (s - 33f) * 0.5f + (d - 11f) * (d - 11f));
            if (!jaw && socket < 13f) light -= 0.5f * (1f - socket / 13f);

            // L'ouïe : un simple trou rond, cerné de chair pâle.
            float gill = Mathf.Sqrt((s - 126f) * (s - 126f) * 0.5f + (d + 8f) * (d + 8f));
            if (gill < 4.2f) return C(12, 8, 10);
            if (gill < 6.4f) return Shade(Color.Lerp(c, Belly, 0.55f), d > -8f ? 0.7f : 1.12f);
            return Shade(c, Mathf.Clamp(light, 0.34f, 1.36f));
        }

        /// <summary>Distance (au carré) à la tache la plus proche, posées au hasard une par case.</summary>
        private static float Spots(float u, float v, out float big)
        {
            int cu = Mathf.FloorToInt(u), cv = Mathf.FloorToInt(v);
            float best = 9f;
            big = 0f;
            for (int a = -1; a <= 1; a++)
            for (int b = -1; b <= 1; b++)
            {
                float x = cu + a + 0.15f + Hash(cu + a + 90, cv + b + 90, 301) * 0.7f, y = cv + b + 0.15f + Hash(cu + a + 90, cv + b + 90, 307) * 0.7f;
                float d = Mathf.Sqrt((u - x) * (u - x) * 0.7f + (v - y) * (v - y) * 1.3f);
                if (d >= best) continue;
                best = d;
                big = Hash(cu + a + 90, cv + b + 90, 313);
            }

            return best;
        }

        /// <summary>Un croc recourbé vers la gorge, translucide à la racine.</summary>
        private static void Fang(Color[,] p, SerpentCurve curve, float s, float from, float length, float way)
        {
            for (float k = 0f; k <= length; k += 0.4f)
            {
                float t = k / length, half = Mathf.Lerp(Mathf.Min(2.4f, 0.9f + length * 0.1f), 0.2f, t);
                for (float w = -half; w <= half; w += 0.5f)
                {
                    Color c = Color.Lerp(C(176, 148, 104), C(250, 246, 226), Mathf.Clamp01(t * 1.7f));
                    Dot(p, curve.ToImage(s + w + t * t * length * 0.34f, from + way * k), Shade(c, w > half * 0.3f ? 0.74f : 1f));
                }
            }
        }

        private static void Scars(Color[,] p, SerpentCurve curve)
        {
            // Trois griffures parallèles sur le flanc, une balafre sur le museau, une morsure en arc près de la queue.
            for (int i = 0; i < 3; i++) Scar(p, curve, N(176f + i * 9f, 20f - i * 3f), N(196f + i * 9f, -10f - i * 2f), 2.6f);
            Scar(p, curve, N(13f, 15f), N(24f, 2f), 1.6f);
            Scar(p, curve, N(58f, 24f), N(82f, 4f), 2f);
            for (int i = 0; i < 9; i++)
            {
                float a = Mathf.Lerp(-0.2f, 2.7f, i / 8f);
                Vector2 at = curve.ToImage(292f + Mathf.Cos(a) * 15f, Mathf.Sin(a) * 13f);
                Disc(p, at.x, at.y, 1.5f, C(60, 28, 28));
                Dot(p, at + N(0f, 1f), C(190, 162, 128));
            }
        }

        private static void Scar(Color[,] p, SerpentCurve curve, Vector2 a, Vector2 b, float wide)
        {
            for (float t = 0f; t <= 1f; t += 0.012f)
            {
                float half = wide * Mathf.Sin(t * Mathf.PI) * 0.5f;
                Vector2 at = Vector2.Lerp(a, b, t) + N(Mathf.Sin(t * 5f) * 1.2f, 0f);
                for (float w = -half - 0.9f; w <= half; w += 0.5f)
                    Dot(p, curve.ToImage(at.x + w, at.y), w < -half ? C(44, 26, 24) : Shade(C(160, 128, 104), 1.08f - 0.3f * Mathf.Abs(w)));
            }
        }

        /// <summary>Des balanes en grappe sur le dos, là où elle frotte à la roche de son trou.</summary>
        private static void Barnacles(Color[,] p, SerpentCurve curve)
        {
            for (int i = 0; i < 11; i++)
            {
                float s = 222f + Hash(i, 2, 401) * 30f, d = Top(s) - 3f - Hash(i, 3, 401) * 8f;
                Vector2 at = curve.ToImage(s, d);
                float r = 1.7f + Hash(i, 4, 401) * 1.5f;
                Disc(p, at.x, at.y - 0.8f, r + 0.5f, C(40, 36, 30));
                Disc(p, at.x, at.y, r, C(104, 98, 80));
                Disc(p, at.x - 0.5f, at.y + 0.5f, r * 0.7f, C(150, 142, 116));
                Disc(p, at.x, at.y, 0.4f, C(40, 32, 30));
            }
        }

        private static void Nostrils(Color[,] p, SerpentCurve curve)
        {
            // Deux tubes de chair au bout du museau, deux plus courts devant l'oeil.
            foreach ((float s, float from, float long_, float lean) in new[] { (4f, 9f, 9f, -0.9f), (20f, 16f, 5f, -0.5f) })
                for (float k = 0f; k <= long_; k += 0.5f)
                for (float w = -1.6f; w <= 1.6f; w += 0.5f)
                    Dot(p, curve.ToImage(s + lean * k + w, from + k), k > long_ - 1.2f && Mathf.Abs(w) < 1f ? Ink : Shade(Color.Lerp(Olive, Tawny, k / long_), w > 0.6f ? 0.66f : 1.08f));
        }

        /// <summary>L'hameçon d'un pêcheur moins chanceux, rouillé dans la lèvre du bas.</summary>
        private static void Hook(Color[,] p, SerpentCurve curve)
        {
            Color rust = C(146, 84, 50);
            for (float a = -0.4f; a < 3.7f; a += 0.06f)
            {
                Vector2 at = curve.ToImage(22f - Mathf.Cos(a) * 4.6f, -55f - Mathf.Sin(a) * 5f);
                Dot(p, at, Shade(rust, 1.1f));
                Dot(p, at + N(0f, -1f), Shade(rust, 0.7f));
            }

            for (float k = 0f; k < 9f; k += 0.5f) Dot(p, curve.ToImage(26.6f, -55f + k), Shade(rust, 1.2f));
        }

        private static void Eye(Color[,] p, SerpentCurve curve)
        {
            Vector2 e = curve.ToImage(33f, 10.5f);
            e = N(Mathf.Round(e.x), Mathf.Round(e.y));
            Disc(p, e.x, e.y, 7f, C(34, 32, 24));
            Disc(p, e.x, e.y, 5.8f, C(10, 10, 12));
            Disc(p, e.x, e.y, 4.6f, C(20, 84, 120));
            Disc(p, e.x, e.y, 3.8f, C(60, 178, 226));
            Disc(p, e.x + 0.5f, e.y - 0.5f, 2.8f, Glow);
            // L'arcade tombe sur l'oeil : un regard mauvais.
            for (int x = -7; x <= 7; x++)
            for (int y = -1; y <= 7; y++)
                if (y > 1.8f - x * 0.34f && x * x + y * y < 56) Dot(p, e + N(x, y), Shade(Olive, y > 3.4f - x * 0.34f ? 1.1f : 0.6f));
            Still(p, "Oeil");
            for (int y = -3; y <= 1; y++) Dot(p, e + N(0f, y), C(4, 16, 18));
            Dot(p, e + N(0f, 1f), C(4, 16, 18));
            Dot(p, e + N(1f, 0f), C(4, 16, 18));
            EyeMoves(p, e, 5.4f, 5.4f, Color.Lerp(Olive, Blotch, 0.45f));
        }

        // =====================================================================
        // L'électricité
        // =====================================================================

        /// <summary>La décharge : les veines s'allument l'une après l'autre de la queue à la tête, puis des éclairs jaillissent.</summary>
        private static void Discharge(Color[,] p, SerpentCurve curve)
        {
            const int count = 7;
            for (int i = 0; i < count; i++)
            {
                float far = Length * (1f - i / (float)count), near = Length * (1f - (i + 1f) / count);
                Veins(p, curve, near, far, true);
                Spark(p, "Veines " + (i + 1), 0.62f * i, 0.36f, 1f);
            }

            // Entre les crocs, quand la décharge arrive à la gueule.
            Bolt(p, curve, N(13f, -22f), N(17f, -38f), 5f, 1.3f, 601);
            Bolt(p, curve, N(34f, -8f), N(27f, -33f), 6f, 1.1f, 607);
            Spark(p, "Arc entre les crocs", 4.3f, 0.3f, 1f);
            Bolt(p, curve, N(24f, -10f), N(40f, -31f), 7f, 1.2f, 613);
            Spark(p, "Arc dans la gueule", 1.2f, 0.12f, 1f);

            // Et tout autour du corps : des arcs qui sautent d'un point du dos à l'autre.
            Arc(p, curve, 188f, 246f, 1f, 621);
            Spark(p, "Arc des épaules", 3.1f, 0.2f, 1f);
            Arc(p, curve, 262f, 334f, 1f, 633);
            Spark(p, "Arc du dos", 1.3f, 0.2f, 1f);
            Arc(p, curve, 330f, 398f, -1f, 641);
            Spark(p, "Arc de la queue", 0.2f, 0.18f, 1f);
            Arc(p, curve, 150f, 224f, -1f, 653);
            Spark(p, "Arc du ventre", 2.4f, 0.18f, 1f);
        }

        private static void Spark(Color[,] p, string name, float phase, float share, float rate) =>
            BeastCutter.Active?.Cut(p, new BeastPart { Name = name, Move = BeastMove.Spark, Phase = phase, Flex = share, Rate = rate });

        /// <summary>Le réseau de veines du flanc et ses pores électriques ; éteint, on le devine à peine.</summary>
        private static void Veins(Color[,] p, SerpentCurve curve, float near, float far, bool lit)
        {
            void Branch(Vector2 a, Vector2 b, float wide, int seed)
            {
                if (Mathf.Max(a.x, b.x) < near || Mathf.Min(a.x, b.x) > far) return;
                Zigzag(a, b, 3.4f, seed, (at, t) =>
                {
                    if (at.x < near || at.x > far) return;
                    Trace(p, curve.ToImage(at.x, at.y), wide * (1f - 0.6f * t), lit, true);
                });
            }

            float Line_(float s) => (Top(s) + Bottom(s)) * 0.5f + (Top(s) - Bottom(s)) * 0.1f * Mathf.Sin(s * 0.045f + 1f);
            for (float s = 100f; s < 436f; s += 14f)
            {
                int n = Mathf.RoundToInt(s);
                float half = (Top(s) - Bottom(s)) * 0.5f;
                Vector2 a = N(s, Line_(s)), b = N(s + 14f, Line_(s + 14f));
                Branch(a, b, 1.5f, n);
                float way = n / 14 % 2 == 0 ? 1f : -1f, reach = half * (0.5f + 0.34f * Hash(n, 5, 501));
                Vector2 tip = a + N(10f + 8f * Hash(n, 6, 501), way * reach);
                Branch(a, tip, 1.1f, n + 1);
                Branch(Vector2.Lerp(a, tip, 0.55f), Vector2.Lerp(a, tip, 0.55f) + N(-9f, way * half * 0.3f), 0.8f, n + 2);
            }

            // Sur la tête : de l'ouïe à l'oeil, et le long de la joue.
            Branch(N(100f, Line_(100f)), N(70f, 12f), 1.3f, 71);
            Branch(N(70f, 12f), N(43f, 11f), 1.1f, 72);
            Branch(N(84f, 6f), N(92f, 34f), 1f, 73);
            Branch(N(100f, Line_(100f)), N(90f, -32f), 1.1f, 74);
            Branch(N(90f, -32f), N(58f, -40f), 0.9f, 75);

            for (float s = 112f; s < 420f; s += 11f)
            {
                if (s < near || s > far) continue;
                Vector2 at = curve.ToImage(s, Bottom(s) * 0.66f);
                if (lit) Glowing(p, at, 4f);
                Disc(p, at.x, at.y, 1.7f, lit ? C(96, 224, 255) : C(34, 52, 54));
                Disc(p, at.x, at.y, 0.9f, lit ? C(236, 255, 255) : C(70, 124, 126));
            }
        }

        /// <summary>Un arc qui quitte la peau et y retombe.</summary>
        private static void Arc(Color[,] p, SerpentCurve curve, float s0, float s1, float way, int seed)
        {
            float Edge(float s) => way > 0f ? Top(s) + 6f : Bottom(s) + 2f;
            Vector2 a = N(s0, Edge(s0)), b = N(s1, Edge(s1)), up = N(0f, way * 13f);
            Vector2 c = Vector2.Lerp(a, b, 0.3f) + up, d = Vector2.Lerp(a, b, 0.72f) + up * 0.85f;
            Bolt(p, curve, a, c, 6f, 1.3f, seed);
            Bolt(p, curve, c, d, 6f, 1.3f, seed + 1);
            Bolt(p, curve, d, b, 6f, 1.3f, seed + 2);
            Bolt(p, curve, c, c + N(-9f, way * 5f), 3f, 0.7f, seed + 3);
            Bolt(p, curve, d, d + N(11f, way * 5f), 3f, 0.7f, seed + 4);
        }

        private static void Bolt(Color[,] p, SerpentCurve curve, Vector2 a, Vector2 b, float jag, float wide, int seed) =>
            Zigzag(a, b, jag, seed, (at, t) => Trace(p, curve.ToImage(at.x, at.y), wide, true, false));

        /// <summary>Parcourt une ligne brisée de <paramref name="a"/> à <paramref name="b"/>.</summary>
        private static void Zigzag(Vector2 a, Vector2 b, float jag, int seed, System.Action<Vector2, float> mark)
        {
            float length = (b - a).magnitude;
            int steps = Mathf.Max(2, Mathf.RoundToInt(length / 5.5f));
            Vector2 side = N(a.y - b.y, b.x - a.x) / Mathf.Max(1f, length), from = a;
            for (int i = 1; i <= steps; i++)
            {
                Vector2 to = Vector2.Lerp(a, b, i / (float)steps);
                if (i < steps) to += side * ((i % 2 == 0 ? 1f : -1f) * jag * (0.35f + 0.65f * Hash(seed, i, 521)));
                float leg = Mathf.Max(0.5f, (to - from).magnitude);
                for (float k = 0f; k < leg; k += 0.4f) mark(Vector2.Lerp(from, to, k / leg), (i - 1 + k / leg) / steps);
                from = to;
            }
        }

        private static void Trace(Color[,] p, Vector2 at, float wide, bool lit, bool inSkin)
        {
            if (!lit)
            {
                if (Covered(p, at)) Dot(p, at, C(48, 92, 92));
                return;
            }

            if (inSkin) Glowing(p, at, 3.4f);
            for (float x = -wide; x <= wide; x += 0.5f)
            for (float y = -wide; y <= wide; y += 0.5f)
            {
                float d = Mathf.Sqrt(x * x + y * y);
                if (d > wide) continue;
                int px = Mathf.RoundToInt(at.x + x), py = Mathf.RoundToInt(at.y + y);
                if (px < 0 || py < 0 || px >= Width || py >= Height || (inSkin && p[px, py].a < 0.5f)) continue;
                // Le coeur blanc ne se laisse pas recouvrir par le bleu du pas suivant.
                if (d >= 0.6f && p[px, py].g > 0.97f && p[px, py].b > 0.97f) continue;
                p[px, py] = d < 0.6f ? C(232, 255, 255) : C(84, 208, 255);
            }
        }

        private static bool Covered(Color[,] p, Vector2 at)
        {
            int x = Mathf.RoundToInt(at.x), y = Mathf.RoundToInt(at.y);
            return x >= 0 && y >= 0 && x < Width && y < Height && p[x, y].a > 0.5f;
        }

        /// <summary>La peau bleuit autour d'une veine allumée.</summary>
        private static void Glowing(Color[,] p, Vector2 at, float reach)
        {
            Color light = C(38, 150, 214);
            for (int x = Mathf.CeilToInt(at.x - reach); x <= at.x + reach; x++)
            for (int y = Mathf.CeilToInt(at.y - reach); y <= at.y + reach; y++)
            {
                if (!Covered(p, N(x, y)) || p[x, y].b > 0.8f) continue;
                float d = (N(x, y) - at).magnitude / reach;
                // Jamais plus bleu que cette distance ne le permet, même repassé plusieurs fois.
                float want = 0.55f * (1f - d);
                if (d >= 1f || p[x, y].b - p[x, y].r > want * 0.9f) continue;
                p[x, y] = Solid(Color.Lerp(p[x, y], light, want * 0.5f));
            }
        }

        private static Color Solid(Color c)
        {
            c.a = 1f;
            return c;
        }
    }
}
