using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using Facing = FishAndChill.Editor.PetArt.Facing;
using Kind = FishAndChill.Editor.PetArt.Kind;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les animaux arrivés en second à l'animalerie, au même format que <see cref="PetArt"/> (20×18, y depuis le haut,
    /// profil vers la droite) : taupe (une butte de terre qui avance quand elle creuse), mante religieuse, escargot,
    /// caméléon (4 couleurs : herbe, sable, roche, plancher), colibri qui vole, poulpe coiffé d'un bocal d'eau, rat,
    /// grenouille verte qui avance par bonds, axolotl dans un bocal rond qui roule, ornithorynque, scorpion, kakapo et
    /// scarabée rhinocéros.
    /// </summary>
    public static class PetArtExotic
    {
        public static bool Handles(Kind kind) => kind >= Kind.Mole;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Eye = C(0.08f, 0.06f, 0.08f);
        private static readonly Color White = C(0.97f, 0.95f, 0.90f);
        private static readonly Color Pink = C(0.95f, 0.58f, 0.62f);
        private static readonly Color Glass = C(0.72f, 0.89f, 0.95f);
        private static readonly Color Water = C(0.40f, 0.68f, 0.88f);

        private static readonly Color MoleFur = C(0.32f, 0.29f, 0.34f);
        private static readonly Color MolePink = C(0.97f, 0.64f, 0.66f);
        private static readonly Color Dirt = C(0.55f, 0.38f, 0.22f);
        private static readonly Color MantisGreen = C(0.50f, 0.80f, 0.30f);
        private static readonly Color MantisEye = C(0.98f, 0.90f, 0.40f);
        private static readonly Color Shell = C(0.84f, 0.54f, 0.26f);
        private static readonly Color SnailBody = C(0.82f, 0.76f, 0.62f);
        private static readonly Color HumGreen = C(0.20f, 0.70f, 0.54f);
        private static readonly Color HumThroat = C(0.94f, 0.20f, 0.38f);
        private static readonly Color HumBeak = C(0.16f, 0.14f, 0.14f);
        private static readonly Color Blur = C(0.84f, 0.93f, 0.96f);
        private static readonly Color OctoRed = C(0.92f, 0.44f, 0.30f);
        private static readonly Color OctoLight = C(0.99f, 0.74f, 0.56f);
        private static readonly Color RatFur = C(0.62f, 0.60f, 0.62f);
        private static readonly Color FrogGreen = C(0.38f, 0.72f, 0.26f);
        private static readonly Color FrogBelly = C(0.88f, 0.90f, 0.58f);
        private static readonly Color AxoPink = C(0.99f, 0.72f, 0.78f);
        private static readonly Color AxoGill = C(0.92f, 0.34f, 0.50f);
        private static readonly Color PlatFur = C(0.54f, 0.36f, 0.22f);
        private static readonly Color PlatBill = C(0.32f, 0.32f, 0.35f);
        private static readonly Color Scorp = C(0.74f, 0.50f, 0.20f);
        private static readonly Color Sting = C(0.28f, 0.16f, 0.10f);
        private static readonly Color KakaGreen = C(0.56f, 0.66f, 0.26f);
        private static readonly Color KakaFace = C(0.84f, 0.80f, 0.54f);
        private static readonly Color KakaBeak = C(0.88f, 0.86f, 0.78f);
        private static readonly Color Beetle = C(0.42f, 0.22f, 0.12f);
        private static readonly Color BeetleDark = C(0.20f, 0.11f, 0.08f);
        private static readonly Color Leg = C(0.46f, 0.48f, 0.56f);

        /// <summary>Nombre de couleurs du caméléon : 0 herbe, 1 sable, 2 roche ou neige, 3 plancher.</summary>
        public const int ChameleonSkins = 4;

        private static readonly Color[] ChameleonBase = { C(0.38f, 0.74f, 0.30f), C(0.88f, 0.72f, 0.42f), C(0.60f, 0.62f, 0.66f), C(0.62f, 0.42f, 0.25f) };
        private static readonly Color[] ChameleonBand = { C(0.88f, 0.84f, 0.34f), C(0.70f, 0.50f, 0.26f), C(0.42f, 0.45f, 0.52f), C(0.42f, 0.27f, 0.16f) };

        private static Color Spots(int x, int y, Color c) => (x * 5 + y * 3) % 7 == 0 ? Darker(c, 0.7f) : c;
        private static Color Bars(int x, int y, Color c) => (y + x / 3) % 3 == 0 ? Darker(c, 0.78f) : (x + y) % 5 == 0 ? Darker(c, 1.15f) : c;
        private static Color Segments(int x, int y, Color c) => y % 2 == 0 ? Darker(c, 0.82f) : c;

        private static void Thin(VolumeCanvas cv, float x0, float y0, float x1, float y1, Color c, float r = 0.5f) => cv.Piece(Capsule(x0, y0, x1, y1, r), c, 0.6f);

        private static void Line(VolumeCanvas cv, float x0, float y0, float x1, float y1, Color c)
        {
            int n = Mathf.CeilToInt(Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)));
            for (int i = 0; i <= n; i++)
            {
                float t = n == 0 ? 0f : i / (float)n;
                cv.Dot(Mathf.RoundToInt(Mathf.Lerp(x0, x1, t)), Mathf.RoundToInt(Mathf.Lerp(y0, y1, t)), c);
            }
        }

        private static System.Func<float, float, bool> Ring(float cx, float cy, float outer, float inner) =>
            (x, y) => { float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)); return d <= outer && d >= inner; };

        public static void Draw(VolumeCanvas cv, Kind kind, Facing facing, int frame, int skin)
        {
            switch (kind)
            {
                case Kind.Mole: Mole(cv, facing, frame); break;
                case Kind.Mantis: Mantis(cv, facing, frame); break;
                case Kind.Snail: Snail(cv, facing, frame); break;
                case Kind.Chameleon: Chameleon(cv, facing, frame, skin); break;
                case Kind.Hummingbird: Hummingbird(cv, facing, frame); break;
                case Kind.Octopus: Octopus(cv, facing, frame); break;
                case Kind.Rat: Rat(cv, facing, frame); break;
                case Kind.Frog: Frog(cv, facing, frame); break;
                case Kind.Axolotl: Axolotl(cv, facing, frame); break;
                case Kind.Platypus: Platypus(cv, facing, frame); break;
                case Kind.Scorpion: Scorpion(cv, facing, frame); break;
                case Kind.Kakapo: Kakapo(cv, facing, frame); break;
                default: RhinoBeetle(cv, facing, frame); break;
            }
        }

        /// <summary>Pose d'attente de face : <paramref name="act"/> = le geste.</summary>
        public static void DrawIdle(VolumeCanvas cv, Kind kind, bool act, int skin)
        {
            switch (kind)
            {
                case Kind.Mole:
                {
                    // La tête sort d'une petite butte ; puis elle creuse, les pattes en l'air.
                    cv.Piece(Ellipse(10f, 14.6f, 6.6f, 2.4f), Dirt, 1.5f, Spots);
                    cv.Piece(Ellipse(10f, 11f, 3.6f, 3.2f), MoleFur, 2f);
                    float py = act ? 10.6f : 13.6f;
                    cv.Piece(Ellipse(act ? 6.4f : 6.8f, py, 1.6f, 1.1f), MolePink, 1f);
                    cv.Piece(Ellipse(act ? 13.6f : 13.2f, py, 1.6f, 1.1f), MolePink, 1f);
                    cv.Piece(Ellipse(10f, 13f, 1f, 1.2f), MolePink, 0.8f);
                    cv.Dot(8, 10, Eye);
                    cv.Dot(12, 10, Eye);
                    if (act) foreach ((int x, int y) in new[] { (4, 8), (16, 7), (3, 11), (17, 10) }) cv.Dot(x, y, Dirt);
                    break;
                }

                case Kind.Mantis:
                    MantisFront(cv, 0, false, act ? 0.8f : 0f, act);
                    break;

                case Kind.Snail:
                    if (act)
                    {
                        // Rentré dans sa coquille.
                        cv.Piece(Ellipse(10f, 11.5f, 4.8f, 4.4f), Shell, 2.5f, SpiralFront(10f, 11.5f));
                        cv.Piece(Ellipse(10f, 15.4f, 2f, 0.7f), Darker(SnailBody, 0.7f), 0.6f);
                    }
                    else SnailFront(cv, 0);

                    break;

                case Kind.Chameleon:
                    ChameleonFront(cv, skin, 0, act);
                    break;

                case Kind.Hummingbird:
                {
                    // Perché sur le chapeau ; il fait vrombir ses ailes.
                    if (act)
                    {
                        cv.Piece(Ellipse(5.4f, 8.4f, 3f, 1.6f), Blur, 0.8f);
                        cv.Piece(Ellipse(14.6f, 8.4f, 3f, 1.6f), Blur, 0.8f);
                    }

                    cv.Piece(Capsule(10f, 13f, 10f, 16.5f, 0.9f), Darker(HumGreen, 0.8f), 1f);
                    cv.Piece(Ellipse(10f, 11f, 2.4f, 3f), HumGreen, 2f, (x, y, c) => Mathf.Abs(x - 10) < 1 && y > 10 ? White : c);
                    if (!act)
                    {
                        cv.Piece(Ellipse(7.8f, 11f, 1f, 2.4f), Darker(HumGreen, 0.8f), 1f);
                        cv.Piece(Ellipse(12.2f, 11f, 1f, 2.4f), Darker(HumGreen, 0.8f), 1f);
                    }

                    cv.Piece(Ellipse(10f, 8.6f, 1.6f, 0.9f), HumThroat, 1f);
                    cv.Piece(Ellipse(10f, 6.6f, 1.9f, 1.7f), HumGreen, 1.6f);
                    cv.Dot(9, 6, Eye);
                    cv.Dot(11, 6, Eye);
                    Line(cv, 11f, 7f, 15f, 5f, HumBeak);
                    cv.Dot(9, 15, Leg);
                    cv.Dot(11, 15, Leg);
                    break;
                }

                case Kind.Octopus:
                    OctopusFront(cv, 0, act, false);
                    break;

                case Kind.Rat:
                {
                    // Assis sur ses pattes arrière ; il se lave le museau.
                    cv.Piece(Union(Capsule(13f, 15.4f, 16.5f, 15.6f, 0.55f), Capsule(16.5f, 15.6f, 17.5f, 13.5f, 0.55f)), Pink, 0.6f);
                    cv.Piece(Ellipse(10f, 12.6f, 3.2f, 3.6f), RatFur, 2.2f);
                    cv.Piece(Ellipse(10f, 13.2f, 1.8f, 2.4f), Darker(White, 0.95f), 1.2f);
                    RatHead(cv, 10f, 7.8f, act);
                    if (act)
                    {
                        cv.Piece(Ellipse(9f, 10.2f, 0.9f, 0.8f), Pink, 0.6f);
                        cv.Piece(Ellipse(11f, 10.2f, 0.9f, 0.8f), Pink, 0.6f);
                    }
                    else
                    {
                        cv.Piece(Ellipse(8.6f, 12f, 0.8f, 0.8f), Pink, 0.6f);
                        cv.Piece(Ellipse(11.4f, 12f, 0.8f, 0.8f), Pink, 0.6f);
                    }

                    cv.Piece(Ellipse(8f, 16f, 1.2f, 0.6f), Pink, 0.5f);
                    cv.Piece(Ellipse(12f, 16f, 1.2f, 0.6f), Pink, 0.5f);
                    break;
                }

                case Kind.Frog:
                    FrogFront(cv, 0f, false, act);
                    break;

                case Kind.Axolotl:
                    AxolotlJar(cv, Facing.Down, act ? 1 : 0, act);
                    break;

                case Kind.Platypus:
                {
                    // Couché à plat ventre ; il lève le bec et bâille.
                    cv.Piece(Ellipse(10f, 16.2f, 2.6f, 1.2f), Darker(PlatFur, 0.75f), 1f);
                    cv.Piece(Ellipse(10f, 13.2f, 5.6f, 2.6f), PlatFur, 2.4f);
                    cv.Piece(Ellipse(5f, 15.2f, 1.5f, 0.7f), PlatBill, 0.6f);
                    cv.Piece(Ellipse(15f, 15.2f, 1.5f, 0.7f), PlatBill, 0.6f);
                    cv.Piece(Ellipse(10f, 10.4f, 3f, 2.4f), PlatFur, 2f);
                    if (act)
                    {
                        cv.Piece(Ellipse(10f, 7.6f, 2.6f, 1.4f), PlatBill, 1f);
                        cv.Piece(Ellipse(10f, 8.9f, 1.8f, 0.7f), C(0.86f, 0.48f, 0.52f), 0.6f);
                        cv.Dot(8, 10, Darker(PlatFur, 0.5f));
                        cv.Dot(12, 10, Darker(PlatFur, 0.5f));
                    }
                    else
                    {
                        cv.Piece(Ellipse(10f, 13.2f, 2.6f, 1.5f), PlatBill, 1f);
                        cv.Dot(9, 13, Eye);
                        cv.Dot(11, 13, Eye);
                        cv.Dot(8, 10, Eye);
                        cv.Dot(12, 10, Eye);
                    }

                    break;
                }

                case Kind.Scorpion:
                    ScorpionFront(cv, 0, act);
                    break;

                case Kind.Kakapo:
                    KakapoFront(cv, 0, act ? 0.6f : 0f, act);
                    break;

                default:
                    BeetleFront(cv, 0, act);
                    break;
            }
        }

        // ---------- Taupe (velours gris, grosses pattes roses ; en marchant, une butte de terre qui avance) ----------

        private static void Mole(VolumeCanvas cv, Facing facing, int frame)
        {
            if (frame > 0)
            {
                // Elle creuse : on ne voit qu'une butte de terre, et son museau devant.
                float wob = frame == 1 ? -0.6f : 0.6f;
                bool side = facing == Facing.Side;
                float cx = side ? 9f : 10f;
                cv.Piece(Union(Ellipse(cx, 14f, 6.6f, 2.6f), Ellipse(cx + wob, 12.4f, 4f, 2.5f)), Dirt, 2f,
                    (x, y, c) => (x * 5 + y * 3 + frame) % 7 == 0 ? Darker(c, 0.7f) : (x * 2 + y + frame) % 9 == 0 ? Darker(c, 1.2f) : c);
                foreach ((int x, int y) in frame == 1 ? new[] { (4, 9), (15, 8), (3, 12) } : new[] { (5, 8), (16, 10), (14, 7) }) cv.Dot(x, y, Darker(Dirt, 0.85f));
                if (side)
                {
                    cv.Piece(Ellipse(16f, 14.8f, 1.5f, 0.9f), MolePink, 0.8f);
                    cv.Piece(Ellipse(14.6f, 15.8f, 1.3f, 0.6f), MolePink, 0.6f);
                }
                else if (facing == Facing.Down)
                {
                    cv.Piece(Ellipse(10f, 15.4f, 1.1f, 0.9f), MolePink, 0.8f);
                    cv.Piece(Ellipse(7.4f, 16f, 1.3f, 0.6f), MolePink, 0.6f);
                    cv.Piece(Ellipse(12.6f, 16f, 1.3f, 0.6f), MolePink, 0.6f);
                }

                return;
            }

            if (facing == Facing.Side)
            {
                cv.Piece(Capsule(4.2f, 12.2f, 2.8f, 11.2f, 0.45f), MolePink, 0.6f);
                cv.Piece(Ellipse(6.2f, 15.3f, 1.4f, 0.8f), Darker(MolePink, 0.8f), 0.6f);
                cv.Piece(Union(Ellipse(9.5f, 12.4f, 5.5f, 3.4f), Ellipse(14f, 12.8f, 2.8f, 2.4f)), MoleFur, 2.5f);
                cv.Piece(Capsule(15.5f, 13.4f, 18f, 13.8f, 0.75f), MolePink, 0.8f);
                cv.Piece(Ellipse(14f, 15.3f, 1.7f, 0.9f), MolePink, 0.8f);
                cv.Dot(15, 12, Eye);
                return;
            }

            cv.Piece(Ellipse(10f, 12.2f, 5f, 3.8f), MoleFur, 2.5f);
            if (facing == Facing.Up)
            {
                cv.Piece(Ellipse(10f, 15.6f, 0.6f, 1f), MolePink, 0.6f);
                return;
            }

            cv.Piece(Ellipse(5.6f, 14f, 1.8f, 1.3f), MolePink, 1f);
            cv.Piece(Ellipse(14.4f, 14f, 1.8f, 1.3f), MolePink, 1f);
            foreach (int x in new[] { 4, 5, 6, 14, 15, 16 }) cv.Dot(x, 15, White);
            cv.Piece(Ellipse(10f, 14f, 1.1f, 1.5f), MolePink, 0.8f);
            cv.Dot(8, 11, Eye);
            cv.Dot(12, 11, Eye);
        }

        // ---------- Mante religieuse (verte, cou dressé, pattes ravisseuses repliées, petits pas saccadés) ----------

        private static void MantisFront(VolumeCanvas cv, int frame, bool back, float tilt, bool pray)
        {
            float s = frame == 1 ? 0.8f : frame == 2 ? -0.8f : 0f;
            Color leg = Darker(MantisGreen, 0.85f);
            Thin(cv, 9f, 12.5f, 5.5f + s, 16f, leg, 0.45f);
            Thin(cv, 11f, 12.5f, 14.5f + s, 16f, leg, 0.45f);
            Thin(cv, 9f, 13.5f, 6.5f - s, 16.5f, leg, 0.45f);
            Thin(cv, 11f, 13.5f, 13.5f - s, 16.5f, leg, 0.45f);
            cv.Piece(Ellipse(10f, 13f, 2f, 3.4f), back ? Darker(MantisGreen, 0.9f) : Darker(MantisGreen, 0.8f), 1.5f,
                back ? (x, y, c) => x == 10 ? Darker(c, 0.8f) : c : (System.Func<int, int, Color, Color>)null);
            cv.Piece(Capsule(10f, 11f, 10f, 7f, 0.9f), MantisGreen, 1f);
            float hx = 10f + tilt;
            cv.Piece((x, y) => y > 3.2f && y < 6.8f && Mathf.Abs(x - hx) < 0.9f + (6.8f - y) * 0.75f, MantisGreen, 1.2f);
            Line(cv, hx - 1f, 3f, hx - 4f, 1f, Darker(MantisGreen, 0.7f));
            Line(cv, hx + 1f, 3f, hx + 4f, 1f, Darker(MantisGreen, 0.7f));
            if (back) return;
            int ix = Mathf.RoundToInt(hx);
            cv.Piece(Ellipse(hx - 2.6f, 4.2f, 1.2f, 1.2f), MantisEye, 1f);
            cv.Piece(Ellipse(hx + 2.6f, 4.2f, 1.2f, 1.2f), MantisEye, 1f);
            cv.Dot(ix - 3, 4, Eye);
            cv.Dot(ix + 2, 4, Eye);
            Color arm = Darker(MantisGreen, 1.15f);
            if (pray)
            {
                cv.Piece(Capsule(8.4f, 8f, 9.6f, 6.6f, 0.6f), arm, 0.7f);
                cv.Piece(Capsule(11.6f, 8f, 10.4f, 6.6f, 0.6f), arm, 0.7f);
                cv.Piece(Capsule(8.4f, 8f, 8.4f, 10.5f, 0.6f), arm, 0.7f);
                cv.Piece(Capsule(11.6f, 8f, 11.6f, 10.5f, 0.6f), arm, 0.7f);
            }
            else
            {
                cv.Piece(Capsule(8.6f, 8f, 8.2f, 11.5f, 0.6f), arm, 0.7f);
                cv.Piece(Capsule(11.4f, 8f, 11.8f, 11.5f, 0.6f), arm, 0.7f);
            }
        }

        private static void Mantis(VolumeCanvas cv, Facing facing, int frame)
        {
            if (facing != Facing.Side)
            {
                MantisFront(cv, frame, facing == Facing.Up, 0f, false);
                return;
            }

            float s = frame == 1 ? 0.8f : frame == 2 ? -0.8f : 0f;
            Color leg = Darker(MantisGreen, 0.85f);
            Thin(cv, 9f, 11.5f, 7f - s, 16f, Darker(leg, 0.8f), 0.45f);
            Thin(cv, 11f, 11.5f, 12.5f + s, 16f, Darker(leg, 0.8f), 0.45f);
            cv.Piece(Capsule(3.5f, 10f, 9.5f, 12f, 1.7f), Darker(MantisGreen, 0.9f), 1.5f);
            cv.Piece(Capsule(4f, 9.4f, 10f, 10.8f, 1f), Darker(MantisGreen, 0.8f), 0.8f);
            Thin(cv, 9.5f, 12f, 8f + s, 16f, leg, 0.45f);
            Thin(cv, 11f, 12f, 13.5f - s, 16f, leg, 0.45f);
            cv.Piece(Capsule(10f, 12f, 13.5f, 6.5f, 0.85f), MantisGreen, 1f);
            cv.Piece(Union(Ellipse(14.6f, 5.6f, 1.6f, 1.4f), Capsule(14.6f, 5.6f, 15.8f, 7.2f, 0.6f)), MantisGreen, 1.2f);
            cv.Dot(15, 5, MantisEye);
            cv.Dot(16, 5, Eye);
            Line(cv, 15f, 4f, 17.5f, 1f, Darker(MantisGreen, 0.7f));
            Color arm = Darker(MantisGreen, 1.15f);
            cv.Piece(Capsule(13.2f, 7.5f, 15.6f, 9.4f, 0.6f), arm, 0.7f);
            cv.Piece(Capsule(15.6f, 9.4f, 14.4f, 11.6f, 0.55f), arm, 0.7f);
        }

        // ---------- Escargot (coquille rousse en spirale, cornes à yeux ; il glisse) ----------

        private static System.Func<int, int, Color, Color> SpiralFront(float cx, float cy) => (x, y, c) =>
        {
            float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
            float r = Mathf.Sqrt(dx * dx + dy * dy);
            float a = Mathf.Atan2(dy, dx) / (2f * Mathf.PI) + 0.5f;
            return Mathf.Repeat(r - a * 1.9f, 1.9f) < 0.65f ? Darker(c, 0.66f) : c;
        };

        private static void SnailFront(VolumeCanvas cv, int frame)
        {
            float bob = frame == 2 ? -0.5f : 0f;
            cv.Piece(Ellipse(10f, 9.4f + bob, 4.6f, 4.2f), Shell, 2.5f, (x, y, c) => Mathf.Repeat(y + bob + 0.5f, 2.2f) < 0.7f ? Darker(c, 0.7f) : c);
            cv.Piece(Ellipse(10f, 15f, frame == 1 ? 3.6f : 3f, 1.5f), SnailBody, 1.2f);
            cv.Piece(Ellipse(10f, 13.2f, 1.8f, 1.6f), SnailBody, 1.4f);
            Thin(cv, 9f, 12.4f, 8f, 9.4f, SnailBody, 0.45f);
            Thin(cv, 11f, 12.4f, 12f, 9.4f, SnailBody, 0.45f);
            cv.Dot(8, 9, Eye);
            cv.Dot(12, 9, Eye);
            cv.Dot(10, 14, Darker(SnailBody, 0.7f));
        }

        private static void Snail(VolumeCanvas cv, Facing facing, int frame)
        {
            float bob = frame == 2 ? -0.5f : 0f;
            if (facing == Facing.Side)
            {
                float reach = frame == 1 ? 0.8f : 0f;
                foreach (int x in new[] { 1, 3 }) cv.Dot(x, 16, C(0.80f, 0.90f, 0.96f, 0.7f));
                cv.Piece(Union(Capsule(4f, 15f, 15.5f + reach, 15f, 1.4f), Capsule(15f + reach, 15f, 16.4f + reach, 12.6f, 1.1f)), SnailBody, 1.2f);
                Thin(cv, 16f + reach, 12.4f, 16.6f + reach, 9.2f, SnailBody, 0.45f);
                Thin(cv, 16.6f + reach, 12.6f, 18.2f + reach, 9.8f, SnailBody, 0.45f);
                cv.Dot(Mathf.RoundToInt(16.6f + reach), 9, Eye);
                cv.Dot(Mathf.RoundToInt(18.2f + reach), 9, Eye);
                cv.Piece(Ellipse(9.5f, 10.6f + bob, 4.6f, 4.4f), Shell, 2.5f, SpiralFront(10.4f, 10.4f + bob));
                return;
            }

            if (facing == Facing.Down)
            {
                SnailFront(cv, frame);
                return;
            }

            cv.Piece(Ellipse(10f, 15f, frame == 1 ? 3.6f : 3f, 1.4f), SnailBody, 1.2f);
            cv.Piece(Ellipse(10f, 10.6f + bob, 4.6f, 4.4f), Shell, 2.5f, SpiralFront(10f, 10.6f + bob));
        }

        // ---------- Caméléon (queue enroulée, casque, yeux en tourelle ; couleur selon le sol) ----------

        private static System.Func<int, int, Color, Color> ChameleonBands(int skin) =>
            (x, y, c) => (x + y / 3) % 5 == 0 ? ChameleonBand[skin] : (x * 3 + y * 7) % 11 == 0 ? Darker(c, 1.15f) : c;

        private static void ChameleonFront(VolumeCanvas cv, int skin, int frame, bool tongue)
        {
            Color c = ChameleonBase[skin];
            int lift1 = frame == 1 ? 1 : 0, lift2 = frame == 2 ? 1 : 0;
            cv.Piece(Ring(14.6f, 14.2f, 1.9f, 0.7f), c, 0.8f, ChameleonBands(skin));
            cv.Piece(Capsule(7.5f, 11f, 5.4f, 15.5f - lift1, 0.7f), Darker(c, 0.88f), 0.8f);
            cv.Piece(Capsule(12.5f, 11f, 14.6f, 15.5f - lift2, 0.7f), Darker(c, 0.88f), 0.8f);
            cv.Piece(Ellipse(10f, 11.6f, 3.2f, 3.6f), c, 2.2f, ChameleonBands(skin));
            cv.Piece(Capsule(8.4f, 13f, 7.6f, 16f - lift2, 0.65f), c, 0.8f);
            cv.Piece(Capsule(11.6f, 13f, 12.4f, 16f - lift1, 0.65f), c, 0.8f);
            cv.Piece(Ellipse(10f, 5f, 1.8f, 1.5f), Darker(c, 0.9f), 1.2f);
            cv.Piece(Ellipse(10f, 7.2f, 2.8f, 2.2f), c, 1.8f);
            foreach (float ex in new[] { 7.6f, 12.4f }) cv.Piece(Ellipse(ex, 7.2f, 1.2f, 1.2f), Darker(c, 1.12f), 1.2f);
            cv.Dot(7, 7, Eye);
            cv.Dot(13, 8, Eye);
            if (tongue)
            {
                cv.Piece(Capsule(10f, 8.8f, 10f, 16f, 0.45f), Pink, 0.5f);
                cv.Piece(Ellipse(10f, 16.4f, 0.9f, 0.8f), Darker(Pink, 0.85f), 0.8f);
            }
            else Line(cv, 9f, 8.8f, 11f, 8.8f, Darker(c, 0.6f));
        }

        private static void Chameleon(VolumeCanvas cv, Facing facing, int frame, int skin)
        {
            skin = Mathf.Clamp(skin, 0, ChameleonSkins - 1);
            Color c = ChameleonBase[skin];
            int lift1 = frame == 1 ? 1 : 0, lift2 = frame == 2 ? 1 : 0;
            if (facing == Facing.Down)
            {
                ChameleonFront(cv, skin, frame, false);
                return;
            }

            if (facing == Facing.Up)
            {
                cv.Piece(Union(Capsule(10f, 13f, 10f, 15f, 0.8f), Ring(10f, 16.2f, 1.6f, 0.6f)), c, 0.8f, ChameleonBands(skin));
                cv.Piece(Capsule(7.5f, 11f, 5.4f, 15.5f - lift1, 0.7f), Darker(c, 0.88f), 0.8f);
                cv.Piece(Capsule(12.5f, 11f, 14.6f, 15.5f - lift2, 0.7f), Darker(c, 0.88f), 0.8f);
                cv.Piece(Ellipse(10f, 10.6f, 3.2f, 3.8f), c, 2.2f, (x, y, cc) => x == 10 && y % 2 == 0 ? Darker(cc, 0.75f) : ChameleonBands(skin)(x, y, cc));
                cv.Piece(Union(Ellipse(10f, 6.2f, 2.6f, 2f), Ellipse(10f, 4.6f, 1.7f, 1.4f)), c, 1.8f);
                return;
            }

            cv.Piece(Union(Capsule(5f, 11.4f, 2.6f, 12.6f, 0.85f), Ring(2.6f, 14.2f, 1.7f, 0.6f)), c, 0.8f, ChameleonBands(skin));
            foreach ((float lx, int lift, bool far) in new[] { (7f, lift2, true), (12.5f, lift1, true), (8f, lift1, false), (13.5f, lift2, false) })
            {
                cv.Piece(Capsule(lx, 12f, lx + (lift > 0 ? 0.7f : 0f), 15.6f - lift, 0.65f), far ? Darker(c, 0.75f) : Darker(c, 0.92f), 0.8f);
            }

            cv.Piece(Ellipse(10f, 11f, 5f, 2.8f), c, 2.2f, ChameleonBands(skin));
            cv.Piece((x, y) => y > 7.6f && y < 9f && x > 6f && x < 14f && (int)x % 2 == 0, Darker(c, 0.85f), 0.6f);   // crête
            cv.Piece(Union(Ellipse(15.4f, 10.2f, 2.4f, 2f), (x, y) => y > 6.4f && y < 9.5f && x > 12.6f && x < 15.8f - (9.5f - y) * 0.6f), c, 1.6f);
            cv.Piece(Ellipse(16f, 9.8f, 1.2f, 1.2f), Darker(c, 1.12f), 1.2f);
            cv.Dot(16, 9, Eye);
            Line(cv, 15f, 11.4f, 17.5f, 11f, Darker(c, 0.6f));
        }

        // ---------- Colibri (vole, vert irisé, gorge rouge, long bec fin, ailes floues) ----------

        private static void Hummingbird(VolumeCanvas cv, Facing facing, int frame)
        {
            float lift = frame == 1 ? -0.5f : 0f;
            bool up = frame != 1;
            if (facing == Facing.Side)
            {
                cv.Piece(Union(Capsule(7.4f, 9.6f + lift, 4f, 12.6f + lift, 0.8f), Capsule(7.4f, 9.6f + lift, 4.6f, 13.4f + lift, 0.6f)), Darker(HumGreen, 0.75f), 0.8f);
                cv.Piece(Ellipse(9.6f, 9f + lift, 2.9f, 2f), HumGreen, 2f, (x, y, c) => y > 9 + lift ? White : c);
                cv.Piece(up ? Ellipse(8.6f, 5f + lift, 3f, 1.5f) : Ellipse(8.6f, 12.2f + lift, 3f, 1.5f), Blur, 0.8f);
                cv.Piece(Ellipse(12.4f, 7.4f + lift, 1.8f, 1.6f), HumGreen, 1.6f, (x, y, c) => y >= 8 + lift ? HumThroat : c);
                cv.Dot(13, Mathf.RoundToInt(7f + lift), Eye);
                Line(cv, 14f, 7.4f + lift, 18.6f, 8f + lift, HumBeak);
                return;
            }

            bool back = facing == Facing.Up;
            cv.Piece(Capsule(10f, 11f + lift, 10f, 14f + lift, 0.9f), Darker(HumGreen, 0.75f), 0.8f);
            foreach (float side in new[] { -1f, 1f })
            {
                cv.Piece(Ellipse(10f + side * 4.6f, (up ? 6.2f : 10.4f) + lift, 2.8f, 1.4f), Blur, 0.8f);
            }

            cv.Piece(Ellipse(10f, 9.6f + lift, 2.2f, 2.8f), HumGreen, 2f, back ? null : (x, y, c) => Mathf.Abs(x - 10) < 1 && y > 9 + lift ? White : c);
            cv.Piece(Ellipse(10f, 6.2f + lift, 1.9f, 1.7f), HumGreen, 1.6f);
            if (back) return;
            cv.Piece(Ellipse(10f, 8f + lift, 1.4f, 0.7f), HumThroat, 0.8f);
            cv.Dot(9, Mathf.RoundToInt(6f + lift), Eye);
            cv.Dot(11, Mathf.RoundToInt(6f + lift), Eye);
            cv.Dot(10, Mathf.RoundToInt(7f + lift), HumBeak);
        }

        // ---------- Poulpe (rampe sur ses bras, coiffé d'un bocal d'eau renversé, comme un scaphandre) ----------

        private static void Helmet(VolumeCanvas cv, float cx)
        {
            cv.Piece(Ellipse(cx, 7.2f, 5.2f, 5f), Glass, 1f);
        }

        private static void HelmetFront(VolumeCanvas cv, float cx)
        {
            cv.Piece(Capsule(cx - 4.6f, 11.8f, cx + 4.6f, 11.8f, 0.6f), Darker(Glass, 0.85f), 0.6f);
            cv.Dot(Mathf.RoundToInt(cx - 4f), 4, White);
            cv.Dot(Mathf.RoundToInt(cx - 3f), 3, White);
            cv.Dot(Mathf.RoundToInt(cx - 4f), 5, White);
            cv.Dot(Mathf.RoundToInt(cx + 3f), 9, White);
        }

        private static void Arms(VolumeCanvas cv, float cx, int frame, float trail)
        {
            for (int i = 0; i < 6; i++)
            {
                float u = i - 2.5f;
                float lift = (i + frame) % 3 == 0 && frame > 0 ? 1f : 0f;
                float ex = cx + u * 2.5f + trail * (2f + Mathf.Abs(u));
                cv.Piece(Capsule(cx + u * 1.1f, 12f, ex, 16f - lift, 0.8f), i % 2 == 0 ? OctoRed : Darker(OctoRed, 0.88f), 1f,
                    (x, y, c) => y >= 15 && (x + y) % 2 == 0 ? OctoLight : c);
            }
        }

        private static void OctopusFront(VolumeCanvas cv, int frame, bool wave, bool back)
        {
            Arms(cv, 10f, frame, 0f);
            if (wave) cv.Piece(Union(Capsule(13.5f, 12f, 17f, 8.5f, 0.8f), Ellipse(17.4f, 7.6f, 1f, 1f)), OctoRed, 1f);
            Helmet(cv, 10f);
            cv.Piece(Ellipse(10f, 7.8f, 3.6f, 3.8f), OctoRed, 2.2f, (x, y, c) => (x * 3 + y * 5) % 7 == 0 ? Darker(c, 1.15f) : c);
            if (!back)
            {
                foreach (float ex in new[] { 8.3f, 11.7f }) cv.Piece(Ellipse(ex, 9f, 1f, 0.9f), White, 0.8f);
                Line(cv, 8f, 9f, 9f, 9f, Eye);
                Line(cv, 11f, 9f, 12f, 9f, Eye);
            }

            HelmetFront(cv, 10f);
        }

        private static void Octopus(VolumeCanvas cv, Facing facing, int frame)
        {
            if (facing != Facing.Side)
            {
                OctopusFront(cv, frame, false, facing == Facing.Up);
                return;
            }

            Arms(cv, 10f, frame, -0.6f);
            Helmet(cv, 10f);
            cv.Piece(Union(Ellipse(9.2f, 7.4f, 3.8f, 3.4f), Ellipse(11.4f, 9.4f, 2.4f, 2f)), OctoRed, 2.2f, (x, y, c) => (x * 3 + y * 5) % 7 == 0 ? Darker(c, 1.15f) : c);
            cv.Piece(Ellipse(12.4f, 9f, 1f, 0.9f), White, 0.8f);
            Line(cv, 12f, 9f, 13f, 9f, Eye);
            HelmetFront(cv, 10f);
        }

        // ---------- Rat (gris, grandes oreilles roses, longue queue) ----------

        private static void RatHead(VolumeCanvas cv, float x, float y, bool eyesShut)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                cv.Piece(Ellipse(x + side * 2.9f, y - 2.2f, 1.6f, 1.7f), RatFur, 1.2f, (px, py, c) => Mathf.Abs(px + 0.5f - (x + side * 2.9f)) < 0.9f && Mathf.Abs(py + 0.5f - (y - 2.2f)) < 1f ? Pink : c);
            }

            cv.Piece(Ellipse(x, y, 2.8f, 2.4f), RatFur, 2f);
            cv.Piece(Ellipse(x, y + 1.8f, 1.3f, 1f), Darker(White, 0.92f), 1f);
            int ix = Mathf.RoundToInt(x), iy = Mathf.RoundToInt(y);
            cv.Dot(ix, iy + 2, Pink);
            cv.Dot(ix - 2, iy - 1, eyesShut ? Darker(RatFur, 0.5f) : Eye);
            cv.Dot(ix + 2, iy - 1, eyesShut ? Darker(RatFur, 0.5f) : Eye);
        }

        private static void Rat(VolumeCanvas cv, Facing facing, int frame)
        {
            int lift1 = frame == 1 ? 1 : 0, lift2 = frame == 2 ? 1 : 0;
            float wave = frame == 1 ? 0.8f : frame == 2 ? -0.8f : 0f;
            if (facing == Facing.Side)
            {
                cv.Piece(Union(Capsule(5.5f, 12.6f, 2.5f, 13.6f + wave, 0.55f), Capsule(2.5f, 13.6f + wave, 0.6f, 12f, 0.5f)), Pink, 0.6f);
                foreach ((float lx, int lift) in new[] { (7f, lift1), (12f, lift2) }) cv.Piece(Capsule(lx, 13.5f, lx + lift * 0.6f, 15.6f - lift, 0.6f), Pink, 0.6f);
                cv.Piece(Ellipse(9.5f, 12.2f, 4.5f, 2.8f), RatFur, 2.2f);
                cv.Piece(Union(Ellipse(14.2f, 11.6f, 2.6f, 2.1f), (x, y) => x > 15.5f && x < 18.6f - Mathf.Abs(y - 12.2f) * 1.6f && Mathf.Abs(y - 12.2f) < 1.4f), RatFur, 1.6f);
                cv.Piece(Ellipse(13.4f, 8.8f, 1.4f, 1.6f), RatFur, 1.2f, (x, y, c) => x == 13 && y >= 8 ? Pink : c);
                cv.Dot(18, 12, Pink);
                cv.Dot(15, 11, Eye);
                return;
            }

            bool back = facing == Facing.Up;
            if (back) cv.Piece(Union(Capsule(10f, 14.5f, 10.5f + wave, 16.5f, 0.55f), Capsule(10.5f + wave, 16.5f, 12f + wave, 17.4f, 0.5f)), Pink, 0.6f);
            else cv.Piece(Capsule(13f, 15f, 17f, 14.4f + wave, 0.55f), Pink, 0.6f);
            foreach ((float lx, int lift) in new[] { (8f, lift1), (12f, lift2) }) cv.Piece(Ellipse(lx, 16f - lift, 1.1f, 0.6f), Pink, 0.5f);
            cv.Piece(Ellipse(10f, 12.8f, 3.4f, 3f), RatFur, 2.2f);
            if (back)
            {
                foreach (float side in new[] { -1f, 1f }) cv.Piece(Ellipse(10f + side * 2.9f, 7.4f, 1.6f, 1.7f), RatFur, 1.2f);
                cv.Piece(Ellipse(10f, 9.4f, 2.8f, 2.4f), RatFur, 2f);
                return;
            }

            RatHead(cv, 10f, 9.6f, false);
        }

        // ---------- Grenouille verte (assise, avance par bonds) ----------

        private static void FrogFront(VolumeCanvas cv, float dy, bool air, bool croak)
        {
            Color g = FrogGreen;
            if (air)
            {
                cv.Piece(Capsule(7f, 12f + dy, 5.4f, 16.4f + dy, 0.8f), Darker(g, 0.85f), 0.8f);
                cv.Piece(Capsule(13f, 12f + dy, 14.6f, 16.4f + dy, 0.8f), Darker(g, 0.85f), 0.8f);
            }
            else
            {
                cv.Piece(Ellipse(5.8f, 14.4f + dy, 2.4f, 1.6f), Darker(g, 0.88f), 1.2f, Spots);
                cv.Piece(Ellipse(14.2f, 14.4f + dy, 2.4f, 1.6f), Darker(g, 0.88f), 1.2f, Spots);
                cv.Piece(Capsule(3.6f, 16f + dy, 6.4f, 16f + dy, 0.5f), Darker(g, 0.8f), 0.5f);
                cv.Piece(Capsule(13.6f, 16f + dy, 16.4f, 16f + dy, 0.5f), Darker(g, 0.8f), 0.5f);
            }

            cv.Piece(Ellipse(10f, 12.4f + dy, 4.6f, 3.4f), g, 2.4f, Spots);
            cv.Piece(Ellipse(10f, 13.6f + dy, 2.6f, 2.2f), FrogBelly, 1.5f);
            if (croak) cv.Piece(Ellipse(10f, 12.6f + dy, 2.4f, 1.8f), Darker(FrogBelly, 1.08f), 2f);
            cv.Piece(Capsule(8f, 13f + dy, 7.8f, 16f + dy, 0.65f), g, 0.8f);
            cv.Piece(Capsule(12f, 13f + dy, 12.2f, 16f + dy, 0.65f), g, 0.8f);
            foreach (float ex in new[] { 7.3f, 12.7f })
            {
                cv.Piece(Ellipse(ex, 8.8f + dy, 1.6f, 1.5f), g, 1.4f);
                cv.Dot(Mathf.RoundToInt(ex - 0.5f), Mathf.RoundToInt(8.6f + dy), Eye);
            }

            Line(cv, 8f, 10.8f + dy, 12f, 10.8f + dy, Darker(g, 0.55f));
        }

        private static void Frog(VolumeCanvas cv, Facing facing, int frame)
        {
            float dy = frame == 1 ? -3f : 0f;
            bool air = frame == 1;
            Color g = FrogGreen;
            if (facing == Facing.Down)
            {
                FrogFront(cv, dy + (frame == 2 ? 0.6f : 0f), air, false);
                return;
            }

            if (facing == Facing.Up)
            {
                if (air)
                {
                    cv.Piece(Capsule(7.5f, 13f + dy, 6f, 17f + dy, 0.8f), Darker(g, 0.85f), 0.8f);
                    cv.Piece(Capsule(12.5f, 13f + dy, 14f, 17f + dy, 0.8f), Darker(g, 0.85f), 0.8f);
                }
                else
                {
                    cv.Piece(Ellipse(6f, 14.4f, 2.4f, 1.6f), Darker(g, 0.88f), 1.2f, Spots);
                    cv.Piece(Ellipse(14f, 14.4f, 2.4f, 1.6f), Darker(g, 0.88f), 1.2f, Spots);
                }

                cv.Piece(Ellipse(10f, 11.8f + dy, 4.6f, 3.6f), g, 2.4f, Spots);
                foreach (float ex in new[] { 7.4f, 12.6f }) cv.Piece(Ellipse(ex, 8.4f + dy, 1.5f, 1.3f), g, 1.4f);
                return;
            }

            if (air)
            {
                cv.Piece(Capsule(7f, 10f, 2f, 13.5f, 0.75f), Darker(g, 0.85f), 0.8f);
                cv.Piece(Capsule(13.5f, 10.5f, 16f, 12.5f, 0.6f), g, 0.7f);
                cv.Piece(Ellipse(10.5f, 9f, 4.6f, 2.6f), g, 2.2f, Spots);
                cv.Piece(Ellipse(11f, 10.4f, 3f, 1.2f), FrogBelly, 1f);
                cv.Piece(Ellipse(14f, 7f, 1.4f, 1.3f), g, 1.2f);
                cv.Dot(14, 7, Eye);
                Line(cv, 13f, 9.6f, 16f, 9.2f, Darker(g, 0.55f));
                return;
            }

            float squash = frame == 2 ? 0.6f : 0f;
            cv.Piece(Ellipse(7.5f, 13.8f + squash * 0.5f, 2.6f, 2f), Darker(g, 0.88f), 1.4f, Spots);
            cv.Piece(Capsule(5.4f, 15.9f, 9.6f, 15.9f, 0.6f), Darker(g, 0.8f), 0.6f);
            cv.Piece(Ellipse(10.5f, 12.4f + squash, 4.4f, 3.1f - squash), g, 2.2f, Spots);
            cv.Piece(Ellipse(11.5f, 14f, 2.6f, 1.3f), FrogBelly, 1f);
            cv.Piece(Capsule(13.4f, 13f, 13.8f, 16f, 0.6f), g, 0.7f);
            cv.Piece(Ellipse(14f, 10.8f + squash, 2.4f, 2f), g, 1.6f);
            cv.Piece(Ellipse(13.8f, 8.8f + squash, 1.4f, 1.3f), g, 1.2f);
            cv.Dot(14, Mathf.RoundToInt(8.6f + squash), Eye);
            Line(cv, 13.5f, 11.8f + squash, 16.2f, 11.4f + squash, Darker(g, 0.55f));
        }

        // ---------- Axolotl (rose, branchies rouges, sourire ; dans un bocal rond qui roule) ----------

        private static void AxolotlJar(VolumeCanvas cv, Facing facing, int frame, bool happy)
        {
            cv.Piece(Ellipse(10f, 9.6f, 6.4f, 6.4f), Glass, 2.5f);
            cv.Piece((x, y) => Ellipse(10f, 9.6f, 5.4f, 5.4f)(x, y) && y > 8.4f + (frame == 2 ? 0.4f : 0f), Water, 1.2f);
            if (facing == Facing.Side)
            {
                cv.Piece(Capsule(5.6f, 12.4f, 8f, 12.2f, 0.9f), Darker(AxoPink, 1.08f), 0.8f);
                cv.Piece(Capsule(7.4f, 12.2f, 11.6f, 11.8f, 1.3f), AxoPink, 1.4f);
                foreach ((float gx, float gy) in new[] { (11f, 9.2f), (10f, 9.6f), (10.6f, 8.2f) }) cv.Piece(Ellipse(gx, gy, 0.8f, 0.6f), AxoGill, 0.6f);
                cv.Piece(Ellipse(12.8f, 11.2f, 2.2f, 1.8f), AxoPink, 1.6f);
                cv.Dot(13, 11, Eye);
                cv.Dot(14, 12, Darker(AxoPink, 0.7f));
                cv.Dot(9, 14, Darker(AxoPink, 0.85f));
                cv.Dot(12, 14, Darker(AxoPink, 0.85f));
            }
            else
            {
                bool back = facing == Facing.Up;
                cv.Piece(Ellipse(10f, 13.6f, 1.8f, 1.6f), AxoPink, 1.2f);
                foreach (float side in new[] { -1f, 1f })
                {
                    for (int i = 0; i < 3; i++) cv.Piece(Ellipse(10f + side * (3.2f + i * 0.2f), 8.6f + i * 1.2f, 1f, 0.55f), AxoGill, 0.6f);
                }

                cv.Piece(Ellipse(10f, 10.6f, 2.8f, 2f), AxoPink, 1.6f);
                if (!back)
                {
                    cv.Dot(8, 10, Eye);
                    cv.Dot(12, 10, Eye);
                    Color smile = Darker(AxoPink, 0.65f);
                    cv.Dot(9, 12, smile);
                    cv.Dot(10, happy ? 13 : 12, smile);
                    cv.Dot(11, 12, smile);
                }
            }

            // Bulles qui montent et reflets du verre (ils tournent un peu avec le bocal qui roule).
            Color bubble = C(0.92f, 0.98f, 1f);
            foreach ((int x, int y) in frame == 1 ? new[] { (13, 7), (12, 5) } : frame == 2 ? new[] { (12, 6), (13, 4) } : new[] { (13, 6) }) cv.Dot(x, y, bubble);
            if (happy) cv.Piece(Ring(10f, 5f, 1.3f, 0.6f), bubble, 0.5f);
            int shine = frame == 1 ? 1 : 0;
            cv.Dot(6 + shine, 5, White);
            cv.Dot(5 + shine, 6, White);
            cv.Dot(6 + shine, 6, White);
            cv.Dot(14 - shine, 13, White);
        }

        private static void Axolotl(VolumeCanvas cv, Facing facing, int frame) => AxolotlJar(cv, facing, frame, false);

        // ---------- Ornithorynque (brun, bec de canard plat, queue de castor, pattes palmées) ----------

        private static void Platypus(VolumeCanvas cv, Facing facing, int frame)
        {
            int lift1 = frame == 1 ? 1 : 0, lift2 = frame == 2 ? 1 : 0;
            float sway = frame == 1 ? 0.5f : frame == 2 ? -0.5f : 0f;
            System.Func<int, int, Color, Color> tail = (x, y, c) => (x + y) % 3 == 0 ? Darker(c, 0.82f) : c;
            if (facing == Facing.Side)
            {
                cv.Piece(Ellipse(3.8f, 13.2f, 2.6f, 1.3f), Darker(PlatFur, 0.75f), 1f, tail);
                foreach ((float lx, int lift) in new[] { (7f, lift1), (12.5f, lift2) }) cv.Piece(Ellipse(lx + lift * 0.6f, 15.6f - lift, 1.3f, 0.6f), PlatBill, 0.6f);
                cv.Piece(Ellipse(9.5f, 12.2f, 5f, 2.9f), PlatFur, 2.4f);
                cv.Piece(Ellipse(14.2f, 11.6f, 2.3f, 2f), PlatFur, 1.8f);
                cv.Piece(Capsule(16f, 12.4f, 18.6f, 12.7f, 1.1f), PlatBill, 1f);
                cv.Dot(14, 11, Eye);
                cv.Dot(17, 12, Darker(PlatBill, 0.6f));
                return;
            }

            bool back = facing == Facing.Up;
            if (back) cv.Piece(Ellipse(10f + sway, 15.6f, 2.4f, 1.6f), Darker(PlatFur, 0.75f), 1f, tail);
            cv.Piece(Ellipse(6.8f, 15.6f - lift1, 1.5f, 0.8f), PlatBill, 0.6f);
            cv.Piece(Ellipse(13.2f, 15.6f - lift2, 1.5f, 0.8f), PlatBill, 0.6f);
            cv.Piece(Ellipse(10f + sway, 12f, 4.6f, 3.4f), PlatFur, 2.4f);
            cv.Piece(Ellipse(10f + sway, 9.4f, 3f, 2.4f), PlatFur, 2f);
            if (back) return;
            cv.Piece(Ellipse(10f + sway, 12.6f, 3.2f, 1.8f), Darker(PlatBill, 1.35f), 1.2f);
            int ix = Mathf.RoundToInt(10f + sway);
            cv.Dot(ix - 1, 11, Darker(PlatBill, 0.6f));
            cv.Dot(ix + 1, 11, Darker(PlatBill, 0.6f));
            cv.Dot(ix - 2, 9, Eye);
            cv.Dot(ix + 2, 9, Eye);
        }

        // ---------- Scorpion (ambré, pinces, queue recourbée au dard sombre) ----------

        private static void ScorpLegs(VolumeCanvas cv, int frame, float cy)
        {
            for (int i = 0; i < 4; i++)
            {
                float s = (i + frame) % 2 == 0 && frame > 0 ? 0.7f : 0f;
                foreach (float side in new[] { -1f, 1f })
                {
                    Thin(cv, 10f + side * 2f, cy - 1f + i * 0.8f, 10f + side * (5f + i * 0.4f), cy + 1.5f + i * 0.9f - s, Darker(Scorp, 0.8f), 0.45f);
                }
            }
        }

        private static void Claw(VolumeCanvas cv, float sx, float sy, float cx, float cy, float open)
        {
            cv.Piece(Capsule(sx, sy, cx, cy + 1f, 0.7f), Scorp, 0.8f);
            cv.Piece(Ellipse(cx, cy, 1.6f, 1.3f), Scorp, 1.2f);
            cv.Piece(Capsule(cx - 0.8f, cy - 0.6f, cx - 1.2f, cy - 2.4f - open, 0.5f), Darker(Scorp, 1.1f), 0.6f);
            cv.Piece(Capsule(cx + 0.8f, cy - 0.6f, cx + 1.2f, cy - 2.4f, 0.5f), Darker(Scorp, 1.1f), 0.6f);
        }

        private static void ScorpionFront(VolumeCanvas cv, int frame, bool raised)
        {
            float top = raised ? -1.5f : 0f;
            foreach ((float x, float y, float r) in new[] { (10f, 10f, 1.4f), (10f, 7.6f + top * 0.5f, 1.3f), (10f, 5.4f + top, 1.2f), (10f, 3.6f + top, 1.1f) })
            {
                cv.Piece(Ellipse(x, y, r, r), Scorp, 1.2f);
            }

            cv.Piece(Ellipse(10f, 5.2f + top, 0.9f, 0.9f), Sting, 0.8f);
            ScorpLegs(cv, frame, 12f);
            cv.Piece(Ellipse(10f, 12.4f, 3f, 2.6f), Scorp, 2f, Segments);
            float clawY = raised ? 7.5f : 10f;
            Claw(cv, 8.2f, 13f, 4.2f, clawY, raised ? 0.6f : 0f);
            Claw(cv, 11.8f, 13f, 15.8f, clawY, raised ? 0.6f : 0f);
            cv.Dot(9, 14, Eye);
            cv.Dot(11, 14, Eye);
        }

        private static void Scorpion(VolumeCanvas cv, Facing facing, int frame)
        {
            if (facing == Facing.Down)
            {
                ScorpionFront(cv, frame, false);
                return;
            }

            if (facing == Facing.Up)
            {
                ScorpLegs(cv, frame, 11f);
                Claw(cv, 8.2f, 9f, 5f, 5.8f, 0f);
                Claw(cv, 11.8f, 9f, 15f, 5.8f, 0f);
                cv.Piece(Ellipse(10f, 10.6f, 3f, 3.2f), Scorp, 2f, Segments);
                foreach ((float y, float r) in new[] { (14.4f, 1.3f), (12.6f, 1.2f), (10.8f, 1.1f), (9.2f, 1f) }) cv.Piece(Ellipse(10f, y, r, r), Darker(Scorp, 1.05f), 1.2f);
                cv.Piece(Ellipse(10f, 8f, 0.8f, 0.8f), Sting, 0.8f);
                return;
            }

            for (int i = 0; i < 4; i++)
            {
                float s = (i + frame) % 2 == 0 && frame > 0 ? 0.7f : 0f;
                Thin(cv, 7.5f + i * 1.4f, 13f, 6.5f + i * 1.6f + s, 16f, Darker(Scorp, 0.8f), 0.45f);
            }

            cv.Piece(Capsule(6.8f, 13f, 12f, 13f, 1.8f), Scorp, 2f, (x, y, c) => x % 2 == 0 ? Darker(c, 0.82f) : c);
            foreach ((float x, float y, float r) in new[] { (5.6f, 11f, 1.3f), (4.4f, 8.6f, 1.2f), (5f, 6.2f, 1.1f), (7f, 4.8f, 1.05f), (8.9f, 5.2f, 0.9f) })
            {
                cv.Piece(Ellipse(x, y, r, r), Scorp, 1.2f);
            }

            cv.Piece(Capsule(9.4f, 5.8f, 9.8f, 7.2f, 0.5f), Sting, 0.6f);
            cv.Piece(Capsule(12.5f, 12.6f, 15.4f, 11.6f, 0.6f), Scorp, 0.8f);
            cv.Piece(Ellipse(16.8f, 11.4f, 1.6f, 1.1f), Scorp, 1.2f);
            cv.Piece(Capsule(17.6f, 10.8f, 19.2f, 10.4f, 0.45f), Darker(Scorp, 1.1f), 0.6f);
            cv.Dot(12, 12, Eye);
        }

        // ---------- Kakapo (gros perroquet vert mousse qui ne vole pas, disque facial de chouette) ----------

        private static void KakapoFront(VolumeCanvas cv, int frame, float puff, bool eyesShut)
        {
            int lift1 = frame == 1 ? 1 : 0, lift2 = frame == 2 ? 1 : 0;
            float sway = frame == 1 ? 0.5f : frame == 2 ? -0.5f : 0f;
            foreach ((float lx, int lift) in new[] { (8.5f, lift1), (11.5f, lift2) })
            {
                cv.Piece(Capsule(lx, 14f, lx, 16.2f - lift, 0.55f), Leg, 0.6f);
                cv.Piece(Capsule(lx - 0.9f, 16.2f - lift, lx + 0.9f, 16.2f - lift, 0.45f), Leg, 0.5f);
            }

            cv.Piece(Ellipse(10f + sway, 11.5f, 4.6f + puff, 4.2f + puff * 0.6f), KakaGreen, 2.5f, Bars);
            cv.Piece(Ellipse(10f + sway, 12.6f, 3f + puff * 0.6f, 2.8f), C(0.78f, 0.76f, 0.40f), 1.6f, Bars);
            cv.Piece(Ellipse(10f + sway, 6.6f, 3.4f, 2.9f), KakaGreen, 2f, Bars);
            cv.Piece(Ellipse(10f + sway, 7.4f, 2.4f, 1.9f), KakaFace, 1.2f, (x, y, c) => (x + y) % 2 == 0 ? Darker(c, 0.9f) : c);
            int ix = Mathf.RoundToInt(10f + sway);
            cv.Dot(ix - 2, 7, eyesShut ? Darker(KakaFace, 0.6f) : Eye);
            cv.Dot(ix + 2, 7, eyesShut ? Darker(KakaFace, 0.6f) : Eye);
            cv.Piece(Ellipse(10f + sway, 8.8f, 0.9f, 1.1f), KakaBeak, 0.8f);
        }

        private static void Kakapo(VolumeCanvas cv, Facing facing, int frame)
        {
            if (facing == Facing.Down)
            {
                KakapoFront(cv, frame, 0f, false);
                return;
            }

            int lift1 = frame == 1 ? 1 : 0, lift2 = frame == 2 ? 1 : 0;
            if (facing == Facing.Up)
            {
                foreach ((float lx, int lift) in new[] { (8.5f, lift1), (11.5f, lift2) }) cv.Piece(Capsule(lx, 14f, lx, 16.2f - lift, 0.55f), Leg, 0.6f);
                cv.Piece(Capsule(10f, 13f, 10f, 16.4f, 1.4f), Darker(KakaGreen, 0.8f), 1f, Bars);
                cv.Piece(Ellipse(10f, 11f, 4.6f, 4.2f), KakaGreen, 2.5f, Bars);
                cv.Piece(Ellipse(10f, 6.2f, 3.3f, 2.8f), KakaGreen, 2f, Bars);
                return;
            }

            foreach ((float lx, int lift) in new[] { (8.5f, lift2), (11f, lift1) })
            {
                cv.Piece(Capsule(lx, 14f, lx + lift * 0.6f, 16.2f - lift, 0.55f), Leg, 0.6f);
                cv.Piece(Capsule(lx, 16.2f - lift, lx + 1.6f, 16.2f - lift, 0.45f), Leg, 0.5f);
            }

            cv.Piece(Capsule(6f, 12f, 2.6f, 14.4f, 1.3f), Darker(KakaGreen, 0.8f), 1f, Bars);
            cv.Piece(Ellipse(9.5f, 11.4f, 5f, 3.8f), KakaGreen, 2.5f, Bars);
            cv.Piece(Ellipse(8.6f, 11f, 3f, 2.2f), Darker(KakaGreen, 0.85f), 1.2f, Bars);
            cv.Piece(Ellipse(13.4f, 7f, 2.8f, 2.6f), KakaGreen, 2f, Bars);
            cv.Piece(Ellipse(14.6f, 7.6f, 1.6f, 1.6f), KakaFace, 1f);
            cv.Piece(Union(Ellipse(16.4f, 8.4f, 1f, 1.1f), Capsule(16.6f, 8.6f, 16.8f, 9.8f, 0.45f)), KakaBeak, 0.8f);
            cv.Dot(15, 7, Eye);
        }

        // ---------- Scarabée rhinocéros (acajou brillant, grande corne recourbée) ----------

        private static System.Func<int, int, Color, Color> Gloss(float cx) => (x, y, c) => Mathf.Abs(x + 0.5f - (cx - 1.5f)) < 0.6f && y % 3 != 0 ? Darker(c, 1.35f) : c;

        private static void BeetleLegs(VolumeCanvas cv, int frame)
        {
            for (int i = 0; i < 3; i++)
            {
                float s = (i + frame) % 2 == 0 && frame > 0 ? 0.7f : 0f;
                foreach (float side in new[] { -1f, 1f })
                {
                    Thin(cv, 10f + side * 2.5f, 9.5f + i * 1.6f, 10f + side * (6f - i * 0.3f), 12.5f + i * 1.6f - s, BeetleDark, 0.5f);
                }
            }
        }

        private static void BeetleFront(VolumeCanvas cv, int frame, bool open)
        {
            BeetleLegs(cv, frame);
            if (open)
            {
                cv.Piece(Ellipse(10f, 8.6f, 3.4f, 3.4f), C(0.86f, 0.80f, 0.62f), 0.6f, (x, y, c) => (x + y) % 3 == 0 ? Darker(c, 0.85f) : c);
                cv.Piece(Ellipse(6.8f, 8.6f, 2.4f, 3.6f), Beetle, 2f, Gloss(6.8f));
                cv.Piece(Ellipse(13.2f, 8.6f, 2.4f, 3.6f), Beetle, 2f, Gloss(13.2f));
            }
            else cv.Piece(Ellipse(10f, 9f, 4.4f, 3.6f), Beetle, 2.4f, Gloss(10f));

            cv.Piece(Ellipse(10f, 11.8f, 3.4f, 2.4f), BeetleDark, 2f, Gloss(10f));
            cv.Piece(Ellipse(10f, 13.8f, 2f, 1.4f), BeetleDark, 1.4f);
            cv.Piece(Union(Capsule(10f, 13.4f, 10f, 6.4f, 0.75f), Capsule(10f, 6.4f, 11f, 5f, 0.6f)), Darker(Beetle, 1.3f), 1f);
            cv.Dot(8, 13, Darker(Beetle, 1.4f));
            cv.Dot(12, 13, Darker(Beetle, 1.4f));
        }

        private static void RhinoBeetle(VolumeCanvas cv, Facing facing, int frame)
        {
            if (facing == Facing.Down)
            {
                BeetleFront(cv, frame, false);
                return;
            }

            if (facing == Facing.Up)
            {
                BeetleLegs(cv, frame);
                cv.Piece(Capsule(10f, 6f, 10f, 3.4f, 0.6f), Darker(Beetle, 1.3f), 0.8f);
                cv.Piece(Ellipse(10f, 7.6f, 3.2f, 2.2f), BeetleDark, 2f, Gloss(10f));
                cv.Piece(Ellipse(10f, 12f, 4.4f, 4f), Beetle, 2.4f, (x, y, c) => x == 10 ? Darker(c, 0.6f) : Gloss(10f)(x, y, c));
                return;
            }

            for (int i = 0; i < 3; i++)
            {
                float s = (i + frame) % 2 == 0 && frame > 0 ? 0.8f : 0f;
                Thin(cv, 7.5f + i * 3f, 12.5f, 6.5f + i * 3.4f + s, 16f, BeetleDark, 0.5f);
            }

            cv.Piece(Ellipse(9f, 11.6f, 5f, 3.4f), Beetle, 2.4f, (x, y, c) => y == 10 && x > 5 && x < 12 ? Darker(c, 1.35f) : c);
            cv.Piece(Ellipse(13.4f, 11f, 2.4f, 2.2f), BeetleDark, 1.8f, Gloss(14f));
            cv.Piece(Ellipse(15.6f, 12.6f, 1.4f, 1.2f), BeetleDark, 1.2f);
            cv.Piece(Union(Capsule(16f, 12f, 18f, 9.2f, 0.7f), Capsule(18f, 9.2f, 18.2f, 6.4f, 0.6f)), Darker(Beetle, 1.3f), 1f);
            cv.Dot(16, 12, Darker(Beetle, 1.4f));
        }
    }
}
