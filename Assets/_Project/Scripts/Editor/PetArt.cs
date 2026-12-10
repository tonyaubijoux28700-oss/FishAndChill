using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les animaux de compagnie de l'animalerie, à l'échelle des personnages (16 px par case, images 20×18, pivot aux
    /// pattes) : chat roux tigré, bouledogue français fauve (oreilles de chauve-souris, masque sombre), perroquet vert qui vole,
    /// manchot qui se dandine, petit crocodile, grosse araignée velue (mygale aux genoux orange). Pour chacun 3 directions
    /// (face, dos, profil vers la droite ; la gauche est le miroir) et 3 images (0 à l'arrêt, 1 et 2 en marche ou en vol).
    /// y compté depuis le haut pendant le dessin.
    /// </summary>
    public static class PetArt
    {
        public const int Width = 20;
        public const int Height = 18;
        public static readonly Vector2 Pivot = new Vector2(0.5f, 1.5f / Height);

        public enum Kind { Cat, Dog, Parrot, Penguin, Crocodile, Spider, Turtle, Bat, Toucan, Hen, Mole, Mantis, Snail, Chameleon, Hummingbird, Octopus, Rat, Frog, Axolotl, Platypus, Scorpion, Kakapo, Beetle }
        public enum Facing { Down, Up, Side }

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Eye = C(0.08f, 0.06f, 0.08f);
        private static readonly Color White = C(0.97f, 0.95f, 0.90f);
        private static readonly Color Pink = C(0.95f, 0.55f, 0.60f);
        private static readonly Color Shadow = C(0.05f, 0.10f, 0.06f, 0.28f);

        private static readonly Color CatFur = C(0.96f, 0.60f, 0.24f);
        private static readonly Color CatStripe = C(0.78f, 0.40f, 0.14f);
        private static readonly Color DogFur = C(0.84f, 0.62f, 0.38f);   // fauve
        private static readonly Color Mask = C(0.30f, 0.23f, 0.20f);
        private static readonly Color Feather = C(0.26f, 0.72f, 0.34f);
        private static readonly Color Wing = C(0.18f, 0.48f, 0.82f);
        private static readonly Color Beak = C(0.98f, 0.78f, 0.24f);
        private static readonly Color Crest = C(0.92f, 0.26f, 0.22f);
        private static readonly Color PenguinBlack = C(0.17f, 0.19f, 0.26f);
        private static readonly Color PenguinBeak = C(0.98f, 0.60f, 0.18f);
        private static readonly Color PenguinNeck = C(0.99f, 0.84f, 0.32f);
        private static readonly Color CrocSkin = C(0.36f, 0.54f, 0.26f);
        private static readonly Color CrocBelly = C(0.86f, 0.82f, 0.56f);
        private static readonly Color CrocEye = C(0.98f, 0.84f, 0.22f);
        private static readonly Color SpiderHair = C(0.34f, 0.23f, 0.17f);
        private static readonly Color SpiderBand = C(0.93f, 0.52f, 0.16f);

        /// <summary>Une image ; <paramref name="skin"/> : la couleur du caméléon (voir <see cref="PetArtExotic.ChameleonSkins"/>).</summary>
        public static Color[,] Draw(Kind kind, Facing facing, int frame, int skin = 0)
        {
            var cv = new VolumeCanvas(Width, Height);
            if (PetArtExotic.Handles(kind)) PetArtExotic.Draw(cv, kind, facing, frame, skin);
            else switch (kind)
            {
                case Kind.Cat: Cat(cv, facing, frame); break;
                case Kind.Dog: Bulldog(cv, facing, frame); break;
                case Kind.Penguin: Penguin(cv, facing, frame); break;
                case Kind.Crocodile: Crocodile(cv, facing, frame); break;
                case Kind.Spider: Spider(cv, facing, frame); break;
                case Kind.Turtle: Turtle(cv, facing, frame); break;
                case Kind.Bat: Bat(cv, facing, frame); break;
                case Kind.Toucan: Toucan(cv, facing, frame); break;
                case Kind.Hen: Hen(cv, facing, frame); break;
                default: Parrot(cv, facing, frame); break;
            }

            Color[,] p = cv.Finish(C(0.14f, 0.09f, 0.08f), 0.6f);

            // Ombre douce au sol (le perroquet vole : son ombre est plus petite).
            float rx = Flier(kind) ? 3f : kind == Kind.Crocodile || kind == Kind.Spider || kind == Kind.Scorpion ? 8f : kind == Kind.Snail || kind == Kind.Rat || kind == Kind.Mantis ? 5f : 6f;
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < 2; y++)
                {
                    float u = (x + 0.5f - Width / 2f) / rx, v = (y + 0.5f - 0.8f) / 1.2f;
                    if (u * u + v * v <= 1f && p[x, y].a < 0.01f) p[x, y] = Shadow;
                }
            }

            return p;
        }

        // ---------- Attente (de face, 2 images : la pose, puis le geste) ----------

        /// <summary>
        /// Pose d'attente de face, quand le joueur ne bouge plus : le chat s'assoit et se lèche la patte, le bouledogue
        /// se couche et bâille, le perroquet perché (sur la tête du pêcheur) penche la tête et ébouriffe une aile, le manchot
        /// bat des ailerons le bec au ciel, le crocodile ouvre grand la gueule au soleil, l'araignée se frotte les pattes
        /// avant. <paramref name="frame"/> 0 = la pose, 1 = le geste.
        /// </summary>
        public static Color[,] DrawIdle(Kind kind, int frame, int colorVariant = 0)
        {
            var cv = new VolumeCanvas(Width, Height);
            bool act = frame == 1;
            if (PetArtExotic.Handles(kind)) PetArtExotic.DrawIdle(cv, kind, act, colorVariant);
            else switch (kind)
            {
                case Kind.Cat:
                {
                    Color fur = CatFur;
                    System.Func<int, int, Color, Color> stripes = (x, y, c) => (x + y / 2) % 4 == 0 ? CatStripe : c;
                    cv.Piece(Union(Capsule(13.5f, 15.5f, 7f, 16.3f, 1f), Capsule(7f, 16.3f, 5.5f, 15f, 0.9f)), fur, 1.2f, stripes);   // queue enroulée devant
                    cv.Piece(Ellipse(10f, 13.2f, 4.4f, 3.4f), fur, 2.5f, stripes);                                                       // assis, les hanches
                    cv.Piece(Ellipse(10f, 12.6f, 1.8f, 2.4f), White, 1.5f);                                                              // poitrail
                    cv.Piece(Capsule(8.3f, 13.5f, 8.3f, 16.2f, 1f), fur, 1f);                                                            // pattes avant
                    if (!act) cv.Piece(Capsule(11.7f, 13.5f, 11.7f, 16.2f, 1f), fur, 1f);
                    float headY = act ? 7.8f : 7.5f;
                    cv.Piece(Ellipse(10f, headY, 3.8f, 3.3f), fur, 2f, stripes);
                    cv.Piece((x, y) => y > headY - 5f && y < headY - 2f && Mathf.Abs(x - 7.5f) < (y - headY + 5f) * 0.7f, fur, 1f);
                    cv.Piece((x, y) => y > headY - 5f && y < headY - 2f && Mathf.Abs(x - 12.5f) < (y - headY + 5f) * 0.7f, fur, 1f);
                    cv.Piece(Ellipse(10f, headY + 1.8f, 1.8f, 1.4f), White, 1f);
                    if (act)
                    {
                        // Il lève la patte jusqu'à la bouche, les yeux fermés, petite langue rose.
                        cv.Piece(Capsule(11.7f, 13.5f, 11.2f, 10.2f, 1f), fur, 1f);
                        cv.Piece(Ellipse(11.2f, 10f, 1.2f, 1f), White, 1f);
                        cv.Dot(8, 7, Darker(fur, 0.5f));
                        cv.Dot(12, 7, Darker(fur, 0.5f));
                        cv.Dot(10, 10, Pink);
                    }
                    else
                    {
                        cv.Dot(8, 7, Eye);
                        cv.Dot(12, 7, Eye);
                        cv.Dot(10, 9, Pink);
                    }

                    break;
                }

                case Kind.Dog:
                {
                    // Couché à plat ventre, la tête posée sur les pattes ; il bâille.
                    Color fur = DogFur;
                    cv.Piece(Ellipse(10f, 13f, 6.5f, 2.6f), fur, 2.5f);
                    cv.Piece(Capsule(7f, 15.2f, 7f, 16.3f, 1.3f), fur, 1f);
                    cv.Piece(Capsule(13f, 15.2f, 13f, 16.3f, 1.3f), fur, 1f);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        float ex = 10f + side * 3.9f;
                        cv.Piece(Ellipse(ex, 7.4f, 1.9f, 2f), fur, 1.2f, (x, y, c) => y > 6 && Mathf.Abs(x - ex) < 0.8f ? Pink : c);
                    }

                    cv.Piece(Ellipse(10f, 11f, 4.7f, 3.3f), fur, 2.5f);
                    cv.Piece(Ellipse(10f, 12.6f, 2.4f, act ? 2.2f : 1.5f), Mask, 1.2f);
                    if (act)
                    {
                        cv.Piece(Ellipse(10f, 13.2f, 1.4f, 1.4f), C(0.62f, 0.18f, 0.22f), 0.8f);   // gueule grande ouverte
                        cv.Dot(10, 14, Pink);
                        cv.Dot(8, 10, Darker(fur, 0.5f));
                        cv.Dot(12, 10, Darker(fur, 0.5f));
                    }
                    else
                    {
                        cv.Dot(8, 10, Eye);
                        cv.Dot(12, 10, Eye);
                        cv.Dot(10, 12, Eye);
                    }

                    break;
                }

                case Kind.Parrot:
                {
                    // Perché, ailes repliées, pattes serrées ; il penche la tête et ébouriffe une aile.
                    float tilt = act ? 1f : 0f;
                    cv.Piece(Capsule(10f, 12f, 10f, 17f, 1.3f), Wing, 1f);                                 // queue qui pend
                    cv.Piece(Capsule(6.8f, 8f, act ? 3.5f : 6.8f, act ? 6.5f : 13f, 1.6f), Wing, 1.5f);      // aile gauche (ébouriffée)
                    cv.Piece(Capsule(13.2f, 8f, 13.2f, 13f, 1.6f), Wing, 1.5f);
                    cv.Piece(Ellipse(10f, 10.5f, 3.5f, 4f), Feather, 2.5f, (x, y, c) => y > 11 ? C(0.98f, 0.86f, 0.30f) : c);
                    cv.Piece(Capsule(9f, 14.5f, 9f, 16f, 0.5f), C(0.50f, 0.50f, 0.54f), 0.6f);              // pattes
                    cv.Piece(Capsule(11f, 14.5f, 11f, 16f, 0.5f), C(0.50f, 0.50f, 0.54f), 0.6f);
                    cv.Piece(Ellipse(10f + tilt, 5.6f, 2.8f, 2.5f), Feather, 2f);
                    cv.Piece(Ellipse(10f + tilt * 1.3f, 3.2f, 1.4f, 1f), Crest, 1f);
                    cv.Piece(Ellipse(10f + tilt, 7.1f, 1.2f, 1.4f), Beak, 1f);
                    cv.Dot(Mathf.RoundToInt(8f + tilt), 5, Eye);
                    cv.Dot(Mathf.RoundToInt(11f + tilt), act ? 6 : 5, Eye);
                    break;
                }

                case Kind.Penguin:
                {
                    // Il bat des ailerons, le bec levé vers le ciel.
                    foreach (float fx in new[] { 8.3f, 11.7f }) cv.Piece(Ellipse(fx, 16f, 1.6f, 0.9f), PenguinBeak, 0.8f);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        float sx = 10f + side * 4f;
                        cv.Piece(Capsule(sx, 8.5f, sx + side * (act ? 4.5f : 3f), act ? 5f : 9.5f, 1.1f), Darker(PenguinBlack, 0.85f), 1.2f);
                    }

                    cv.Piece(Ellipse(10f, 10.5f, 4.2f, 5.6f), PenguinBlack, 2.5f);
                    cv.Piece(Ellipse(10f, 11.6f, 2.9f, 4.1f), White, 1.8f);
                    cv.Piece(Ellipse(10f, 7.4f, 2.4f, 1f), PenguinNeck, 1f);
                    cv.Dot(8, act ? 4 : 5, Eye);
                    cv.Dot(12, act ? 4 : 5, Eye);
                    cv.Piece(Ellipse(10f, act ? 3.6f : 6.4f, 0.9f, act ? 1.2f : 0.8f), PenguinBeak, 0.8f);
                    break;
                }

                case Kind.Crocodile:
                {
                    // Couché au soleil, il ouvre grand la gueule.
                    Color skin = CrocSkin;
                    System.Func<int, int, Color, Color> rows = (x, y, c) => y % 2 == 0 && x % 2 == 1 ? Darker(c, 0.82f) : c;
                    cv.Piece(Capsule(10f, 5f, 10.5f, 2.5f, 1.1f), Darker(skin, 0.85f), 1f);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        cv.Piece(Capsule(10f + side * 3f, 12f, 10f + side * 6f, 13.6f, 1f), Darker(skin, 0.9f), 1f);
                        cv.Piece(Capsule(10f + side * 3f, 8f, 10f + side * 6f, 9.2f, 1f), Darker(skin, 0.9f), 1f);
                    }

                    cv.Piece(Ellipse(10f, 8.4f, 4.2f, 3.2f), skin, 2.4f, rows);
                    cv.Piece(Ellipse(10f, 11.6f, 3.6f, 2.2f), skin, 2f);
                    if (act)
                    {
                        // Mâchoires grandes ouvertes : le dessus relevé, l'intérieur rose, les dents.
                        cv.Piece(Ellipse(10f, 14.6f, 3.2f, 2.6f), C(0.86f, 0.50f, 0.52f), 1.5f);
                        cv.Piece(Ellipse(10f, 17f, 3f, 1f), skin, 1.2f, (x, y, c) => CrocBelly);
                        for (int x = 8; x <= 12; x += 2) { cv.Dot(x, 13, White); cv.Dot(x, 16, White); }
                    }
                    else
                    {
                        cv.Piece(Ellipse(10f, 14.2f, 3f, 1.9f), skin, 1.6f, (x, y, c) => y >= 15 ? CrocBelly : c);
                        cv.Dot(8, 15, White);
                        cv.Dot(11, 15, White);
                    }

                    foreach (float ex in new[] { 7.5f, 12.5f }) cv.Piece(Ellipse(ex, 10.2f, 1.4f, 1.2f), skin, 1.4f);
                    cv.Dot(7, 10, CrocEye);
                    cv.Dot(8, 10, Eye);
                    cv.Dot(12, 10, CrocEye);
                    cv.Dot(11, 10, Eye);
                    break;
                }

                case Kind.Turtle:
                {
                    // Elle se repose, puis rentre la tête dans sa carapace (on ne voit plus que ses yeux).
                    TurtleLegs(cv, 0, 0);
                    cv.Piece((x, y) => Ellipse(10f, 9.4f, 6f, 4.2f)(x, y) && y < 12.8f, TurtleShell, 2.5f, TurtlePlates);
                    cv.Piece(Capsule(4.5f, 12.4f, 15.5f, 12.4f, 0.8f), TurtleBelly, 1f);
                    if (!act) TurtleHead(cv, 10f, 14.3f);
                    if (act)
                    {
                        cv.Piece(Ellipse(10f, 13.4f, 1.6f, 0.8f), Darker(TurtleSkin, 0.6f), 0.6f);
                        cv.Dot(9, 13, Eye);
                        cv.Dot(11, 13, Eye);
                    }

                    break;
                }

                case Kind.Bat:
                {
                    // Perchée, enroulée dans ses ailes ; puis elle en déplie une et bâille.
                    cv.Piece(Capsule(9f, 14.5f, 9f, 16f, 0.5f), C(0.50f, 0.50f, 0.54f), 0.6f);
                    cv.Piece(Capsule(11f, 14.5f, 11f, 16f, 0.5f), C(0.50f, 0.50f, 0.54f), 0.6f);
                    if (act) cv.Piece(Union(Ellipse(5.5f, 9f, 3.4f, 2.4f), Ellipse(3f, 7f, 2f, 1.8f)), BatWing, 1.2f, BatFingers);
                    cv.Piece(Ellipse(10f, 10.8f, 3.3f, 4.3f), BatWing, 2f, (x, y, c) => x == 10 ? Darker(c, 0.75f) : c);
                    BatHead(cv, 10f, 6.2f, act);
                    break;
                }

                case Kind.Toucan:
                {
                    // Perché, ailes repliées ; il claque du bec, la tête penchée.
                    float tilt = act ? 1f : 0f;
                    cv.Piece(Capsule(10f, 12f, 10f, 17f, 1.3f), ToucanBlack, 1f);
                    cv.Piece(Capsule(6.8f, 8f, 6.8f, 13f, 1.6f), Darker(ToucanBlack, 1.3f), 1.5f);
                    cv.Piece(Capsule(13.2f, 8f, 13.2f, 13f, 1.6f), Darker(ToucanBlack, 1.3f), 1.5f);
                    cv.Piece(Ellipse(10f, 10.5f, 3.5f, 4f), ToucanBlack, 2.5f);
                    cv.Piece(Ellipse(10f, 8.6f, 2.2f, 1.9f), ToucanThroat, 1.5f);
                    cv.Dot(10, 14, ToucanRed);
                    cv.Piece(Capsule(9f, 14.5f, 9f, 16f, 0.5f), C(0.40f, 0.48f, 0.70f), 0.6f);
                    cv.Piece(Capsule(11f, 14.5f, 11f, 16f, 0.5f), C(0.40f, 0.48f, 0.70f), 0.6f);
                    ToucanFace(cv, 10f + tilt, 5f, act);
                    break;
                }

                case Kind.Hen:
                {
                    // Debout, puis elle picore le sol.
                    HenFront(cv, act ? 5.5f : 0f, 0, 0);
                    break;
                }

                default:
                {
                    // L'araignée se frotte les pattes avant, levées devant elle.
                    Color hair = SpiderHair;
                    System.Func<int, int, Color, Color> fuzz = (x, y, c) => (x * 7 + y * 13) % 5 == 0 ? Darker(c, 1.2f) : (x * 3 + y * 5) % 7 == 0 ? Darker(c, 0.8f) : c;
                    for (int i = 1; i < 4; i++)
                    {
                        foreach (float side in new[] { -1f, 1f })
                        {
                            float by = 9.5f + i * 0.9f;
                            float kx = 10f + side * (4.5f + Mathf.Abs(i - 1.5f) * 0.6f);
                            float ky = 5.5f + i * 2.4f;
                            float fx = 10f + side * (8.2f - Mathf.Abs(i - 1.5f) * 0.5f);
                            float fy = 6.5f + i * 3.1f;
                            SpiderLeg(cv, 10f + side * 1.5f, by, kx, ky, fx, Mathf.Min(16.5f, fy), i < 2 ? hair : Darker(hair, 0.85f));
                        }
                    }

                    cv.Piece(Ellipse(10f, 7.4f, 3.9f, 3.3f), Darker(hair, 0.9f), 2.5f, fuzz);
                    cv.Piece(Ellipse(10f, 11.4f, 3f, 2.4f), hair, 2f, fuzz);
                    // Les deux pattes avant levées, qui se croisent puis s'écartent.
                    float cross = act ? 0.8f : -0.6f;
                    SpiderLeg(cv, 8.6f, 12.5f, 7f, 9f, 10f + cross, 6.5f, hair);
                    SpiderLeg(cv, 11.4f, 12.5f, 13f, 9f, 10f - cross, 6.5f, hair);
                    cv.Dot(9, 11, Eye);
                    cv.Dot(11, 11, Eye);
                    cv.Dot(10, 10, Eye);
                    cv.Dot(9, 10, White);
                    cv.Dot(11, 10, White);
                    break;
                }
            }

            Color[,] p = cv.Finish(C(0.14f, 0.09f, 0.08f), 0.6f);
            if (Flier(kind)) return p;   // perché sur la tête du pêcheur : pas d'ombre au sol
            float rx = kind == Kind.Crocodile || kind == Kind.Spider || kind == Kind.Dog || kind == Kind.Scorpion || kind == Kind.Platypus ? 8f : 6f;
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < 2; y++)
                {
                    float u = (x + 0.5f - Width / 2f) / rx, v = (y + 0.5f - 0.8f) / 1.2f;
                    if (u * u + v * v <= 1f && p[x, y].a < 0.01f) p[x, y] = Shadow;
                }
            }

            return p;
        }

        private static bool Flier(Kind kind) => kind == Kind.Parrot || kind == Kind.Bat || kind == Kind.Toucan || kind == Kind.Hummingbird;

        private static readonly Color TurtleShell = C(0.42f, 0.48f, 0.24f);
        private static readonly Color TurtleSkin = C(0.58f, 0.68f, 0.40f);
        private static readonly Color TurtleBelly = C(0.86f, 0.78f, 0.50f);
        private static readonly Color BatFur = C(0.40f, 0.30f, 0.26f);
        private static readonly Color BatWing = C(0.26f, 0.19f, 0.22f);
        private static readonly Color ToucanBlack = C(0.13f, 0.13f, 0.17f);
        private static readonly Color ToucanThroat = C(0.99f, 0.90f, 0.52f);
        private static readonly Color ToucanBeak = C(0.99f, 0.58f, 0.14f);
        private static readonly Color ToucanRing = C(0.40f, 0.82f, 0.62f);
        private static readonly Color ToucanRed = C(0.88f, 0.18f, 0.18f);
        private static readonly Color HenFeather = C(0.80f, 0.46f, 0.22f);
        private static readonly Color HenTail = C(0.34f, 0.22f, 0.16f);
        private static readonly Color HenComb = C(0.92f, 0.20f, 0.18f);
        private static readonly Color HenBeak = C(0.99f, 0.80f, 0.30f);
        private static readonly Color HenLeg = C(0.96f, 0.66f, 0.22f);

        private static Color TurtlePlates(int x, int y, Color c) => (x + (y / 3) % 2 * 2) % 4 == 0 || y % 3 == 0 ? Darker(c, 0.78f) : c;

        private static Color BatFingers(int x, int y, Color c) => (x + y) % 4 == 0 ? Darker(c, 0.7f) : c;

        // ---------- Tortue (lente, carapace aux écailles, pattes courtes) ----------

        private static void TurtleLegs(VolumeCanvas cv, int lift1, int lift2)
        {
            cv.Piece(Capsule(5f, 12.5f, 4f, 15.5f - lift1, 1.1f), TurtleSkin, 1f);
            cv.Piece(Capsule(15f, 12.5f, 16f, 15.5f - lift2, 1.1f), TurtleSkin, 1f);
        }

        private static void TurtleHead(VolumeCanvas cv, float x, float y)
        {
            cv.Piece(Ellipse(x, y, 2.4f, 2f), TurtleSkin, 1.6f);
            cv.Piece(Ellipse(x, y + 1.2f, 1.2f, 0.5f), Darker(TurtleSkin, 1.15f), 0.5f);
            cv.Dot(Mathf.RoundToInt(x - 1f), Mathf.RoundToInt(y - 0.5f), Eye);
            cv.Dot(Mathf.RoundToInt(x + 1f), Mathf.RoundToInt(y - 0.5f), Eye);
        }

        private static void Turtle(VolumeCanvas cv, Facing facing, int frame)
        {
            int lift1 = frame == 1 ? 1 : 0, lift2 = frame == 2 ? 1 : 0;
            if (facing == Facing.Side)
            {
                foreach ((float lx, int lift, bool far) in new[] { (6.5f, lift2, true), (13f, lift1, true), (8f, lift1, false), (14.5f, lift2, false) })
                {
                    cv.Piece(Capsule(lx, 12.5f, lx, 15.5f - lift, 1f), far ? Darker(TurtleSkin, 0.75f) : TurtleSkin, 1f);
                }

                cv.Piece(Capsule(4.5f, 12.5f, 2.6f, 13.6f, 0.6f), TurtleSkin, 0.8f);
                cv.Piece(Union(Capsule(14.5f, 12f, 16.6f, 10.8f, 1.1f), Ellipse(17.2f, 10.6f, 1.8f, 1.4f)), TurtleSkin, 1.4f);
                cv.Dot(17, 10, Eye);
                cv.Piece((x, y) => Ellipse(10f, 10.6f, 6f, 3.8f)(x, y) && y < 12.8f, TurtleShell, 2.5f, TurtlePlates);
                cv.Piece(Capsule(4.4f, 12.6f, 15.6f, 12.6f, 0.8f), TurtleBelly, 1f);
                return;
            }

            bool back = facing == Facing.Up;
            TurtleLegs(cv, lift1, lift2);
            if (back) cv.Piece(Capsule(10f, 13.5f, 10f, 15.3f, 0.6f), TurtleSkin, 0.8f);
            cv.Piece((x, y) => Ellipse(10f, 9.4f, 6f, 4.2f)(x, y) && y < 12.8f, TurtleShell, 2.5f, TurtlePlates);
            cv.Piece(Capsule(4.5f, 12.4f, 15.5f, 12.4f, 0.8f), TurtleBelly, 1f);
            if (!back) TurtleHead(cv, 10f, 14.3f);
        }

        // ---------- Chauve-souris (vole à hauteur d'épaule, grandes ailes membraneuses) ----------

        private static void BatHead(VolumeCanvas cv, float x, float y, bool yawn)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                float ex = x + side * 1.6f;
                cv.Piece((px, py) => py > y - 4f && py < y - 1f && Mathf.Abs(px - ex) < (py - y + 4f) * 0.45f, BatFur, 1f);
                cv.Dot(Mathf.RoundToInt(ex), Mathf.RoundToInt(y - 2f), Pink);
            }

            cv.Piece(Ellipse(x, y, 2.2f, 1.9f), BatFur, 1.8f);
            int ix = Mathf.RoundToInt(x), iy = Mathf.RoundToInt(y);
            cv.Dot(ix - 1, iy - 1, Eye);
            cv.Dot(ix + 1, iy - 1, Eye);
            if (yawn) cv.Dot(ix, iy + 1, Pink);
            else cv.Dot(ix, iy + 1, White);   // un petit croc
        }

        private static void Bat(VolumeCanvas cv, Facing facing, int frame)
        {
            float lift = frame == 1 ? -1f : 0f;
            bool up = frame == 1;
            if (facing == Facing.Side)
            {
                cv.Piece(up ? Union(Ellipse(8f, 4.5f + lift, 3f, 2.2f), Ellipse(5f, 3f + lift, 2.4f, 1.5f))
                    : Union(Ellipse(8f, 11f + lift, 3.4f, 2f), Ellipse(4.6f, 12f + lift, 2.4f, 1.5f)), BatWing, 1.2f, BatFingers);
                cv.Piece(Ellipse(10f, 9f + lift, 2.8f, 2.4f), BatFur, 2f);
                cv.Piece((x, y) => y > 3f + lift && y < 6f + lift && Mathf.Abs(x - 12.4f) < (y - 3f - lift) * 0.45f, BatFur, 1f);
                cv.Piece(Ellipse(13f, 7.2f + lift, 1.9f, 1.7f), BatFur, 1.6f);
                cv.Dot(13, Mathf.RoundToInt(6.5f + lift), Eye);
                cv.Dot(15, Mathf.RoundToInt(7.5f + lift), Darker(BatFur, 0.6f));
                return;
            }

            bool back = facing == Facing.Up;
            foreach (float side in new[] { -1f, 1f })
            {
                float wy = 8.5f + lift + (up ? -2.5f : 0.5f);
                cv.Piece(Union(Ellipse(10f + side * 4.4f, wy, 3.2f, 2.2f), Ellipse(10f + side * 7.3f, wy + (up ? -1.5f : 1f), 2.3f, 1.7f)),
                    back ? Darker(BatWing, 0.85f) : BatWing, 1.2f, BatFingers);
            }

            cv.Piece(Ellipse(10f, 9.5f + lift, 2.2f, 2.8f), BatFur, 2f);
            if (back)
            {
                cv.Piece(Ellipse(10f, 6f + lift, 2.1f, 1.8f), BatFur, 1.6f);
                return;
            }

            BatHead(cv, 10f, 6.2f + lift, false);
        }

        // ---------- Toucan (vole à hauteur d'épaule, noir, gorge jaune, bec orange géant) ----------

        private static void ToucanFace(VolumeCanvas cv, float x, float y, bool open)
        {
            cv.Piece(Ellipse(x, y, 2.6f, 2.3f), ToucanBlack, 2f);
            int ix = Mathf.RoundToInt(x), iy = Mathf.RoundToInt(y);
            foreach (int ex in new[] { ix - 2, ix + 1 })
            {
                cv.Dot(ex, iy - 1, ToucanRing);
                cv.Dot(ex + 1, iy - 1, ToucanRing);
                cv.Dot(ex + (ex < ix ? 1 : 0), iy - 1, Eye);
            }

            // Le grand bec vu de face : il descend sur la gorge, pointe noire ; ouvert, les deux moitiés s'écartent.
            float gap = open ? 0.9f : 0f;
            cv.Piece(Capsule(x - gap, y + 1.4f, x - gap * 1.6f, y + 6f, 1.7f), ToucanBeak, 1.2f, (px, py, c) => py >= y + 6.3f ? ToucanBlack : py <= y + 1.6f ? C(0.70f, 0.86f, 0.30f) : c);
            if (open) cv.Piece(Capsule(x + gap, y + 1.2f, x + gap * 1.6f, y + 4.5f, 1f), Darker(ToucanBeak, 0.85f), 1f);
        }

        private static void Toucan(VolumeCanvas cv, Facing facing, int frame)
        {
            float lift = frame == 1 ? -1f : 0f;
            bool wingsUp = frame == 1;
            if (facing == Facing.Side)
            {
                cv.Piece(Capsule(6f, 9.5f + lift, 2.5f, 12.5f + lift, 1.1f), ToucanBlack, 1f);
                cv.Piece(Ellipse(9.2f, 8.8f + lift, 3.8f, 3f), ToucanBlack, 2.5f);
                cv.Dot(7, Mathf.RoundToInt(11f + lift), ToucanRed);
                cv.Piece(Ellipse(11.6f, 8f + lift, 1.6f, 1.9f), ToucanThroat, 1.5f);
                cv.Piece(wingsUp ? Capsule(9f, 7.5f + lift, 6f, 2.5f + lift, 1.6f) : Capsule(9f, 8.5f + lift, 6.5f, 11.5f + lift, 1.8f), Darker(ToucanBlack, 1.3f), 1.5f);
                cv.Piece(Ellipse(12.2f, 5.8f + lift, 2.4f, 2.2f), ToucanBlack, 2f);
                cv.Dot(12, Mathf.RoundToInt(5f + lift), ToucanRing);
                cv.Dot(13, Mathf.RoundToInt(5f + lift), Eye);
                cv.Piece((x, y) => x > 13.6f && x < 19.6f && y > 4.4f + lift + (x - 13.6f) * 0.2f && y < 7.8f + lift - (x - 13.6f) * 0.32f,
                    ToucanBeak, 1.2f, (x, y, c) => x >= 18 ? ToucanBlack : y <= 5 + lift + (x - 13.6f) * 0.2f ? C(0.70f, 0.86f, 0.30f) : c);
                return;
            }

            bool back = facing == Facing.Up;
            cv.Piece(Capsule(10f, 10f + lift, 10f, 14f + lift, 1.4f), ToucanBlack, 1f);
            foreach (float side in new[] { -1f, 1f })
            {
                cv.Piece(Capsule(10f + side * 3f, 7f + lift, 10f + side * (wingsUp ? 6.5f : 4.5f), wingsUp ? 3f + lift : 11f + lift, 1.5f), Darker(ToucanBlack, 1.3f), 1.5f);
            }

            cv.Piece(Ellipse(10f, 8.8f + lift, 3.4f, 3.6f), ToucanBlack, 2.5f);
            if (back)
            {
                cv.Piece(Ellipse(10f, 5f + lift, 2.6f, 2.3f), ToucanBlack, 2f);
                cv.Dot(10, Mathf.RoundToInt(12f + lift), ToucanRed);
                return;
            }

            cv.Piece(Ellipse(10f, 8.4f + lift, 2.2f, 1.9f), ToucanThroat, 1.5f);
            ToucanFace(cv, 10f, 4.8f + lift, false);
        }

        // ---------- Poule (rousse, crête rouge ; la tête va et vient en marchant) ----------

        /// <summary>La poule de face ; <paramref name="peck"/> abaisse la tête vers le sol (elle picore).</summary>
        private static void HenFront(VolumeCanvas cv, float peck, int lift1, int lift2)
        {
            foreach ((float lx, int lift) in new[] { (8.5f, lift1), (11.5f, lift2) })
            {
                cv.Piece(Capsule(lx, 13.5f, lx, 16f - lift, 0.5f), HenLeg, 0.6f);
                cv.Piece(Capsule(lx - 0.8f, 16f - lift, lx + 0.8f, 16f - lift, 0.45f), HenLeg, 0.5f);
            }

            cv.Piece(Ellipse(10f, 6.5f, 2.2f, 2.4f), HenTail, 1.5f);   // la queue dépasse derrière
            foreach (float side in new[] { -1f, 1f }) cv.Piece(Ellipse(10f + side * 3.6f, 11f, 1.4f, 2.4f), Darker(HenFeather, 0.8f), 1.2f);
            cv.Piece(Ellipse(10f, 10.8f, 3.9f, 3.5f), HenFeather, 2.5f, (x, y, c) => (x + y * 2) % 5 == 0 ? Darker(c, 0.88f) : c);
            float hy = 6f + peck;
            cv.Piece(Union(Ellipse(9.5f, hy - 2.3f, 0.8f, 0.9f), Ellipse(10.6f, hy - 2.6f, 0.8f, 1f)), HenComb, 1f);
            cv.Piece(Ellipse(10f, hy, 2.1f, 2f), HenFeather, 1.8f);
            cv.Dot(9, Mathf.RoundToInt(hy - 0.5f), Eye);
            cv.Dot(11, Mathf.RoundToInt(hy - 0.5f), Eye);
            cv.Piece(Ellipse(10f, hy + 1.1f, 0.8f, 0.7f), HenBeak, 0.8f);
            cv.Dot(10, Mathf.RoundToInt(hy + 2f), HenComb);
        }

        private static void Hen(VolumeCanvas cv, Facing facing, int frame)
        {
            int lift1 = frame == 1 ? 1 : 0, lift2 = frame == 2 ? 1 : 0;
            float bob = frame == 1 ? 1f : 0f;
            if (facing == Facing.Side)
            {
                cv.Piece(Capsule(9f, 13f, 9f + lift1 * 0.8f, 16f - lift1, 0.5f), HenLeg, 0.6f);
                cv.Piece(Capsule(11f, 13f, 11f + lift2 * 0.8f, 16f - lift2, 0.5f), HenLeg, 0.6f);
                cv.Piece(Union(Capsule(6f, 10f, 3.5f, 5f, 1.2f), Capsule(6.5f, 10f, 5f, 4.5f, 1f)), HenTail, 1.2f);
                cv.Piece(Ellipse(9.5f, 10.5f, 4.5f, 3.4f), HenFeather, 2.5f, (x, y, c) => (x + y * 2) % 5 == 0 ? Darker(c, 0.88f) : c);
                cv.Piece(Ellipse(9f, 10.6f, 2.6f, 1.7f), Darker(HenFeather, 0.8f), 1.2f);
                float hx = 13.5f + bob, hy = 6.2f + bob * 0.5f;
                cv.Piece(Union(Ellipse(hx - 0.6f, hy - 2.2f, 0.8f, 0.9f), Ellipse(hx + 0.6f, hy - 2.4f, 0.8f, 0.9f)), HenComb, 1f);
                cv.Piece(Ellipse(hx, hy, 2f, 2f), HenFeather, 1.8f);
                cv.Piece((x, y) => x > hx + 1.6f && x < hx + 3.6f - Mathf.Abs(y - hy - 0.2f) * 1.6f && Mathf.Abs(y - hy - 0.2f) < 0.9f, HenBeak, 0.8f);
                cv.Dot(Mathf.RoundToInt(hx + 1f), Mathf.RoundToInt(hy + 1.8f), HenComb);
                cv.Dot(Mathf.RoundToInt(hx + 0.5f), Mathf.RoundToInt(hy - 0.5f), Eye);
                return;
            }

            if (facing == Facing.Down)
            {
                HenFront(cv, bob * 0.5f, lift1, lift2);
                return;
            }

            foreach ((float lx, int lift) in new[] { (8.5f, lift1), (11.5f, lift2) }) cv.Piece(Capsule(lx, 13.5f, lx, 16f - lift, 0.5f), HenLeg, 0.6f);
            cv.Piece(Ellipse(10f, 5.6f + bob * 0.5f, 2f, 1.9f), HenFeather, 1.6f);
            cv.Piece(Ellipse(10f, 3.6f + bob * 0.5f, 0.9f, 0.8f), HenComb, 1f);
            cv.Piece(Ellipse(10f, 10.8f, 3.9f, 3.5f), HenFeather, 2.5f, (x, y, c) => (x + y * 2) % 5 == 0 ? Darker(c, 0.88f) : c);
            cv.Piece(Union(Capsule(9f, 10f, 8.5f, 5.5f, 1.2f), Capsule(11f, 10f, 11.5f, 5.5f, 1.2f)), HenTail, 1.2f);
        }

        // ---------- Chat ----------

        private static void Cat(VolumeCanvas cv, Facing facing, int frame)
        {
            Color fur = CatFur;
            System.Func<int, int, Color, Color> stripes = (x, y, c) => (x + y / 2) % 4 == 0 ? CatStripe : c;
            int lift1 = frame == 1 ? 1 : 0, lift2 = frame == 2 ? 1 : 0;

            if (facing == Facing.Side)
            {
                cv.Piece(Union(Capsule(5f, 11f, 3f, 6f, 1.1f), Capsule(3f, 6f, 4f, 3.5f, 1.1f)), fur, 1.2f, stripes);   // queue dressée
                foreach ((float lx, int lift, bool far) in new[] { (7f, lift2, true), (13f, lift1, true), (8.5f, lift1, false), (14.5f, lift2, false) })
                {
                    cv.Piece(Capsule(lx, 12f, lx + (lift > 0 ? 0.8f : 0f), 15.5f - lift, 1f), far ? Darker(fur, 0.75f) : fur, 1f);
                }

                cv.Piece(Ellipse(10.5f, 11f, 5.5f, 3.2f), fur, 2.5f, stripes);
                cv.Piece(Ellipse(15.5f, 7.5f, 3.2f, 3f), fur, 2f, stripes);
                cv.Piece((x, y) => y > 3 && y < 6 && Mathf.Abs(x - 14.5f) < (y - 3f) * 0.7f, fur, 1f);
                cv.Piece((x, y) => y > 3 && y < 6 && Mathf.Abs(x - 17f) < (y - 3f) * 0.7f, fur, 1f);
                cv.Piece(Ellipse(17.6f, 8.8f, 1.4f, 1.1f), White, 1f);
                cv.Dot(16, 7, Eye);
                return;
            }

            bool back = facing == Facing.Up;
            if (back) cv.Piece(Union(Capsule(12f, 13f, 15f, 10f, 1.1f), Capsule(15f, 10f, 15.5f, 6.5f, 1.1f)), fur, 1.2f, stripes);
            else cv.Piece(Union(Capsule(14.5f, 13f, 15.5f, 8f, 1.1f), Capsule(15.5f, 8f, 14.5f, 6f, 1.1f)), fur, 1.2f, stripes);

            foreach ((float lx, int lift) in new[] { (8f, lift1), (12f, lift2) })
            {
                cv.Piece(Capsule(lx, 13.5f, lx, 16f - lift, 1.1f), fur, 1f);
            }

            cv.Piece(Ellipse(10f, 12.5f, 3.8f, 3f), back ? Darker(fur, 0.92f) : fur, 2.5f, stripes);
            if (!back) cv.Piece(Ellipse(10f, 12.8f, 1.7f, 2f), White, 1.5f);   // poitrail clair
            cv.Piece(Ellipse(10f, back ? 8f : 7.5f, 3.8f, 3.3f), fur, 2f, stripes);
            cv.Piece((x, y) => y > 2.5f && y < 5.5f && Mathf.Abs(x - 7.5f) < (y - 2.5f) * 0.7f, fur, 1f);
            cv.Piece((x, y) => y > 2.5f && y < 5.5f && Mathf.Abs(x - 12.5f) < (y - 2.5f) * 0.7f, fur, 1f);
            if (back) return;
            cv.Piece(Ellipse(10f, 9.3f, 1.8f, 1.4f), White, 1f);   // museau
            cv.Dot(8, 7, Eye);
            cv.Dot(12, 7, Eye);
            cv.Dot(10, 9, Pink);
        }

        // ---------- Bouledogue français ----------

        /// <summary>Trapu, pattes courtes, grandes oreilles de chauve-souris dressées, face plate au masque sombre, robe fauve.</summary>
        private static void Bulldog(VolumeCanvas cv, Facing facing, int frame)
        {
            Color fur = DogFur;
            int lift1 = frame == 1 ? 1 : 0, lift2 = frame == 2 ? 1 : 0;
            if (facing == Facing.Side)
            {
                cv.Piece(Ellipse(4.6f, 10.5f + (frame == 1 ? -0.5f : 0f), 1.2f, 1.1f), fur, 1f);   // queue en tire-bouchon
                foreach ((float lx, int lift, bool far) in new[] { (7f, lift2, true), (13f, lift1, true), (8.5f, lift1, false), (14.5f, lift2, false) })
                {
                    cv.Piece(Capsule(lx, 13f, lx + (lift > 0 ? 0.8f : 0f), 15.5f - lift, 1.2f), far ? Darker(fur, 0.75f) : fur, 1f);
                }

                cv.Piece(Ellipse(10.5f, 11.5f, 5.6f, 3.6f), fur, 3f);
                cv.Piece(Ellipse(12f, 13.2f, 3f, 1.5f), White, 1.5f);                     // poitrail
                cv.Piece(Ellipse(15.5f, 8.2f, 3.5f, 3.3f), fur, 2.5f);                    // grosse tête ronde
                cv.Piece(Ellipse(14.2f, 4.8f, 1.7f, 1.9f), fur, 1.2f, (x, y, c) => y > 4 && Mathf.Abs(x - 14.2f) < 0.7f ? Pink : c);   // oreille dressée, arrondie
                cv.Piece(Ellipse(18.2f, 9.4f, 1.5f, 1.4f), Mask, 1.2f);                   // museau court et sombre
                cv.Dot(19, 9, Eye);
                cv.Dot(16, 7, Eye);
                return;
            }

            bool back = facing == Facing.Up;
            if (back) cv.Piece(Ellipse(10f, 11.5f, 1.2f, 1f), fur, 1f);   // queue
            foreach ((float lx, int lift) in new[] { (7.5f, lift1), (12.5f, lift2) })
            {
                cv.Piece(Capsule(lx, 14f, lx, 16f - lift, 1.3f), fur, 1f);
            }

            cv.Piece(Ellipse(10f, 12.8f, 4.4f, 3.2f), back ? Darker(fur, 0.92f) : fur, 3f);
            if (!back) cv.Piece(Ellipse(10f, 13.4f, 2f, 1.8f), White, 1.5f);   // poitrail
            // Grandes oreilles de chauve-souris, intérieur rose de face.
            foreach (float side in new[] { -1f, 1f })
            {
                float ex = 10f + side * 3.9f;
                cv.Piece(Ellipse(ex, 4.4f, 1.9f, 2.1f), fur, 1.2f, back ? null : (System.Func<int, int, Color, Color>)((x, y, c) => y > 3 && Mathf.Abs(x - ex) < 0.8f ? Pink : c));
            }

            cv.Piece(Ellipse(10f, back ? 8.4f : 8f, 4.7f, 3.4f), fur, 2.5f);   // tête large
            if (back) return;
            cv.Piece(Ellipse(10f, 9.6f, 2.4f, 1.5f), Mask, 1.2f);                // face plate, masque sombre
            cv.Dot(8, 7, Eye);
            cv.Dot(12, 7, Eye);
            cv.Dot(10, 9, Eye);
            cv.Dot(10, 11, Pink);   // langue
        }

        // ---------- Perroquet (vole à hauteur d'épaule, ailes battantes) ----------

        private static void Parrot(VolumeCanvas cv, Facing facing, int frame)
        {
            float lift = frame == 1 ? -1f : 0f;   // petit coup d'aile vers le haut
            bool wingsUp = frame == 1;
            if (facing == Facing.Side)
            {
                cv.Piece(Union(Capsule(6f, 9f + lift, 2.5f, 12f + lift, 1.2f), Capsule(6f, 9.5f + lift, 3f, 13.5f + lift, 0.9f)), Wing, 1f);   // queue
                cv.Piece(Ellipse(9.5f, 8f + lift, 4f, 3f), Feather, 2.5f);
                cv.Piece(wingsUp ? Capsule(9f, 7f + lift, 6f, 2f + lift, 1.6f) : Capsule(9f, 8f + lift, 6.5f, 11f + lift, 1.8f), Wing, 1.5f);
                cv.Piece(Ellipse(13f, 5.5f + lift, 2.8f, 2.6f), Feather, 2f);
                cv.Piece(Ellipse(12.5f, 3.2f + lift, 1.6f, 1f), Crest, 1f);
                cv.Piece((x, y) => y > 4.5f + lift && y < 8f + lift && x > 15f && x < 17.5f - (y - 4.5f - lift) * 0.5f, Beak, 1f);
                cv.Dot(14, Mathf.RoundToInt(5f + lift), Eye);
                return;
            }

            bool back = facing == Facing.Up;
            cv.Piece(Capsule(10f, 10f + lift, 10f, 14f + lift, 1.4f), Wing, 1f);   // queue
            foreach (float side in new[] { -1f, 1f })
            {
                cv.Piece(Capsule(10f + side * 3f, 7f + lift, 10f + side * (wingsUp ? 6.5f : 4.5f), wingsUp ? 3f + lift : 11f + lift, 1.5f), Wing, 1.5f,
                    (x, y, c) => Mathf.Abs(x - 10f) > 6.5f ? Darker(c, 0.85f) : c);
            }

            cv.Piece(Ellipse(10f, 8.5f + lift, 3.5f, 3.6f), Feather, 2.5f, back ? null : (System.Func<int, int, Color, Color>)((x, y, c) => y > 9 + lift ? C(0.98f, 0.86f, 0.30f) : c));
            cv.Piece(Ellipse(10f, 4.8f + lift, 2.8f, 2.5f), Feather, 2f);
            cv.Piece(Ellipse(10f, 2.4f + lift, 1.4f, 1f), Crest, 1f);
            if (back) return;
            cv.Piece(Ellipse(10f, 6.3f + lift, 1.2f, 1.4f), Beak, 1f);
            cv.Dot(8, Mathf.RoundToInt(4.5f + lift), Eye);
            cv.Dot(11, Mathf.RoundToInt(4.5f + lift), Eye);
        }

        // ---------- Manchot (se dandine : le corps penche d'un côté puis de l'autre) ----------

        private static void Penguin(VolumeCanvas cv, Facing facing, int frame)
        {
            float sway = frame == 1 ? -0.7f : frame == 2 ? 0.7f : 0f;
            int lift1 = frame == 1 ? 1 : 0, lift2 = frame == 2 ? 1 : 0;
            float flap = frame == 0 ? 0f : 1f;
            if (facing == Facing.Side)
            {
                cv.Piece(Ellipse(10.5f + sway * 0.4f, 16f - lift1 * 0.6f, 1.8f, 0.9f), PenguinBeak, 0.8f);   // pied
                cv.Piece(Ellipse(9.8f, 10.5f, 4f, 5.6f), PenguinBlack, 2.5f);
                cv.Piece(Ellipse(11.6f, 11.3f, 2.3f, 4.3f), White, 1.8f);                                     // ventre blanc
                cv.Piece(Ellipse(10.8f, 7f, 1.6f, 1.2f), PenguinNeck, 1f);                                     // tache jaune du cou
                cv.Piece(Capsule(9f, 8.5f, 8f - flap, 13.5f, 1.1f), Darker(PenguinBlack, 0.85f), 1.2f);       // aileron
                cv.Piece((x, y) => y > 5.2f && y < 7f && x > 13f && x < 16.5f - (y - 5.2f) * 0.9f, PenguinBeak, 1f);
                cv.Dot(12, 5, White);
                cv.Dot(12, 6, Eye);
                return;
            }

            bool back = facing == Facing.Up;
            foreach ((float fx, int lift) in new[] { (8.3f, lift1), (11.7f, lift2) })
            {
                cv.Piece(Ellipse(fx, 16f - lift * 0.6f, 1.6f, 0.9f), PenguinBeak, 0.8f);
            }

            foreach (float side in new[] { -1f, 1f })
            {
                float sx = 10f + sway + side * 4f;
                cv.Piece(Capsule(sx, 8.5f, sx + side * (1f + flap), 13.2f - flap, 1.1f), Darker(PenguinBlack, 0.85f), 1.2f);
            }

            cv.Piece(Ellipse(10f + sway, 10.5f, 4.2f, 5.6f), PenguinBlack, 2.5f);
            if (back) return;
            cv.Piece(Ellipse(10f + sway, 11.6f, 2.9f, 4.1f), White, 1.8f);
            cv.Piece(Ellipse(10f + sway, 7.4f, 2.4f, 1f), PenguinNeck, 1f);
            int ex = Mathf.RoundToInt(sway);
            cv.Dot(8 + ex, 5, Eye);
            cv.Dot(12 + ex, 5, Eye);
            cv.Piece(Ellipse(10f + sway, 6.4f, 0.9f, 0.8f), PenguinBeak, 0.8f);
        }

        // ---------- Petit crocodile (long et bas, pattes écartées, écailles du dos) ----------

        private static void Crocodile(VolumeCanvas cv, Facing facing, int frame)
        {
            Color skin = CrocSkin;
            System.Func<int, int, Color, Color> scutes = (x, y, c) => (x + y) % 3 == 0 ? Darker(c, 0.8f) : c;
            int lift1 = frame == 1 ? 1 : 0, lift2 = frame == 2 ? 1 : 0;
            float wag = frame == 1 ? -0.6f : frame == 2 ? 0.6f : 0f;
            if (facing == Facing.Side)
            {
                foreach ((float lx, int lift, bool far) in new[] { (6.5f, lift2, true), (12f, lift1, true), (7.5f, lift1, false), (13f, lift2, false) })
                {
                    cv.Piece(Capsule(lx, 13.5f, lx + 0.8f, 15.6f - lift, 0.9f), far ? Darker(skin, 0.72f) : skin, 1f);
                }

                cv.Piece(Union(Capsule(0.6f, 11.6f + wag, 4f, 12.2f, 0.9f), Capsule(3f, 12.2f, 6f, 12f, 1.6f)), skin, 1.2f, scutes);   // queue
                cv.Piece(Ellipse(9.2f, 11.8f, 4.8f, 2.9f), skin, 2.4f, (x, y, c) => y >= 13 ? CrocBelly : scutes(x, y, c));
                cv.Piece(Capsule(13.5f, 11.8f, 18.8f, 12.6f, 1.6f), skin, 1.6f, (x, y, c) => y >= 13 ? CrocBelly : c);   // museau
                cv.Piece(Ellipse(14.3f, 9.8f, 2.1f, 1.7f), skin, 1.5f);                                                  // bosse de l'oeil
                cv.Dot(14, 9, CrocEye);
                cv.Dot(15, 9, Eye);
                cv.Dot(18, 11, Eye);                                                                                     // narine
                cv.Dot(15, 13, White);                                                                                   // petites dents
                cv.Dot(17, 13, White);
                return;
            }

            bool back = facing == Facing.Up;
            // Rangées d'écailles du dos (seulement sur le corps, une sur deux).
            System.Func<int, int, Color, Color> rows = (x, y, c) => y % 2 == 0 && x % 2 == 1 ? Darker(c, 0.82f) : c;
            // Pattes courtes écartées sur les côtés, avant et arrière.
            float frontY = back ? 7f : 12f, hindY = back ? 11.5f : 8f;
            foreach ((float ly, int lift) in new[] { (frontY, lift1), (hindY, lift2) })
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    int l = frame == 0 ? 0 : side < 0 ? lift : 1 - lift;
                    cv.Piece(Capsule(10f + side * 3f, ly, 10f + side * 5.8f, ly + 1.4f - l, 1f), Darker(skin, 0.9f), 1f);
                }
            }

            if (back)
            {
                cv.Piece(Union(Capsule(10f, 11f, 10f + wag, 14.5f, 1.6f), Capsule(10f + wag, 14f, 10f + wag * 2f, 17f, 0.9f)), skin, 1.2f, rows);   // queue
                cv.Piece(Ellipse(10f, 9.2f, 4f, 3.8f), skin, 2.4f, rows);
                cv.Piece(Ellipse(10f, 4.4f, 3.2f, 2.4f), skin, 2f);                                     // tête
                cv.Piece(Ellipse(10f, 2.4f, 2.4f, 1.4f), skin, 1.4f);                                   // museau qui s'éloigne
                cv.Dot(8, 4, CrocEye);
                cv.Dot(12, 4, CrocEye);
                return;
            }

            cv.Piece(Capsule(10f + wag, 5f, 10f + wag * 1.5f, 2.5f, 1.1f), Darker(skin, 0.85f), 1f);   // queue au loin
            cv.Piece(Ellipse(10f, 8.4f, 4.2f, 3.2f), skin, 2.4f, rows);                             // corps
            cv.Piece(Ellipse(10f, 11.6f, 3.6f, 2.2f), skin, 2f);                                    // tête large et plate
            cv.Piece(Ellipse(10f, 14.2f, 3f, 1.9f), skin, 1.6f, (x, y, c) => y >= 15 ? CrocBelly : c);   // museau arrondi vers nous
            foreach (float ex in new[] { 7.5f, 12.5f })
            {
                cv.Piece(Ellipse(ex, 10.2f, 1.4f, 1.2f), skin, 1.4f);                               // bosses des yeux
            }

            cv.Dot(7, 10, CrocEye);
            cv.Dot(8, 10, Eye);
            cv.Dot(12, 10, CrocEye);
            cv.Dot(11, 10, Eye);
            cv.Dot(9, 13, Eye);                                                                     // narines
            cv.Dot(10, 13, Eye);
            cv.Dot(8, 15, White);                                                                   // petites dents
            cv.Dot(11, 15, White);
        }

        // ---------- Grosse araignée (mygale velue, genoux orange, 8 pattes qui avancent par paires) ----------

        private static void SpiderLeg(VolumeCanvas cv, float x0, float y0, float kx, float ky, float fx, float fy, Color hair, float thick = 0.75f)
        {
            System.Func<int, int, Color, Color> band = (x, y, c) =>
                Mathf.Abs(x + 0.5f - kx) < 1f && Mathf.Abs(y + 0.5f - ky) < 1f ? SpiderBand : c;
            cv.Piece(Union(Capsule(x0, y0, kx, ky, thick), Capsule(kx, ky, fx, fy, thick - 0.1f)), hair, 1f, band);
        }

        private static void Spider(VolumeCanvas cv, Facing facing, int frame)
        {
            Color hair = SpiderHair;
            System.Func<int, int, Color, Color> fuzz = (x, y, c) => (x * 7 + y * 13) % 5 == 0 ? Darker(c, 1.2f) : (x * 3 + y * 5) % 7 == 0 ? Darker(c, 0.8f) : c;
            if (facing == Facing.Side)
            {
                // Pattes du côté lointain, puis corps, puis pattes du côté proche ; elles lèvent par paires.
                // Les pattes font de grandes arches : genoux bien au-dessus du corps, pieds étalés au sol.
                for (int i = 0; i < 4; i++)
                {
                    float bx = 10f + i * 0.8f;
                    float foot = 1.5f + i * 5.3f;
                    bool lifted = frame != 0 && (i % 2 == 0) == (frame == 1);
                    SpiderLeg(cv, bx, 11.5f, (bx + foot) / 2f, 6.2f + Mathf.Abs(i - 1.5f) * 0.7f, foot, lifted ? 14.8f : 16f, Darker(hair, 0.6f), 0.5f);
                }

                cv.Piece(Ellipse(6.5f, 11.4f, 3.9f, 2.9f), hair, 2.5f, (x, y, c) => (x == 5 || x == 6) && y == 10 ? SpiderBand : fuzz(x, y, c));   // abdomen
                cv.Piece(Ellipse(12.2f, 12.2f, 2.6f, 2f), hair, 2f, fuzz);                                                                   // céphalothorax
                for (int i = 0; i < 4; i++)
                {
                    float bx = 10.6f + i * 0.8f;
                    float foot = 3f + i * 5.2f;
                    bool lifted = frame != 0 && (i % 2 == 1) == (frame == 1);
                    SpiderLeg(cv, bx, 12.5f, (bx + foot) / 2f, 5.2f + Mathf.Abs(i - 1.5f) * 0.7f, foot, lifted ? 15f : 16.3f, hair, 0.6f);
                }

                cv.Piece(Capsule(14.6f, 13f, 15.6f, 14.8f, 0.6f), Darker(hair, 0.6f), 0.8f);   // chélicère
                cv.Dot(13, 11, Eye);
                cv.Dot(14, 11, White);
                return;
            }

            bool back = facing == Facing.Up;
            for (int i = 0; i < 4; i++)
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    bool lifted = frame != 0 && ((i + (side < 0 ? 0 : 1)) % 2 == 0) == (frame == 1);
                    float by = 9.5f + i * 0.9f;
                    float kx = 10f + side * (4.5f + Mathf.Abs(i - 1.5f) * 0.6f);
                    float ky = 5.5f + i * 2.4f - (lifted ? 1f : 0f);
                    float fx = 10f + side * (8.2f - Mathf.Abs(i - 1.5f) * 0.5f);
                    float fy = 6.5f + i * 3.1f - (lifted ? 1.2f : 0f);
                    SpiderLeg(cv, 10f + side * 1.5f, by, kx, ky, fx, Mathf.Min(16.5f, fy), i < 2 ? hair : Darker(hair, 0.85f));
                }
            }

            if (back)
            {
                cv.Piece(Ellipse(10f, 9f, 2.7f, 2.3f), hair, 2f, fuzz);
                cv.Piece(Ellipse(10f, 13f, 3.8f, 3.4f), hair, 2.5f, (x, y, c) => (x == 9 || x == 10) && y > 11 && y < 15 ? SpiderBand : fuzz(x, y, c));
                return;
            }

            cv.Piece(Ellipse(10f, 7.4f, 3.9f, 3.3f), Darker(hair, 0.9f), 2.5f, fuzz);   // abdomen derrière
            cv.Piece(Ellipse(10f, 11.4f, 3f, 2.4f), hair, 2f, fuzz);                    // céphalothorax
            cv.Piece(Capsule(9f, 13f, 9f, 14.6f, 0.6f), Darker(hair, 0.6f), 0.8f);      // chélicères
            cv.Piece(Capsule(11f, 13f, 11f, 14.6f, 0.6f), Darker(hair, 0.6f), 0.8f);
            cv.Dot(9, 11, Eye);
            cv.Dot(11, 11, Eye);
            cv.Dot(10, 10, Eye);
            cv.Dot(9, 10, White);
            cv.Dot(11, 10, White);
        }
    }
}
