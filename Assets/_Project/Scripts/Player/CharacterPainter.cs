using UnityEngine;

namespace FishAndChill.Player
{
    /// <summary>
    /// Dessine le pêcheur en pixel art 16×24 selon son apparence (<see cref="CharacterLook"/>), en jeu comme dans
    /// l'éditeur : formes rondes éclairées par paliers (ombres froides, lumières chaudes), contour sélectif teinté,
    /// ombre douce au sol. Coiffures, chapeaux (paille, casquette, bob, bandana) et hauts (chemise à fleurs, t-shirt,
    /// débardeur, marinière) au choix. 3 images par direction (0 = à l'arrêt, 1 et 2 = pas de marche) ; le profil
    /// regarde à droite, la gauche en est le miroir. Tableaux [x, y] avec y depuis le bas ; pivot aux pieds.
    /// </summary>
    public static partial class CharacterPainter
    {
        public const int Width = 16;
        public const int Height = 24;

        private static readonly Color StrawHat = new Color(0.93f, 0.80f, 0.47f);
        private static readonly Color HatBand = new Color(0.82f, 0.24f, 0.22f);
        private static readonly Color CapColor = new Color(0.84f, 0.26f, 0.22f);
        private static readonly Color BobColor = new Color(0.66f, 0.68f, 0.50f);
        private static readonly Color BandanaColor = new Color(0.86f, 0.22f, 0.22f);
        private static readonly Color Blush = new Color(0.96f, 0.52f, 0.50f);
        private static readonly Color Lips = new Color(0.78f, 0.40f, 0.34f);
        private static readonly Color Eye = new Color(0.10f, 0.07f, 0.07f);
        private static readonly Color EyeLow = new Color(0.30f, 0.20f, 0.16f);
        private static readonly Color Petal = new Color(0.99f, 0.95f, 0.86f);
        private static readonly Color PetalPink = new Color(0.96f, 0.44f, 0.55f);
        private static readonly Color StripeWhite = new Color(0.96f, 0.96f, 0.93f);
        private static readonly Color StripeNavy = new Color(0.20f, 0.30f, 0.60f);
        private static readonly Color Sandal = new Color(0.52f, 0.32f, 0.18f);
        private static readonly Color OutlineColor = new Color(0.14f, 0.09f, 0.10f);
        private static readonly Color GroundShadow = new Color(0.05f, 0.10f, 0.06f, 0.24f);

        /// <summary>Lumière d'en haut à gauche, un peu de face.</summary>
        private static readonly Vector3 LightDirection = new Vector3(-0.45f, 0.70f, 0.55f).normalized;

        private const int HairShort = 0, HairSpiky = 1, HairBob = 2, HairLong = 3, HairPonytail = 4, HairBun = 5, HairShaved = 6;
        private const int HatNone = 0, HatStraw = 1, HatCap = 2, HatBob = 3, HatBandana = 4;
        private const int TopHawaiian = 0, TopTee = 1, TopTank = 2, TopStriped = 3;

        /// <summary>Couleurs d'une apparence.</summary>
        private sealed class Palette
        {
            public Color Skin, Hair, HairLight, Shirt, Shorts, Stripe;
            public int HairStyle, Hat, Top;
            public NpcExtras Extras;
            public Outfit Outfit;
            public bool Mannequin;

            /// <summary>Image du pas (0 à l'arrêt) : certaines tenues bougent avec.</summary>
            public int Step;

            /// <summary>Sous une tenue : pas de chapeau, un haut uni de la couleur de la tenue.</summary>
            private void Undress()
            {
                if (Outfit == Outfit.None) return;
                Hat = HatNone;
                Top = TopTee;
                Shirt = ShirtOf(Outfit);
            }

            public Palette(CharacterLook look)
            {
                look = CharacterOptions.Sanitize(look);
                Skin = CharacterOptions.SkinColors[look.Skin];
                Hair = CharacterOptions.HairColors[look.HairColor];
                var bright = new Color(Mathf.Min(1f, Hair.r * 1.5f + 0.04f), Mathf.Min(1f, Hair.g * 1.5f + 0.04f), Mathf.Min(1f, Hair.b * 1.5f + 0.04f));
                HairLight = Color.Lerp(Hair, bright, 0.5f);
                Shirt = CharacterOptions.TopColors[look.TopColor];
                Shorts = CharacterOptions.BottomColors[look.Bottom];
                Stripe = Shirt.r + Shirt.g + Shirt.b > 2.4f ? StripeNavy : StripeWhite;
                HairStyle = look.HairStyle;
                Hat = look.Hat;
                Top = look.Top;
                Outfit = look.Outfit;
                Undress();
            }

            public bool HasHat => Hat != HatNone;
            public Color Shaved => Color.Lerp(Skin, Hair, 0.55f);
        }

        /// <summary>Les 3 images de face (ou de dos).</summary>
        public static Color[,] Front(CharacterLook look, int frame, bool back) => DrawFront(new Palette(look), frame, back);

        /// <summary>Un habitant de face ou de dos : apparence de pêcheur plus ses <paramref name="extras"/>.</summary>
        public static Color[,] Front(CharacterLook look, NpcExtras extras, int frame, bool back) => DrawFront(new Palette(look) { Extras = extras }, frame, back);

        /// <summary>Une tenue exposée sur un mannequin de bois, sans visage ni cheveux (le dressing).</summary>
        public static Color[,] Mannequin(Outfit outfit)
        {
            var wood = new Color(0.88f, 0.74f, 0.56f);
            return DrawFront(new Palette(new CharacterLook { Outfit = outfit, HairStyle = HairShaved }) { Skin = wood, Hair = wood, HairLight = wood, Mannequin = true }, 0, false);
        }

        /// <summary>Les 3 images de profil, regard vers la droite.</summary>
        public static Color[,] Side(CharacterLook look, int frame) => DrawSide(new Palette(look), frame);

        /// <summary>Un habitant de profil, regard vers la droite.</summary>
        public static Color[,] Side(CharacterLook look, NpcExtras extras, int frame) => DrawSide(new Palette(look) { Extras = extras }, frame);

        /// <summary>Rangées gardées pour la tête du dormeur (depuis le haut) : cheveux, visage, menton.</summary>
        public const int SleepTop = 3, SleepBottom = 14;

        /// <summary>
        /// Tête du pêcheur endormi, vue de face, sans chapeau et les yeux fermés : posée sur l'oreiller pendant qu'il
        /// dort (le reste du corps est sous la couette). Image [x, y] de 16 × 12, y depuis le bas.
        /// </summary>
        public static Color[,] SleepingHead(CharacterLook look)
        {
            var p = new Palette(look) { Hat = HatNone };
            var c = new Canvas();
            c.Cylinder(4, 13, 11, 15, p.Shirt, Part.Shirt, roundTop: true);   // épaules, cachées par la couette
            c.Ellipse(8f, 10.2f, 3.75f, 3.1f, p.Skin, Part.Skin);
            DrawFace(c, p);

            // Yeux fermés : une petite paupière sombre à la place de chaque oeil.
            foreach (int x in new[] { 6, 9 })
            {
                c.Flat(x, 9, p.Skin, Part.Skin);
                c.Flat(x, 10, Color.Lerp(p.Skin, Eye, 0.7f), Part.Skin);
            }

            DrawHairFront(c, p);
            Color[,] full = c.Render();
            int rows = SleepBottom - SleepTop + 1;
            var head = new Color[Width, rows];
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    head[x, y] = full[x, Height - 1 - SleepBottom + y];
                }
            }

            return head;
        }

        // ---------- Toile : couleur de base + lumière par pixel (y compté depuis le HAUT) ----------

        private enum Part { None, Hat, Hair, Skin, Shirt, Shorts, Sandal, Tool }

        private sealed class Canvas
        {
            public readonly Color[,] Base = new Color[Width, Height];
            public readonly float[,] Light = new float[Width, Height];
            public readonly Part[,] Parts = new Part[Width, Height];

            public bool Inside(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

            public bool Is(int x, int y, Part part) => Inside(x, y) && Parts[x, y] == part;

            public bool Filled(int x, int y) => Inside(x, y) && Parts[x, y] != Part.None;

            public void Set(int x, int y, Color color, Part part, float light)
            {
                if (!Inside(x, y))
                {
                    return;
                }

                Base[x, y] = color;
                Light[x, y] = light;
                Parts[x, y] = part;
            }

            /// <summary>Change la couleur sans toucher à la lumière (motifs, détails).</summary>
            public void Paint(int x, int y, Color color, Part only = Part.None)
            {
                if (Inside(x, y) && Parts[x, y] != Part.None && (only == Part.None || Parts[x, y] == only))
                {
                    Base[x, y] = color;
                }
            }

            /// <summary>Change la couleur et la pièce, en gardant la lumière (cheveux posés sur la tête).</summary>
            public void Cover(int x, int y, Color color, Part part)
            {
                if (Filled(x, y))
                {
                    Base[x, y] = color;
                    Parts[x, y] = part;
                }
            }

            public void Flat(int x, int y, Color color, Part part) => Set(x, y, color, part, 1f);

            public void Darken(int x, int y, float amount)
            {
                if (Filled(x, y))
                {
                    Light[x, y] = Mathf.Max(0.4f, Light[x, y] - amount);
                }
            }

            public void Clear(int x, int y)
            {
                if (Inside(x, y))
                {
                    Parts[x, y] = Part.None;
                }
            }

            /// <summary>Ellipse éclairée comme une boule (centre en pixels, y depuis le haut), coupée sous <paramref name="maxY"/>.</summary>
            public void Ellipse(float cx, float cy, float rx, float ry, Color color, Part part, int maxY = Height)
            {
                for (int x = 0; x < Width; x++)
                {
                    for (int y = 0; y < Height && y <= maxY; y++)
                    {
                        float u = (x + 0.5f - cx) / rx;
                        float v = (y + 0.5f - cy) / ry;
                        float d = u * u + v * v;
                        if (d <= 1f)
                        {
                            Set(x, y, color, part, LightOf(u, -v, Mathf.Sqrt(1f - d)));
                        }
                    }
                }
            }

            /// <summary>« Cylindre » vertical (bras, jambes, torse), coins du haut arrondis si demandé.</summary>
            public void Cylinder(int x0, int y0, int x1, int y1, Color color, Part part, bool roundTop = false, float lightOffset = 0f)
            {
                float cx = (x0 + x1 + 1) * 0.5f;
                float half = Mathf.Max(0.5f, (x1 - x0 + 1) * 0.5f);
                for (int x = x0; x <= x1; x++)
                {
                    for (int y = y0; y <= y1; y++)
                    {
                        if (roundTop && y == y0 && (x == x0 || x == x1))
                        {
                            continue;
                        }

                        float u = Mathf.Clamp((x + 0.5f - cx) / half, -0.95f, 0.95f);
                        float top = y == y0 ? 0.5f : 0.1f;
                        Set(x, y, color, part, LightOf(u, top, Mathf.Sqrt(1f - u * u)) + lightOffset);
                    }
                }
            }

            public Color[,] Render()
            {
                var p = new Color[Width, Height];
                for (int x = 0; x < Width; x++)
                {
                    for (int y = 0; y < Height; y++)
                    {
                        if (Parts[x, y] != Part.None)
                        {
                            p[x, Height - 1 - y] = PixelShading.Shade(Base[x, y], Light[x, y]);
                        }
                    }
                }

                PixelShading.SelectiveOutline(p, OutlineColor, 0.6f);
                AddGroundShadow(p);
                return p;
            }

            private static float LightOf(float nx, float ny, float nz)
            {
                var normal = new Vector3(nx, ny, nz).normalized;
                float diffuse = Mathf.Max(0f, Vector3.Dot(normal, LightDirection));
                float light = 0.62f + 0.62f * diffuse;
                return Mathf.Round(light * 6f) / 6f;   // paliers nets, comme les poissons
            }
        }

        /// <summary>Ombre douce et transparente au sol, autour des pieds (après le contour).</summary>
        private static void AddGroundShadow(Color[,] p)
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < 2; y++)
                {
                    float u = (x + 0.5f - 8f) / 5.5f;
                    float v = (y + 0.5f - 0.6f) / 1.7f;
                    if (u * u + v * v <= 1f && !PixelShading.IsFilled(p, x, y))
                    {
                        p[x, y] = GroundShadow;
                    }
                }
            }
        }

        // ---------- Face et dos ----------

        /// <summary>Poses d'attente, de face (quand le joueur ne bouge plus) : regard à gauche, à droite, étirement en bâillant, pied qui tape.</summary>
        public const int IdleLookLeft = 0, IdleLookRight = 1, IdleStretch = 2, IdleTap = 3, IdlePoses = 4;

        /// <summary>Une pose d'attente, de face (<see cref="IdleLookLeft"/>…).</summary>
        public static Color[,] Idle(CharacterLook look, NpcExtras extras, int pose) => DrawFront(new Palette(look) { Extras = extras }, 0, false, pose);

        /// <summary>
        /// Une pose de pêche (<see cref="FishingPose"/>) dans une direction : la canne est tenue à droite du corps de face
        /// et de dos, devant lui de profil. La joie d'une prise se fait toujours de face.
        /// </summary>
        public static Color[,] Fishing(CharacterLook look, SpriteDirection direction, FishingPose pose)
        {
            var p = new Palette(look);
            if (pose == FishingPose.Cheer || direction == SpriteDirection.Down)
            {
                return DrawFront(p, 0, false, -1, pose);
            }

            if (direction == SpriteDirection.Up)
            {
                return DrawFront(p, 0, true, -1, pose);
            }

            Color[,] side = DrawSide(p, 0, pose);
            return direction == SpriteDirection.Left ? PixelShading.MirrorX(side) : side;
        }

        private static Color[,] DrawFront(Palette p, int frame, bool back, int idle = -1, FishingPose pose = FishingPose.None)
        {
            p.Step = frame;
            var c = new Canvas();

            // Jambes et sandales (une jambe se lève à chaque pas, ou le pied droit tape en attendant).
            DrawLegFront(c, p, 5, frame == 1, strapRight: false);
            DrawLegFront(c, p, 9, frame == 2 || idle == IdleTap, strapRight: true);

            // Short, avec l'entrejambe ouvert et l'ourlet plus sombre.
            c.Cylinder(4, 18, 11, 20, p.Shorts, Part.Shorts);
            c.Clear(7, 20);
            c.Clear(8, 20);
            for (int x = 4; x <= 11; x++)
            {
                c.Darken(x, 20, 0.1f);
            }

            // Haut, porté par-dessus le short ; bras qui se balancent.
            c.Cylinder(3, 13, 12, 18, p.Shirt, Part.Shirt, roundTop: true);
            if (idle == IdleStretch)
            {
                // Les deux bras tendus au-dessus de la tête.
                DrawArmRaised(c, p, 2, -0.7f);
                DrawArmRaised(c, p, 13, 0.7f);
            }
            else if (pose == FishingPose.DigLift || pose == FishingPose.DigPush)
            {
                DrawDigFront(c, p, pose == FishingPose.DigLift, back);
            }
            else if (pose != FishingPose.None)
            {
                DrawFishingArmsFront(c, p, pose, back);
            }
            else
            {
                DrawArmFront(c, p, 2, frame == 1 ? -1 : 0, -0.7f);
                DrawArmFront(c, p, 13, frame == 2 ? -1 : 0, 0.7f);
            }

            // Tête.
            if (back)
            {
                c.Ellipse(8f, 10.2f, 3.75f, 3.1f, p.HairStyle == HairShaved ? p.Shaved : p.Hair, Part.Hair);
                DecorateTopBack(c, p);
                DrawHairBack(c, p);
            }
            else
            {
                c.Ellipse(8f, 10.2f, 3.75f, 3.1f, p.Skin, Part.Skin);
                if (!p.Mannequin) DrawFace(c, p, idle);
                if (pose == FishingPose.Cheer)
                {
                    // Yeux plissés de joie et bouche grande ouverte.
                    foreach (int x in new[] { 6, 9 })
                    {
                        c.Flat(x, 9, p.Skin, Part.Skin);
                        c.Flat(x, 10, Color.Lerp(p.Skin, Eye, 0.75f), Part.Skin);
                    }

                    c.Flat(7, 12, new Color(0.40f, 0.12f, 0.12f), Part.Skin);
                    c.Flat(8, 12, new Color(0.40f, 0.12f, 0.12f), Part.Skin);
                }

                DecorateTopFront(c, p);
                DrawHairFront(c, p);
            }

            DrawHatFront(c, p, back);
            if (pose == FishingPose.Cast || pose == FishingPose.Cheer)
            {
                DrawArmRaised(c, p, 13, 0.7f);   // le bras levé passe devant le bord du chapeau
            }

            if (idle == IdleStretch)
            {
                // Les bras tendus passent devant le bord du chapeau.
                DrawArmRaised(c, p, 2, -0.7f);
                DrawArmRaised(c, p, 13, 0.7f);
            }

            return Finish(c, p, side: false, back);
        }

        /// <summary>
        /// Ajoute les vêtements et accessoires d'un habitant (<see cref="NpcExtras"/>) avant le rendu, puis, pour un enfant,
        /// tasse l'image (4 rangées en moins : bas du visage, torse, short et jambes ; les pieds restent en bas).
        /// </summary>
        private static Color[,] Finish(Canvas c, Palette p, bool side, bool back)
        {
            if (p.Outfit != Outfit.None)
            {
                DrawOutfit(c, p.Outfit, side, back, p.Step);
                return c.Render();
            }

            NpcExtras e = p.Extras;
            if (e == null)
            {
                return c.Render();
            }

            int x0 = side ? 5 : 4, x1 = side ? 10 : 11;
            if (e.HasPants)
            {
                Color boots = Color.Lerp(e.Pants, Color.black, 0.55f);
                for (int x = 3; x <= 12; x++)
                {
                    for (int y = 18; y <= 23; y++)
                    {
                        c.Paint(x, y, e.Pants, Part.Shorts);
                        if (y >= 21) c.Paint(x, y, e.Pants, Part.Skin);
                        c.Paint(x, y, boots, Part.Sandal);
                    }
                }
            }

            if (e.HasSkirt)
            {
                c.Cylinder(x0, 18, x1, 22, e.Skirt, Part.Shorts);
                for (int x = x0; x <= x1; x++) c.Darken(x, 22, 0.12f);
                if (e.HasHem)
                {
                    for (int x = x0; x <= x1; x++)
                    {
                        c.Paint(x, 20, e.Hem, Part.Shorts);
                        c.Paint(x, 22, e.Hem, Part.Shorts);
                    }
                }
            }

            if (e.HasRobe)
            {
                // Longue robe croisée à manches longues, ceinture plus sombre.
                c.Cylinder(x0, 18, x1, 22, e.Robe, Part.Shorts);
                Color fold = Color.Lerp(e.Robe, Color.black, 0.35f);
                for (int x = 0; x < Width; x++)
                {
                    for (int y = 12; y <= 18; y++) c.Paint(x, y, e.Robe, Part.Shirt);
                    for (int y = 16; y <= 17; y++) c.Paint(x, y, e.Robe, Part.Skin);
                    if (x >= x0 && x <= x1) c.Paint(x, 18, fold);
                }

                if (!side && !back)
                {
                    for (int i = 0; i < 4; i++) c.Paint(9 - i, 14 + i, fold, Part.Shirt);
                    for (int y = 19; y <= 22; y++) c.Paint(7, y, fold, Part.Shorts);
                }
            }

            if (e.HasApron)
            {
                // Tablier : bavette et tissu devant, noeud dans le dos.
                if (side)
                {
                    for (int y = 14; y <= 21; y++) c.Paint(y < 18 ? 10 : x1, y, e.Apron);
                    for (int y = 18; y <= 21; y++) c.Paint(x1 - 1, y, e.Apron);
                    c.Paint(x0, 17, e.Apron);
                }
                else if (back)
                {
                    for (int x = 4; x <= 11; x++) c.Paint(x, 17, e.Apron);
                    c.Paint(7, 18, e.Apron);
                    c.Paint(8, 19, e.Apron);
                }
                else
                {
                    for (int x = 6; x <= 9; x++) for (int y = 14; y <= 16; y++) c.Paint(x, y, e.Apron);
                    for (int x = 5; x <= 10; x++) for (int y = 17; y <= 21; y++) c.Paint(x, y, e.Apron);
                }
            }

            if (e.HasJacket)
            {
                // Veste de costume à manches longues ; devant, chemise blanche, cravate et badge doré.
                for (int x = 0; x < Width; x++)
                {
                    for (int y = 12; y <= 20; y++) c.Paint(x, y, e.Jacket, Part.Shirt);
                    for (int y = 16; y <= 17; y++) c.Paint(x, y, e.Jacket, Part.Skin);
                }

                Color shirt = new Color(0.95f, 0.95f, 0.92f), tie = new Color(0.66f, 0.16f, 0.18f), badge = new Color(1f, 0.82f, 0.30f);
                if (side)
                {
                    c.Paint(10, 13, shirt);
                    c.Paint(10, 14, tie);
                    c.Paint(8, 15, badge);
                }
                else if (!back)
                {
                    foreach (int x in new[] { 6, 7, 8, 9 }) c.Paint(x, 13, shirt);
                    c.Paint(7, 14, shirt);
                    c.Paint(8, 14, tie);
                    c.Paint(8, 15, tie);
                    c.Paint(8, 16, tie);
                    c.Paint(10, 15, badge);
                }
            }

            if (e.HasBeard && !back)
            {
                if (side) c.Ellipse(10f, 12.2f, 2.5f, 1.9f, e.Beard, Part.Hair);
                else c.Ellipse(8f, 12.5f, 3.3f, 2.2f, e.Beard, Part.Hair);
            }

            if (e.HasBeanie)
            {
                Color band = Color.Lerp(e.Beanie, Color.black, 0.2f);
                Color pompom = Color.Lerp(e.Beanie, new Color(0.95f, 0.30f, 0.26f), 0.85f);
                if (side)
                {
                    c.Ellipse(8f, 7.4f, 4f, 3f, e.Beanie, Part.Hat, 9);
                    for (int x = 5; x <= 11; x++) c.Set(x, 8, band, Part.Hat, 0.9f);
                    c.Ellipse(7f, 4.2f, 1.4f, 1.2f, pompom, Part.Hat);
                }
                else
                {
                    c.Ellipse(8f, 7.4f, 4.3f, 3f, e.Beanie, Part.Hat, 9);
                    for (int x = 4; x <= 11; x++) c.Set(x, 8, band, Part.Hat, 0.9f);
                    c.Ellipse(8f, 4.2f, 1.4f, 1.2f, pompom, Part.Hat);
                }
            }

            if (e.HasConicalHat)
            {
                // Chapeau conique de feuilles de latanier : large bord, cercles tressés, pointe.
                Color ring = Color.Lerp(e.ConicalHat, new Color(0.50f, 0.34f, 0.16f), 0.3f);
                for (int y = 2; y <= 8; y++)
                {
                    int half = y - 1;
                    for (int x = 8 - half; x < 8 + half; x++) c.Set(x, y, y % 2 == 0 ? e.ConicalHat : ring, Part.Hat, x < 8 - half / 3 ? 1.12f : x < 8 + half / 3 ? 0.96f : 0.78f);
                }
            }

            if (e.HasBeret)
            {
                // Béret : galette plate qui penche d'un côté, petite queue au milieu.
                float bx = side ? 7.4f : back ? 7.4f : 8.6f;
                c.Ellipse(bx, 6.6f, side ? 4.6f : 5.1f, 2.1f, e.Beret, Part.Hat);
                for (int x = side ? 5 : 4; x <= 11; x++) c.Set(x, 8, Color.Lerp(e.Beret, Color.black, 0.3f), Part.Hat, 0.85f);
                c.Set(Mathf.FloorToInt(bx), 4, e.Beret, Part.Hat, 1f);
            }

            if (e.HasHeadscarf)
            {
                // Foulard d'ama (tenugui) serré sur le crâne et noué derrière ; mèches grises sur les tempes, chignon bas
                // sur la nuque ; devant, les deux signes porte-bonheur (l'étoile et la grille) en petits points bleu nuit.
                Color fold = Color.Lerp(e.Headscarf, Color.black, 0.18f);
                Color sign = new Color(0.16f, 0.20f, 0.42f);
                if (side)
                {
                    c.Set(5, 9, p.Hair, Part.Hair, 0.9f);
                    c.Set(5, 10, p.Hair, Part.Hair, 0.85f);
                    c.Ellipse(4.6f, 10.6f, 1.5f, 1.3f, p.Hair, Part.Hair);
                }
                else if (back)
                {
                    c.Ellipse(8f, 10.4f, 2.2f, 1.6f, p.Hair, Part.Hair);
                }
                else
                {
                    foreach (int x in new[] { 3, 12 })
                    {
                        c.Set(x, 9, p.Hair, Part.Hair, x < 8 ? 1.05f : 0.8f);
                        c.Set(x, 10, p.Hair, Part.Hair, x < 8 ? 0.95f : 0.75f);
                    }
                }

                c.Ellipse(side ? 8.1f : 8f, 7.2f, side ? 3.9f : 4.2f, 2.6f, e.Headscarf, Part.Hat, 7);
                for (int x = side ? 5 : 4; x <= 11; x++) c.Set(x, 8, fold, Part.Hat, 0.9f);
                if (side)
                {
                    c.Set(4, 8, e.Headscarf, Part.Hat, 0.85f);   // nœud et pans à l'arrière
                    c.Set(3, 9, e.Headscarf, Part.Hat, 0.8f);
                    c.Set(3, 10, fold, Part.Hat, 0.7f);
                    c.Paint(9, 6, sign, Part.Hat);
                }
                else if (back)
                {
                    c.Set(7, 8, e.Headscarf, Part.Hat, 0.9f);
                    c.Set(8, 8, e.Headscarf, Part.Hat, 0.8f);
                    c.Set(7, 9, fold, Part.Hat, 0.8f);
                    c.Set(8, 10, fold, Part.Hat, 0.7f);
                }
                else
                {
                    c.Paint(6, 6, sign, Part.Hat);
                    c.Paint(9, 6, sign, Part.Hat);
                    c.Paint(10, 6, sign, Part.Hat);
                }
            }

            if (e.HasParka)
            {
                // Parka : manteau long à ourlet brodé, moufles, capuche relevée bordée de fourrure autour du visage.
                Color fur = new Color(0.94f, 0.90f, 0.82f), mitt = Color.Lerp(e.Parka, Color.black, 0.5f), trim = Color.Lerp(e.Parka, Color.white, 0.62f);
                c.Cylinder(x0, 18, x1, 20, e.Parka, Part.Shorts);
                for (int x = 0; x < Width; x++)
                {
                    for (int y = 12; y <= 18; y++) c.Paint(x, y, e.Parka, Part.Shirt);
                    for (int y = 15; y <= 18; y++) c.Paint(x, y, mitt, Part.Skin);
                    if (x < x0 || x > x1) continue;
                    c.Paint(x, 19, trim);
                    if (x % 2 == 0) c.Paint(x, 18, trim);
                    c.Paint(x, 20, fur);
                }

                float hx = side ? 7.4f : 7.5f, half = side ? 4.6f : 5f;
                for (int x = 0; x < Width; x++)
                {
                    for (int y = 2; y <= 13; y++)
                    {
                        float ox = (x - hx) / half, oy = (y - 8f) / 5.4f;
                        if (ox * ox + oy * oy > 1f) continue;
                        float light = 1.12f - (x - hx + half) / (half * 2f) * 0.36f;
                        if (back)
                        {
                            c.Set(x, y, y >= 12 ? fur : e.Parka, Part.Hat, light);
                            continue;
                        }

                        float fx = (x - (side ? 10.4f : 7.5f)) / (side ? 2.5f : 3.1f), fy = (y - 9.8f) / 2.6f, face = fx * fx + fy * fy;
                        if (face <= 1f) continue;
                        c.Set(x, y, face < 2.3f ? fur : e.Parka, Part.Hat, light);
                    }
                }
            }

            if (e.HasBraids && !back)
            {
                // Deux tresses qui sortent de la capuche et tombent sur la poitrine, nouées d'un lien doré.
                Color tie = new Color(0.94f, 0.72f, 0.26f);
                foreach (int x in side ? new[] { 9 } : new[] { 5, 10 })
                {
                    for (int y = 12; y <= 16; y++) c.Set(x, y, e.Braids, Part.Hair, y % 2 == 0 ? 1.08f : 0.84f);
                    c.Set(x, 17, tie, Part.Hair, 1f);
                }
            }

            if (e.Glasses && !back)
            {
                Color frame = new Color(0.62f, 0.46f, 0.30f);
                if (side)
                {
                    c.Paint(9, 9, frame);
                    c.Paint(11, 9, frame);
                }
                else
                {
                    foreach (int x in new[] { 5, 7, 8, 10 }) c.Paint(x, 9, frame);
                }
            }

            if (e.HasHairFlower)
            {
                Color heart = new Color(1f, 0.86f, 0.36f);
                if (side)
                {
                    c.Flat(6, 7, e.HairFlower, Part.Hat);
                    c.Flat(6, 8, heart, Part.Hat);
                }
                else
                {
                    int fx = back ? 4 : 11;
                    c.Flat(fx, 7, e.HairFlower, Part.Hat);
                    c.Flat(back ? fx - 1 : fx + 1, 8, e.HairFlower, Part.Hat);
                    c.Flat(fx, 8, heart, Part.Hat);
                }
            }

            if (e.HasCap)
            {
                // Calotte ronde et basse, bordure brodée.
                Color stitch = Color.Lerp(e.Cap, new Color(0.24f, 0.40f, 0.56f), 0.55f);
                float cx = side ? 7.6f : 8f;
                c.Ellipse(cx, 7.4f, side ? 3.5f : 3.9f, 2.1f, e.Cap, Part.Hat, 8);
                for (int x = side ? 5 : 4; x <= (side ? 10 : 11); x++) c.Set(x, 7, x % 2 == 0 ? stitch : e.Cap, Part.Hat, 0.92f);
            }

            if (e.HasMask)
            {
                // Masque de plongée relevé sur les cheveux : sangle noire, deux verres bleutés dans un cadre de couleur.
                Color strap = new Color(0.10f, 0.11f, 0.14f), glass = new Color(0.46f, 0.80f, 0.94f), shine = new Color(0.94f, 1f, 1f);
                for (int x = side ? 5 : 4; x <= 11; x++) c.Paint(x, 6, strap, Part.Hair);
                if (side)
                {
                    foreach ((int x, int y, Color tone) in new[] { (9, 5, e.Mask), (10, 5, e.Mask), (9, 6, e.Mask), (10, 6, glass), (11, 6, shine), (9, 7, e.Mask), (10, 7, glass), (11, 7, glass) }) c.Flat(x, y, tone, Part.Hat);
                }
                else if (!back)
                {
                    string[] rows = { ".oooooo.", "obsoobso", "obboobbo", ".oo..oo." };
                    for (int j = 0; j < rows.Length; j++)
                    {
                        for (int i = 0; i < 8; i++)
                        {
                            char k = rows[j][i];
                            if (k != '.') c.Flat(4 + i, 4 + j, k == 'o' ? e.Mask : k == 's' ? shine : glass, Part.Hat);
                        }
                    }
                }
            }

            if (e.HasBushHat)
            {
                // Chapeau de brousse : calotte pincée, ruban sombre, large bord ; les bouchons chassent les mouches.
                Color band = Color.Lerp(e.BushHat, Color.black, 0.55f), cork = new Color(0.90f, 0.72f, 0.46f);
                float cx = side ? 7.6f : 8f;
                c.Ellipse(cx, 5.4f, side ? 3.3f : 3.6f, 3f, e.BushHat, Part.Hat, 7);
                for (int x = side ? 5 : 5; x <= 10; x++) c.Set(x, 6, band, Part.Hat, 1f);
                for (int x = 1; x <= 14; x++) c.Set(x, 7, e.BushHat, Part.Hat, x < 5 ? 1.16f : x < 11 ? 1f : 0.82f);
                for (int x = 2; x <= 13; x++) c.Set(x, 8, Color.Lerp(e.BushHat, Color.black, 0.26f), Part.Hat, 0.9f);
                foreach (int x in side ? new[] { 2, 13 } : new[] { 1, 14 }) { c.Set(x, 9, cork, Part.Hat, 1f); c.Set(x, 10, cork, Part.Hat, 0.82f); }
            }

            if (e.HasSurfCap)
            {
                // Bonnet des sauveteurs : quartiers rouges et jaunes, noué sous le menton ; crème solaire blanche sur le nez.
                Color red = new Color(0.88f, 0.18f, 0.16f);
                float cx = side ? 7.6f : 8f;
                c.Ellipse(cx, 6.8f, side ? 3.8f : 4.2f, 2.9f, e.SurfCap, Part.Hat, 8);
                for (int x = 3; x <= 12; x++)
                    for (int y = 3; y <= 8; y++)
                        if (side ? x < 8 : x < 6 || x > 9) c.Paint(x, y, red, Part.Hat);
                if (side) { c.Paint(8, 11, e.SurfCap, Part.Skin); c.Flat(12, 10, Color.white, Part.Skin); }
                else if (!back) { c.Paint(7, 10, Color.white, Part.Skin); c.Paint(8, 10, Color.white, Part.Skin); }
            }

            if (e.HasHachimaki)
            {
                // Bandeau torsadé autour du front, noeud devant (de face) ou deux bouts qui pendent derrière.
                Color twist = Color.Lerp(e.Hachimaki, new Color(0.30f, 0.40f, 0.62f), 0.45f);
                for (int x = side ? 5 : 4; x <= 11; x++) c.Set(x, 7, x % 3 == 0 ? twist : e.Hachimaki, Part.Hat, x < 8 ? 1.05f : 0.92f);
                if (side) { c.Set(4, 7, e.Hachimaki, Part.Hat, 1f); c.Set(4, 8, twist, Part.Hat, 1f); c.Set(3, 9, e.Hachimaki, Part.Hat, 0.95f); }
                else if (back) { c.Set(7, 8, e.Hachimaki, Part.Hat, 1f); c.Set(8, 9, twist, Part.Hat, 1f); c.Set(7, 10, e.Hachimaki, Part.Hat, 0.9f); }
                else { c.Set(7, 6, e.Hachimaki, Part.Hat, 1.05f); c.Set(8, 6, twist, Part.Hat, 1f); }
            }

            if (e.HasVeil) DrawVeil(c, e, side, back);

            Color[,] pixels = c.Render();
            return e.Child ? Squash(pixels, new[] { 12, 16, 20, 21 }) : pixels;
        }

        /// <summary>Images du voile dans le vent (<see cref="NpcExtras.VeilSway"/>).</summary>
        public const int VeilFrames = 4;

        /// <summary>
        /// Silhouette du désert : longue cape jusqu'aux pieds et grand voile sur la tête et les épaules ; le visage ne se voit jamais.
        /// <see cref="NpcExtras.VeilSway"/> (0 à 3) fait flotter le pan du voile dans le vent.
        /// </summary>
        private static void DrawVeil(Canvas c, NpcExtras e, bool side, bool back)
        {
            Color robe = e.HasRobe ? e.Robe : Color.Lerp(e.Veil, Color.black, 0.5f);
            Color hem = Color.Lerp(robe, Color.black, 0.35f), fold = Color.Lerp(e.Veil, Color.black, 0.24f);
            Color shade = new Color(0.05f, 0.04f, 0.06f);

            // Ni mains, ni pieds, ni nez : rien du corps ne dépasse.
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (y >= 21) c.Paint(x, y, hem);
                    else if (c.Is(x, y, Part.Skin) || c.Is(x, y, Part.Hair)) c.Clear(x, y);
                }
            }

            // Cape : elle cache les bras et les jambes, s'évase vers le bas.
            for (int y = 13; y <= 22; y++)
            {
                int half = side ? (y < 17 ? 3 : 4) : y < 15 ? 4 : y < 20 ? 5 : 6;
                for (int x = 8 - half; x < 8 + half; x++)
                {
                    float u = (x + 0.5f - 8f) / half;
                    bool crease = (x == 5 || x == 10) && y > 16;
                    c.Set(x, y, y == 22 ? hem : crease ? hem : robe, Part.Shirt, 1.06f - u * 0.26f);
                }
            }

            // Pan du voile qui flotte derrière (à gauche de profil, sur le côté de face et de dos).
            int[] wave = { 0, 1, 1, 0 };
            int tail = side ? 4 : back ? 11 : 4, dir = side || !back ? -1 : 1;
            for (int k = 0; k < 8; k++)
            {
                int lift = wave[(e.VeilSway + k / 2) % 4];
                int reach = side ? k / 2 : k / 3;
                for (int w = 0; w < (side ? 3 : 2); w++) c.Set(tail + dir * reach + w, 12 + k - lift, w == 0 ? fold : e.Veil, Part.Hat, 0.92f);
            }

            // Voile : tête, puis drapé sur les épaules.
            float hx = side ? 7.6f : 8f;
            c.Ellipse(hx, 9f, side ? 4.5f : 4.9f, 5.3f, e.Veil, Part.Hat, 13);
            for (int y = 12; y <= 16; y++)
            {
                int half = side ? (y < 14 ? 4 : y < 16 ? 5 : 3) : y < 14 ? 5 : y < 16 ? 6 : 4;
                for (int x = Mathf.RoundToInt(hx) - half; x < Mathf.RoundToInt(hx) + half; x++)
                {
                    float u = (x + 0.5f - hx) / 6f;
                    c.Set(x, y, (x + y) % 4 == 0 ? fold : e.Veil, Part.Hat, 1.04f - u * 0.28f);
                }
            }

            if (back)
            {
                for (int y = 6; y <= 14; y++) c.Paint(y < 10 ? 8 : 7, y, fold, Part.Hat);
                return;
            }

            // Étoffe enroulée : les bandes couvrent tout, il ne reste qu'une fente noire.
            for (int y = 7; y <= 13; y++)
            {
                for (int x = side ? 9 : 5; x <= (side ? 11 : 10); x++) c.Paint(x, y, (y * 2 + x / 3) % 3 == 0 ? fold : Color.Lerp(e.Veil, Color.white, 0.16f), Part.Hat);
            }

            for (int x = side ? 9 : 5; x <= (side ? 11 : 10); x++) c.Set(x, 9, shade, Part.Hat, 1f);
            for (int x = side ? 10 : 6; x <= (side ? 11 : 9); x++) c.Set(x, 10, shade, Part.Hat, 1f);
        }

        /// <summary>Retire des rangées (comptées depuis le haut) et fait descendre le haut de l'image : pieds en place.</summary>
        private static Color[,] Squash(Color[,] pixels, int[] rowsFromTop)
        {
            var result = new Color[Width, Height];
            int target = 0;
            for (int y = 0; y < Height; y++)   // y depuis le bas
            {
                if (System.Array.IndexOf(rowsFromTop, Height - 1 - y) >= 0) continue;
                for (int x = 0; x < Width; x++) result[x, target] = pixels[x, y];
                target++;
            }

            return result;
        }

        private static void DrawFace(Canvas c, Palette p, int idle = -1)
        {
            // Yeux de deux pixels (le bas plus clair), joues roses, petit sourire ; en attente, le regard file d'un côté
            // ou les yeux se ferment pour bâiller.
            int look = idle == IdleLookLeft ? -1 : idle == IdleLookRight ? 1 : 0;
            if (idle == IdleStretch)
            {
                c.Flat(6, 10, Eye, Part.Skin);
                c.Flat(9, 10, Eye, Part.Skin);
            }
            else
            {
                c.Flat(6 + look, 9, Eye, Part.Skin);
                c.Flat(6 + look, 10, EyeLow, Part.Skin);
                c.Flat(9 + look, 9, Eye, Part.Skin);
                c.Flat(9 + look, 10, EyeLow, Part.Skin);
            }

            c.Paint(5, 11, Color.Lerp(p.Skin, Blush, 0.5f));
            c.Paint(10, 11, Color.Lerp(p.Skin, Blush, 0.5f));

            // Visage bien éclairé sous le chapeau (sinon la peau tourne au gris).
            for (int x = 5; x <= 10; x++)
            {
                for (int y = 9; y <= 11; y++)
                {
                    if (c.Is(x, y, Part.Skin))
                    {
                        c.Light[x, y] = Mathf.Max(c.Light[x, y], 1f);
                    }
                }
            }

            if (idle == IdleStretch)
            {
                c.Flat(7, 12, new Color(0.40f, 0.12f, 0.12f), Part.Skin);   // grande bouche ouverte : il bâille
                c.Flat(8, 12, new Color(0.40f, 0.12f, 0.12f), Part.Skin);
            }
            else
            {
                c.Paint(7, 12, Color.Lerp(p.Skin, Lips, 0.35f));
            }
        }

        private static void DrawHairFront(Canvas c, Palette p)
        {
            int style = p.HairStyle;
            if (style == HairShaved)
            {
                for (int x = 0; x < Width; x++)
                {
                    c.Cover(x, 7, p.Shaved, Part.Hair);
                }

                return;
            }

            // Dessus de la tête (caché par la plupart des chapeaux) puis frange.
            for (int x = 0; x < Width; x++)
            {
                c.Cover(x, 7, p.Hair, Part.Hair);
            }

            int[] fringe = style == HairSpiky ? new[] { 4, 5, 6, 7, 8, 9, 10, 11 }
                : style == HairPonytail ? new[] { 4, 5, 6, 7, 10, 11 }
                : style == HairBun ? new[] { 4, 5, 10, 11 }
                : new[] { 4, 5, 6, 9, 10, 11 };
            foreach (int x in fringe)
            {
                c.Cover(x, 8, p.Hair, Part.Hair);
            }

            c.Paint(5, 8, p.HairLight);

            if (style == HairBob || style == HairLong)
            {
                // Mèches qui tombent de chaque côté du visage.
                int bottom = style == HairLong ? 15 : 12;
                for (int y = 9; y <= bottom; y++)
                {
                    c.Set(4, y, p.Hair, Part.Hair, y > 12 ? 0.85f : 0.8f);
                    c.Set(11, y, p.Hair, Part.Hair, 0.62f);
                    if (y >= 10)
                    {
                        c.Set(3, y, p.Hair, Part.Hair, 0.95f);
                        c.Set(12, y, p.Hair, Part.Hair, 0.6f);
                    }
                }

                c.Paint(4, 10, p.HairLight);
                c.Paint(3, 12, p.HairLight);
            }
            else
            {
                // Favoris.
                c.Set(4, 9, p.Hair, Part.Hair, 0.7f);
                c.Set(11, 9, p.Hair, Part.Hair, 0.6f);
            }

            if (style == HairPonytail)
            {
                c.Set(12, 10, p.Hair, Part.Hair, 0.62f);
                c.Set(12, 11, p.Hair, Part.Hair, 0.55f);
                c.Set(13, 12, p.Hair, Part.Hair, 0.55f);
            }

            DrawHairVolume(c, p, 8f);
        }

        /// <summary>Ce qui dépasse au-dessus de la tête quand on ne porte pas de chapeau (épis, chignon).</summary>
        private static void DrawHairVolume(Canvas c, Palette p, float cx)
        {
            if (p.HasHat)
            {
                return;
            }

            int x0 = Mathf.RoundToInt(cx);
            if (p.HairStyle == HairSpiky)
            {
                for (int x = x0 - 3; x <= x0 + 2; x++)
                {
                    c.Set(x, 6, p.Hair, Part.Hair, x < x0 ? 1.15f : 0.9f);
                }

                foreach (int x in new[] { x0 - 3, x0 - 1, x0, x0 + 2 })
                {
                    c.Set(x, 5, p.Hair, Part.Hair, 1.1f);
                }

                c.Set(x0 - 1, 4, p.HairLight, Part.Hair, 1.1f);
            }
            else if (p.HairStyle == HairBun)
            {
                c.Ellipse(cx, 5.3f, 2.0f, 1.8f, p.Hair, Part.Hair);
                c.Paint(x0 - 1, 4, p.HairLight, Part.Hair);
            }
        }

        private static void DrawHairBack(Canvas c, Palette p)
        {
            int style = p.HairStyle;
            Color hair = style == HairShaved ? p.Shaved : p.Hair;

            // Mèches sur l'arrière de la tête.
            if (style != HairShaved)
            {
                for (int x = 4; x <= 11; x++)
                {
                    for (int y = 8; y <= 12; y++)
                    {
                        if (c.Is(x, y, Part.Hair) && (x + y * 2) % 3 == 0)
                        {
                            c.Paint(x, y, p.HairLight);
                        }
                    }
                }
            }

            if (style == HairBob || style == HairLong)
            {
                int bottom = style == HairLong ? 16 : 13;
                for (int y = 12; y <= bottom; y++)
                {
                    for (int x = 4; x <= 11; x++)
                    {
                        c.Set(x, y, hair, Part.Hair, (x < 8 ? 0.95f : 0.75f) - (y - 12) * 0.03f);
                    }
                }

                for (int y = 10; y <= bottom - 1; y++)
                {
                    c.Set(3, y, hair, Part.Hair, 0.9f);
                    c.Set(12, y, hair, Part.Hair, 0.62f);
                }

                for (int x = 5; x <= 10; x += 2)
                {
                    c.Paint(x, bottom - 1, p.HairLight);
                }

                return;
            }

            // Nuque.
            c.Set(7, 12, p.Skin, Part.Skin, 0.7f);
            c.Set(8, 12, p.Skin, Part.Skin, 0.7f);

            if (style == HairPonytail)
            {
                c.Set(7, 12, p.Shirt, Part.Hair, 1f);             // élastique
                c.Set(8, 12, p.Shirt, Part.Hair, 0.8f);
                for (int y = 13; y <= 16; y++)
                {
                    c.Set(7, y, hair, Part.Hair, 0.95f);
                    c.Set(8, y, hair, Part.Hair, 0.75f);
                }

                c.Paint(7, 14, p.HairLight);
            }
            else if (style == HairBun && p.HasHat)
            {
                c.Ellipse(8f, 11.6f, 1.8f, 1.4f, hair, Part.Hair);   // chignon bas, sous le chapeau
            }

            DrawHairVolume(c, p, 8f);
        }

        private static void DrawArmFront(Canvas c, Palette p, int x, int swing, float side)
        {
            bool bareArms = p.Top == TopTank;
            for (int y = 13; y <= 18; y++)
            {
                int row = y + swing;
                bool sleeve = y <= 15 && !bareArms;
                bool hand = y == 18;
                float light = side < 0 ? (hand ? 1.1f : 1f) : (hand ? 0.85f : 0.72f);
                c.Set(x, row, sleeve ? p.Shirt : p.Skin, sleeve ? Part.Shirt : Part.Skin, light);
            }

            if (!bareArms)
            {
                c.Paint(x, 15 + swing, Color.Lerp(p.Shirt, Color.white, 0.25f), Part.Shirt);   // ourlet de manche
            }
        }

        /// <summary>Bras levé tout droit au-dessus de l'épaule (étirement) : manche en bas, main tout en haut.</summary>
        private static void DrawArmRaised(Canvas c, Palette p, int x, float side)
        {
            bool bareArms = p.Top == TopTank;
            for (int y = 3; y <= 14; y++)
            {
                bool sleeve = y >= 12 && !bareArms;
                bool hand = y <= 4;
                float light = side < 0 ? (hand ? 1.1f : 1f) : (hand ? 0.85f : 0.72f);
                int column = y < 9 ? x + (side < 0 ? -1 : 1) : x;   // les bras s'écartent en V vers le haut
                c.Set(column, y, sleeve ? p.Shirt : p.Skin, sleeve ? Part.Shirt : Part.Skin, light);
                if (hand) c.Set(column - (side < 0 ? -1 : 1), y, p.Skin, Part.Skin, light);   // la main, plus large
            }
        }

        /// <summary>
        /// Bras de face (ou de dos) pendant la pêche. La canne est tenue à droite : bras plié (main à hauteur de ventre),
        /// ou levé pour armer le lancer et de joie. En tournant le moulinet, la main gauche passe devant le ventre et
        /// monte et descend d'un pixel ; de dos, on ne voit que les coudes qui bougent.
        /// </summary>
        private static void DrawFishingArmsFront(Canvas c, Palette p, FishingPose pose, bool back)
        {
            bool reeling = pose == FishingPose.ReelA || pose == FishingPose.ReelB;
            if (pose == FishingPose.Cast || pose == FishingPose.Cheer)
            {
                DrawArmRaised(c, p, 13, 0.7f);
            }
            else
            {
                DrawArmShort(c, p, 13, back ? 15 : 16, 0.7f, !back);
            }

            if (!reeling)
            {
                DrawArmFront(c, p, 2, 0, -0.7f);
                return;
            }

            int crank = pose == FishingPose.ReelA ? 0 : 1;
            if (back)
            {
                DrawArmShort(c, p, 2, 15 - crank, -0.7f, false);
                return;
            }

            DrawArmShort(c, p, 2, 15, -0.7f, false);
            int[] forearm = { 3, 4, 5, 6, 7, 8, 9, 10 };
            foreach (int x in forearm)
            {
                c.Set(x, x < 5 ? 16 : 17, p.Skin, Part.Skin, 0.95f);
            }

            c.Set(11, 16 + crank, p.Skin, Part.Skin, 1.1f);   // la main sur la manivelle
            c.Set(12, 16 + crank, p.Skin, Part.Skin, 1f);
        }

        /// <summary>Bras plié vers l'avant : plus court, la main (si on la voit) à la rangée <paramref name="handY"/>.</summary>
        private static void DrawArmShort(Canvas c, Palette p, int x, int handY, float side, bool showHand)
        {
            bool bareArms = p.Top == TopTank;
            for (int y = 13; y <= handY; y++)
            {
                bool sleeve = y <= 15 && !bareArms;
                bool hand = showHand && y == handY;
                float light = side < 0 ? (hand ? 1.1f : 1f) : (hand ? 0.9f : 0.72f);
                c.Set(x, y, sleeve ? p.Shirt : p.Skin, sleeve ? Part.Shirt : Part.Skin, light);
            }

            if (!bareArms && handY >= 15)
            {
                c.Paint(x, 15, Color.Lerp(p.Shirt, Color.white, 0.25f), Part.Shirt);
            }
        }

        private static void DrawLegFront(Canvas c, Palette p, int x, bool lifted, bool strapRight)
        {
            int bottom = lifted ? 22 : 23;
            c.Cylinder(x, 21, x + 1, bottom - 1, p.Skin, Part.Skin);
            c.Cylinder(x, bottom, x + 1, bottom, Sandal, Part.Sandal, lightOffset: lifted ? -0.1f : 0f);
            c.Paint(strapRight ? x + 1 : x, bottom - 1, Color.Lerp(Sandal, p.Skin, 0.25f), Part.Skin);   // lanière
        }

        // ---------- Hauts ----------

        /// <summary>Hibiscus : cœur rose, 4 pétales crème, seulement sur la chemise.</summary>
        private static void Flower(Canvas c, int x, int y)
        {
            c.Paint(x, y, PetalPink, Part.Shirt);
            c.Paint(x - 1, y, Petal, Part.Shirt);
            c.Paint(x + 1, y, Petal, Part.Shirt);
            c.Paint(x, y - 1, Petal, Part.Shirt);
            c.Paint(x, y + 1, Color.Lerp(Petal, PetalPink, 0.35f), Part.Shirt);
        }

        private static void Stripes(Canvas c, Palette p)
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 13; y <= 19; y++)
                {
                    if (y % 2 == 0)
                    {
                        c.Paint(x, y, p.Stripe, Part.Shirt);
                    }
                }
            }
        }

        private static void DecorateTopFront(Canvas c, Palette p)
        {
            switch (p.Top)
            {
                case TopHawaiian:
                    // Col ouvert en V et boutonnage.
                    c.Set(7, 13, p.Skin, Part.Skin, 0.8f);
                    c.Set(8, 13, p.Skin, Part.Skin, 0.7f);
                    c.Paint(6, 13, Color.Lerp(p.Shirt, Color.white, 0.4f), Part.Shirt);
                    c.Paint(9, 13, Color.Lerp(p.Shirt, Color.white, 0.4f), Part.Shirt);
                    for (int y = 14; y <= 18; y++)
                    {
                        c.Darken(8, y, 0.12f);
                    }

                    Flower(c, 5, 15);
                    Flower(c, 10, 16);
                    Flower(c, 6, 18);
                    break;
                case TopTee:
                    c.Set(7, 13, p.Skin, Part.Skin, 0.8f);
                    c.Set(8, 13, p.Skin, Part.Skin, 0.7f);
                    c.Paint(6, 13, Color.Lerp(p.Shirt, Color.black, 0.15f), Part.Shirt);
                    c.Paint(9, 13, Color.Lerp(p.Shirt, Color.black, 0.15f), Part.Shirt);
                    c.Paint(5, 15, Color.Lerp(p.Shirt, Color.black, 0.18f), Part.Shirt);   // petite poche
                    c.Paint(6, 15, Color.Lerp(p.Shirt, Color.black, 0.18f), Part.Shirt);
                    break;
                case TopTank:
                    for (int x = 6; x <= 9; x++)
                    {
                        c.Set(x, 13, p.Skin, Part.Skin, x < 8 ? 0.9f : 0.75f);
                    }

                    c.Set(7, 14, p.Skin, Part.Skin, 0.8f);
                    c.Set(8, 14, p.Skin, Part.Skin, 0.7f);
                    c.Set(3, 13, p.Skin, Part.Skin, 1f);
                    c.Set(12, 13, p.Skin, Part.Skin, 0.72f);
                    break;
                default:
                    Stripes(c, p);
                    c.Set(7, 13, p.Skin, Part.Skin, 0.8f);
                    c.Set(8, 13, p.Skin, Part.Skin, 0.7f);
                    break;
            }
        }

        private static void DecorateTopBack(Canvas c, Palette p)
        {
            switch (p.Top)
            {
                case TopHawaiian:
                    for (int x = 6; x <= 9; x++)
                    {
                        c.Paint(x, 13, Color.Lerp(p.Shirt, Color.white, 0.3f), Part.Shirt);   // col
                    }

                    Flower(c, 5, 15);
                    Flower(c, 10, 16);
                    Flower(c, 7, 18);
                    break;
                case TopTee:
                    for (int x = 6; x <= 9; x++)
                    {
                        c.Paint(x, 13, Color.Lerp(p.Shirt, Color.black, 0.15f), Part.Shirt);
                    }

                    break;
                case TopTank:
                    for (int x = 6; x <= 9; x++)
                    {
                        c.Set(x, 13, p.Skin, Part.Skin, 0.75f);
                    }

                    c.Set(3, 13, p.Skin, Part.Skin, 1f);
                    c.Set(12, 13, p.Skin, Part.Skin, 0.72f);
                    break;
                default:
                    Stripes(c, p);
                    break;
            }
        }

        // ---------- Chapeaux ----------

        private static void DrawHatFront(Canvas c, Palette p, bool back)
        {
            switch (p.Hat)
            {
                case HatStraw:
                    DrawStraw(c, 8f, 8f, 7.0f, back);
                    for (int x = 3; x <= 12; x++)
                    {
                        c.Darken(x, 8, 0.12f);   // ombre du bord sur la tête
                    }

                    break;
                case HatCap:
                    c.Ellipse(8f, 6.9f, 3.9f, 2.9f, CapColor, Part.Hat, maxY: 7);
                    if (back)
                    {
                        c.Paint(7, 7, Color.Lerp(CapColor, Color.white, 0.5f), Part.Hat);   // réglage à l'arrière
                        c.Paint(8, 7, Color.Lerp(CapColor, Color.white, 0.5f), Part.Hat);
                    }
                    else
                    {
                        c.Paint(7, 5, StripeWhite, Part.Hat);   // petit logo
                        c.Paint(8, 5, StripeWhite, Part.Hat);
                        for (int x = 3; x <= 12; x++)
                        {
                            c.Set(x, 8, Color.Lerp(CapColor, Color.black, 0.15f), Part.Hat, x < 8 ? 1.12f : 0.95f);   // visière
                        }

                        for (int x = 4; x <= 11; x++)
                        {
                            c.Darken(x, 9, 0.12f);
                        }
                    }

                    break;
                case HatBob:
                    DrawBob(c, 8f, 8f, 5.3f);
                    break;
                case HatBandana:
                    DrawBandana(c, 8f, 3.9f);
                    if (back)
                    {
                        c.Set(7, 8, BandanaColor, Part.Hat, 0.9f);   // nœud
                        c.Set(8, 8, BandanaColor, Part.Hat, 0.8f);
                        c.Set(6, 9, BandanaColor, Part.Hat, 0.85f);
                        c.Set(9, 9, BandanaColor, Part.Hat, 0.7f);
                    }
                    else
                    {
                        c.Set(12, 8, BandanaColor, Part.Hat, 0.7f);
                        c.Set(13, 9, BandanaColor, Part.Hat, 0.62f);
                    }

                    break;
            }
        }

        /// <summary>Chapeau de paille : calotte en dôme, ruban rouge, large bord vu d'en haut, tressage.</summary>
        private static void DrawStraw(Canvas c, float crownX, float brimX, float brimRadius, bool bandAllAround)
        {
            c.Ellipse(crownX, 4.3f, 3.4f, 3.4f, StrawHat, Part.Hat);
            for (int x = 0; x < Width; x++)
            {
                if (c.Is(x, 4, Part.Hat))
                {
                    c.Paint(x, 4, HatBand);
                }
            }

            if (!bandAllAround)
            {
                c.Paint(Mathf.RoundToInt(crownX) + 2, 3, HatBand, Part.Hat);   // petit nœud du ruban
            }

            // Bord : dessus éclairé, tranche dans l'ombre.
            for (int x = 0; x < Width; x++)
            {
                for (int y = 5; y <= 7; y++)
                {
                    float u = (x + 0.5f - brimX) / brimRadius;
                    float v = (y + 0.5f - 6.4f) / 1.6f;
                    if (u * u + v * v > 1f)
                    {
                        continue;
                    }

                    float light = y == 5 ? 1.15f : y == 6 ? 1f : 0.72f;
                    light -= Mathf.Max(0f, u) * 0.15f;
                    c.Set(x, y, StrawHat, Part.Hat, light);
                }
            }

            // Tressage de la paille.
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    if (c.Is(x, y, Part.Hat) && (x + y) % 2 == 0 && c.Base[x, y] == StrawHat)
                    {
                        c.Paint(x, y, Color.Lerp(StrawHat, new Color(0.62f, 0.45f, 0.22f), 0.22f));
                    }
                }
            }
        }

        /// <summary>Bob de toile : calotte basse, bord court qui tombe un peu.</summary>
        private static void DrawBob(Canvas c, float crownX, float brimX, float brimRadius)
        {
            c.Ellipse(crownX, 5.9f, 3.3f, 2.5f, BobColor, Part.Hat, maxY: 7);
            for (int x = 0; x < Width; x++)
            {
                for (int y = 7; y <= 8; y++)
                {
                    float u = (x + 0.5f - brimX) / brimRadius;
                    float v = (y + 0.5f - 8.0f) / 1.2f;
                    if (u * u + v * v <= 1f)
                    {
                        c.Set(x, y, BobColor, Part.Hat, (y == 7 ? 1.12f : 0.74f) - Mathf.Max(0f, u) * 0.12f);
                    }
                }
            }

            for (int x = 0; x < Width; x++)
            {
                if (c.Is(x, 6, Part.Hat))
                {
                    c.Paint(x, 6, Color.Lerp(BobColor, Color.black, 0.2f));   // couture au-dessus du bord
                }
            }

            for (int x = 3; x <= 12; x++)
            {
                c.Darken(x, 9, 0.1f);
            }
        }

        /// <summary>Bandana à pois noué sur la tête.</summary>
        private static void DrawBandana(Canvas c, float cx, float rx)
        {
            c.Ellipse(cx, 7.4f, rx, 2.2f, BandanaColor, Part.Hat, maxY: 7);
            for (int x = 0; x < Width; x++)
            {
                for (int y = 5; y <= 7; y++)
                {
                    if (c.Is(x, y, Part.Hat) && (x * 2 + y) % 4 == 0)
                    {
                        c.Paint(x, y, StripeWhite);
                    }
                }
            }
        }

        // ---------- Profil (regarde vers la droite) ----------

        private static Color[,] DrawSide(Palette p, int frame, FishingPose pose = FishingPose.None)
        {
            p.Step = frame;
            var c = new Canvas();

            // Jambes : ensemble à l'arrêt, écartées ou levées pendant le pas. La jambe du fond est plus sombre.
            switch (frame)
            {
                case 1:
                    DrawLegSide(c, p, 5, 22, -0.2f, toeRight: false);
                    DrawLegSide(c, p, 9, 22, 0f, toeRight: true);
                    break;
                case 2:
                    DrawLegSide(c, p, 6, 22, -0.2f, toeRight: true);
                    DrawLegSide(c, p, 8, 21, 0f, toeRight: true);
                    break;
                default:
                    DrawLegSide(c, p, 7, 22, 0f, toeRight: true);
                    break;
            }

            c.Cylinder(5, 18, 10, 20, p.Shorts, Part.Shorts);
            for (int x = 5; x <= 10; x++)
            {
                c.Darken(x, 20, 0.1f);
            }

            c.Cylinder(5, 13, 10, 18, p.Shirt, Part.Shirt, roundTop: true);
            if (p.Top == TopHawaiian)
            {
                Flower(c, 6, 14);
                Flower(c, 9, 17);
            }
            else if (p.Top == TopTee)
            {
                c.Paint(8, 15, Color.Lerp(p.Shirt, Color.black, 0.18f), Part.Shirt);
            }

            // Tête de profil : oreille, œil, nez, joue.
            c.Ellipse(8.3f, 10.2f, 3.3f, 3.1f, p.Skin, Part.Skin);
            for (int x = 8; x <= 11; x++)
            {
                for (int y = 9; y <= 12; y++)
                {
                    if (c.Is(x, y, Part.Skin))
                    {
                        c.Light[x, y] = Mathf.Max(c.Light[x, y], 1f);
                    }
                }
            }

            DrawHairSide(c, p);
            c.Paint(7, 10, Color.Lerp(p.Skin, Blush, 0.35f), Part.Skin);   // oreille
            c.Paint(7, 11, Color.Lerp(p.Skin, Blush, 0.2f), Part.Skin);
            c.Flat(10, 9, Eye, Part.Skin);
            c.Flat(10, 10, EyeLow, Part.Skin);
            c.Set(12, 10, p.Skin, Part.Skin, 1.05f);              // nez
            c.Paint(10, 11, Color.Lerp(p.Skin, Blush, 0.5f));

            // Col.
            c.Set(10, 13, p.Skin, Part.Skin, 0.85f);
            if (p.Top == TopTank)
            {
                c.Set(9, 13, p.Skin, Part.Skin, 0.85f);
            }
            else
            {
                c.Paint(9, 13, Color.Lerp(p.Shirt, Color.white, 0.4f), Part.Shirt);
            }

            if (pose == FishingPose.None)
            {
                DrawArmSide(c, p, frame);
            }
            else if (pose == FishingPose.DigLift || pose == FishingPose.DigPush)
            {
                DrawDigSide(c, p, pose == FishingPose.DigLift);
            }
            else if (pose != FishingPose.Cast)
            {
                DrawFishingArmSide(c, p, pose);
            }

            if (p.Top == TopStriped)
            {
                Stripes(c, p);
            }

            if (p.HairStyle == HairLong)
            {
                for (int y = 12; y <= 15; y++)
                {
                    for (int x = 4; x <= 5; x++)
                    {
                        c.Set(x, y, p.Hair, Part.Hair, x == 4 ? 0.9f : 0.75f);
                    }
                }

                c.Paint(4, 14, p.HairLight);
            }

            DrawHatSide(c, p);
            if (pose == FishingPose.Cast)
            {
                DrawCastArmSide(c, p);   // le bras levé derrière la tête passe devant le chapeau
            }

            Color[,] image = Finish(c, p, side: true, back: false);
            if (pose == FishingPose.ReelA || pose == FishingPose.ReelB)
            {
                LeanBack(image);
            }

            return image;
        }

        private static readonly Color ShovelWood = new Color(0.60f, 0.42f, 0.24f);
        private static readonly Color ShovelIron = new Color(0.70f, 0.72f, 0.76f);
        private static readonly Color DugEarth = new Color(0.48f, 0.34f, 0.20f);

        /// <summary>Un pixel de pelle (bois, fer ou terre) ; de dos, seulement là où le corps ne le cache pas.</summary>
        private static void Tool(Canvas c, int x, int y, Color color, float light, bool behind = false)
        {
            if (behind && c.Filled(x, y)) return;
            c.Set(x, y, color, Part.Tool, light);
        }

        /// <summary>
        /// De face (ou de dos), la pelle tenue à droite du corps à deux mains : enfoncée dans le sol (lame aux pieds,
        /// mains sur le manche) ou levée avec sa motte de terre (lame à hauteur de ventre). De dos, on ne voit dépasser
        /// que le haut du manche au-dessus de l'épaule et les coudes.
        /// </summary>
        private static void DrawDigFront(Canvas c, Palette p, bool lift, bool back)
        {
            int shift = lift ? -4 : 0;   // tout remonte quand la pelle se lève
            DrawArmShort(c, p, 2, back ? 15 : 16 + shift / 2, -0.7f, false);
            DrawArmShort(c, p, 13, back ? 14 : 15 + shift / 2, 0.7f, !back);
            if (back)
            {
                for (int y = 9 + shift; y <= 12; y++) Tool(c, 13, y, ShovelWood, y == 9 + shift ? 1.1f : 0.9f, behind: true);
                Tool(c, 12, 9 + shift, ShovelWood, 1f, behind: true);
                Tool(c, 14, 9 + shift, ShovelWood, 0.8f, behind: true);
                return;
            }

            // Le manche, sa poignée en T et la lame de fer.
            for (int y = 12 + shift; y <= 20 + shift; y++) Tool(c, 14, y, ShovelWood, 0.95f);
            Tool(c, 13, 12 + shift, ShovelWood, 1.05f);
            Tool(c, 15, 12 + shift, ShovelWood, 0.85f);
            for (int y = 21 + shift; y <= 23 + shift && y <= 23; y++)
            {
                for (int x = 13; x <= 15; x++) Tool(c, x, y, ShovelIron, x == 13 ? 1.15f : x == 15 ? 0.8f : 1f);
            }

            if (lift)
            {
                // La motte de terre posée sur la lame.
                foreach (int x in new[] { 13, 14, 15 }) Tool(c, x, 16, DugEarth, x == 14 ? 1.1f : 0.9f);
                Tool(c, 14, 15, DugEarth, 1.05f);
            }

            // La main gauche traverse devant le ventre pour tenir le bas du manche.
            int handY = 17 + shift / 2;
            for (int x = 3; x <= 13; x++) c.Set(x, x < 6 ? handY - 1 : handY, p.Skin, Part.Skin, x > 11 ? 1.1f : 0.95f);
        }

        /// <summary>
        /// De profil (regard vers la droite), la pelle devant soi : enfoncée en biais dans le sol, ou levée en avant avec
        /// sa motte de terre au bout. Les deux mains tiennent le manche.
        /// </summary>
        private static void DrawDigSide(Canvas c, Palette p, bool lift)
        {
            bool bareArms = p.Top == TopTank;
            c.Cylinder(7, 13, 8, 15, bareArms ? p.Skin : p.Shirt, bareArms ? Part.Skin : Part.Shirt, roundTop: true, lightOffset: 0.05f);
            if (!lift)
            {
                // Le manche en biais, de la poignée près du menton à la lame plantée devant les pieds.
                int[,] handle = { { 11, 12 }, { 12, 13 }, { 12, 14 }, { 12, 15 }, { 13, 16 }, { 13, 17 }, { 13, 18 }, { 14, 19 }, { 14, 20 } };
                for (int i = 0; i < handle.GetLength(0); i++) Tool(c, handle[i, 0], handle[i, 1], ShovelWood, 1f - i * 0.02f);
                Tool(c, 10, 12, ShovelWood, 1.05f);
                Tool(c, 12, 12, ShovelWood, 0.9f);
                for (int y = 21; y <= 23; y++)
                {
                    for (int x = 13; x <= 15; x++) Tool(c, x, y, ShovelIron, x == 13 ? 1.15f : 0.9f);
                }

                c.Set(9, 15, p.Skin, Part.Skin, 1f);
                c.Set(10, 15, p.Skin, Part.Skin, 1.05f);
                c.Set(11, 14, p.Skin, Part.Skin, 1.1f);   // main du haut
                c.Set(12, 17, p.Skin, Part.Skin, 0.9f);   // main du bas
                return;
            }

            // Pelle levée : manche presque à plat vers l'avant, lame en l'air chargée de terre.
            int[,] lifted = { { 9, 16 }, { 10, 15 }, { 11, 15 }, { 12, 14 }, { 13, 14 }, { 14, 13 } };
            for (int i = 0; i < lifted.GetLength(0); i++) Tool(c, lifted[i, 0], lifted[i, 1], ShovelWood, 1f);
            for (int y = 11; y <= 13; y++) Tool(c, 15, y, ShovelIron, 1.1f);
            Tool(c, 14, 12, ShovelIron, 1f);
            Tool(c, 15, 10, DugEarth, 1.1f);
            Tool(c, 14, 11, DugEarth, 1f);
            Tool(c, 14, 10, DugEarth, 0.95f);
            c.Set(9, 15, p.Skin, Part.Skin, 1f);
            c.Set(10, 14, p.Skin, Part.Skin, 1.05f);   // main du bas
            c.Set(12, 13, p.Skin, Part.Skin, 1.1f);    // main du haut
        }

        /// <summary>De profil, la canne tenue devant : bras tendu, la main au niveau du ventre ; en tournant le moulinet,
        /// la main du fond passe d'un pixel à l'autre sous la canne.</summary>
        private static void DrawFishingArmSide(Canvas c, Palette p, FishingPose pose)
        {
            bool bareArms = p.Top == TopTank;
            for (int y = 13; y <= 15; y++)
            {
                c.Darken(6, y, 0.15f);
            }

            c.Cylinder(7, 13, 8, 15, bareArms ? p.Skin : p.Shirt, bareArms ? Part.Skin : Part.Shirt, roundTop: true, lightOffset: 0.05f);
            if (!bareArms)
            {
                c.Paint(7, 15, Color.Lerp(p.Shirt, Color.white, 0.25f), Part.Shirt);
                c.Paint(8, 15, Color.Lerp(p.Shirt, Color.white, 0.25f), Part.Shirt);
            }

            c.Set(9, 15, p.Skin, Part.Skin, 1f);
            c.Set(10, 15, p.Skin, Part.Skin, 1.05f);
            c.Set(11, 14, p.Skin, Part.Skin, 1.1f);
            if (pose == FishingPose.ReelA)
            {
                c.Set(9, 16, p.Skin, Part.Skin, 0.8f);
            }
            else if (pose == FishingPose.ReelB)
            {
                c.Set(10, 17, p.Skin, Part.Skin, 0.8f);
            }
        }

        /// <summary>De profil, le bras levé en arrière au-dessus de l'épaule pour armer le lancer.</summary>
        private static void DrawCastArmSide(Canvas c, Palette p)
        {
            bool bareArms = p.Top == TopTank;
            Color sleeve = bareArms ? p.Skin : p.Shirt;
            Part sleevePart = bareArms ? Part.Skin : Part.Shirt;
            c.Set(7, 13, sleeve, sleevePart, 1f);
            c.Set(8, 13, sleeve, sleevePart, 0.85f);
            c.Set(7, 12, sleeve, sleevePart, 1f);
            for (int y = 4; y <= 11; y++)
            {
                c.Set(y >= 9 ? 7 : 6, y, p.Skin, Part.Skin, y < 7 ? 1.1f : 1f);
            }

            c.Set(5, 3, p.Skin, Part.Skin, 1.1f);   // la main, au-dessus du chapeau
            c.Set(6, 3, p.Skin, Part.Skin, 1.1f);
        }

        /// <summary>Penché en arrière (profil vers la droite) : le haut du corps recule d'un pixel, les pieds restent.</summary>
        private static void LeanBack(Color[,] image)
        {
            for (int y = 6; y < Height; y++)
            {
                for (int x = 0; x < Width - 1; x++)
                {
                    image[x, y] = image[x + 1, y];
                }

                image[Width - 1, y] = Color.clear;
            }
        }

        private static void DrawHairSide(Canvas c, Palette p)
        {
            int style = p.HairStyle;
            Color hair = style == HairShaved ? p.Shaved : p.Hair;

            // Arrière de la tête, dessus et frange.
            for (int x = 4; x <= 6; x++)
            {
                for (int y = 8; y <= 11; y++)
                {
                    if (c.Filled(x, y))
                    {
                        c.Cover(x, y, style != HairShaved && (x + y) % 3 == 0 ? p.HairLight : hair, Part.Hair);
                    }
                }
            }

            for (int x = 0; x < Width; x++)
            {
                c.Cover(x, 7, hair, Part.Hair);
            }

            for (int x = 7; x <= 10; x++)
            {
                c.Cover(x, 8, hair, Part.Hair);
            }

            if (style == HairSpiky)
            {
                c.Cover(11, 8, hair, Part.Hair);
            }

            if (style == HairBob || style == HairLong)
            {
                for (int y = 9; y <= 12; y++)
                {
                    c.Set(3, y, hair, Part.Hair, 0.9f);
                }

                for (int x = 4; x <= 6; x++)
                {
                    c.Set(x, 12, hair, Part.Hair, 0.8f);
                }

                c.Cover(7, 9, hair, Part.Hair);
            }
            else if (style == HairPonytail)
            {
                c.Set(3, 9, p.Shirt, Part.Hair, 1f);   // élastique
                c.Set(2, 10, hair, Part.Hair, 0.95f);
                c.Set(2, 11, hair, Part.Hair, 0.85f);
                c.Set(3, 12, hair, Part.Hair, 0.8f);
                c.Set(3, 11, hair, Part.Hair, 0.9f);
            }
            else if (style == HairBun)
            {
                if (p.HasHat)
                {
                    c.Ellipse(4.0f, 10.6f, 1.5f, 1.5f, hair, Part.Hair);
                }
                else
                {
                    c.Ellipse(5.8f, 6.4f, 1.8f, 1.6f, hair, Part.Hair);
                }
            }

            if (style == HairSpiky && !p.HasHat)
            {
                for (int x = 4; x <= 10; x++)
                {
                    c.Set(x, 6, hair, Part.Hair, x < 7 ? 0.9f : 1.1f);
                }

                foreach (int x in new[] { 4, 6, 8, 10 })
                {
                    c.Set(x, 5, hair, Part.Hair, 1.1f);
                }

                c.Set(3, 5, p.HairLight, Part.Hair, 1f);   // épis rabattus vers l'arrière
            }
        }

        private static void DrawHatSide(Canvas c, Palette p)
        {
            switch (p.Hat)
            {
                case HatStraw:
                    DrawStraw(c, 7.6f, 8.6f, 6.6f, bandAllAround: true);
                    for (int x = 4; x <= 12; x++)
                    {
                        c.Darken(x, 8, 0.12f);
                    }

                    break;
                case HatCap:
                    c.Ellipse(7.8f, 6.9f, 3.6f, 2.9f, CapColor, Part.Hat, maxY: 7);
                    for (int x = 9; x <= 13; x++)
                    {
                        c.Set(x, 8, Color.Lerp(CapColor, Color.black, 0.15f), Part.Hat, x < 12 ? 1.1f : 0.9f);   // visière
                    }

                    c.Paint(10, 6, StripeWhite, Part.Hat);
                    for (int x = 9; x <= 12; x++)
                    {
                        c.Darken(x, 9, 0.12f);
                    }

                    break;
                case HatBob:
                    DrawBob(c, 7.8f, 8.2f, 5.0f);
                    break;
                case HatBandana:
                    DrawBandana(c, 8.1f, 3.6f);
                    c.Set(4, 8, BandanaColor, Part.Hat, 0.85f);   // nœud et pans à l'arrière
                    c.Set(3, 9, BandanaColor, Part.Hat, 0.8f);
                    c.Set(3, 10, BandanaColor, Part.Hat, 0.7f);
                    break;
            }
        }

        /// <summary>Bras du premier plan : balancé vers l'avant (image 1), vers l'arrière (image 2) ou le long du corps.</summary>
        private static void DrawArmSide(Canvas c, Palette p, int frame)
        {
            int sleeveX = frame == 1 ? 8 : frame == 2 ? 6 : 7;
            int forearmX = frame == 1 ? 9 : frame == 2 ? 5 : 7;
            int handY = frame == 0 ? 18 : 17;
            bool bareArms = p.Top == TopTank;

            // Pli entre le bras et le torse.
            for (int y = 13; y <= 15; y++)
            {
                c.Darken(sleeveX - 1, y, 0.15f);
            }

            c.Cylinder(sleeveX, 13, sleeveX + 1, 15, bareArms ? p.Skin : p.Shirt, bareArms ? Part.Skin : Part.Shirt, roundTop: true, lightOffset: 0.05f);
            if (!bareArms)
            {
                c.Paint(sleeveX, 15, Color.Lerp(p.Shirt, Color.white, 0.25f), Part.Shirt);
                c.Paint(sleeveX + 1, 15, Color.Lerp(p.Shirt, Color.white, 0.25f), Part.Shirt);
            }

            // Avant-bras fin (1 pixel) et main un peu plus claire.
            int armX = frame == 1 ? forearmX + 1 : forearmX + (frame == 0 ? 1 : 0);
            c.Cylinder(armX, 16, armX, handY - 1, p.Skin, Part.Skin);
            int handX = frame == 1 ? armX + 1 : frame == 2 ? armX - 1 : armX;
            c.Set(handX, handY, p.Skin, Part.Skin, 1.1f);
        }

        private static void DrawLegSide(Canvas c, Palette p, int x, int lowest, float lightOffset, bool toeRight)
        {
            c.Cylinder(x, 21, x + 1, lowest, p.Skin, Part.Skin, lightOffset: lightOffset);
            int sole = lowest + 1;
            int x0 = toeRight ? x : x - 1;
            c.Cylinder(x0, sole, x0 + 2, sole, Sandal, Part.Sandal, lightOffset: lightOffset);
            c.Paint(x + 1, lowest, Color.Lerp(Sandal, p.Skin, 0.25f), Part.Skin);
        }
    }
}
