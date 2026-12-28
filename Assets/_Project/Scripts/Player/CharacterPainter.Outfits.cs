using UnityEngine;

namespace FishAndChill.Player
{
    /// <summary>
    /// Les tenues de la boutique de vêtements, dessinées par-dessus le pêcheur (son visage, sa peau et ses cheveux restent
    /// les siens) : de face, de dos et de profil, avec le même pas et les mêmes poses de pêche.
    /// </summary>
    public static partial class CharacterPainter
    {
        private static Color Rgb(float r, float g, float b) => new Color(r, g, b);

        private static readonly Color Gold = Rgb(1f, 0.80f, 0.28f), Ink = Rgb(0.13f, 0.13f, 0.17f), Snow = Rgb(0.96f, 0.96f, 0.93f);

        private static Color ShirtOf(Outfit outfit)
        {
            switch (outfit)
            {
                case Outfit.Raincoat: return Rgb(0.99f, 0.80f, 0.16f);
                case Outfit.Captain: return Rgb(0.17f, 0.24f, 0.46f);
                case Outfit.Pirate: return Rgb(0.68f, 0.14f, 0.18f);
                case Outfit.Diver: return Rgb(0.15f, 0.19f, 0.27f);
                case Outfit.HardHat: return Rgb(0.82f, 0.72f, 0.52f);
                case Outfit.Explorer: return Rgb(0.80f, 0.70f, 0.46f);
                case Outfit.Yukata: return Rgb(0.22f, 0.30f, 0.62f);
                case Outfit.Shark: return Rgb(0.42f, 0.54f, 0.66f);
                case Outfit.Lobster: return Rgb(0.88f, 0.22f, 0.16f);
                case Outfit.Tuxedo: return Rgb(0.17f, 0.16f, 0.21f);
                case Outfit.Winter: return Rgb(0.80f, 0.20f, 0.20f);
                case Outfit.Islander: return Rgb(0.16f, 0.70f, 0.72f);
                case Outfit.Mountaineer: return Snow;
                case Outfit.Macaw: return Rgb(0.90f, 0.16f, 0.16f);
                case Outfit.Samurai: return Rgb(0.74f, 0.13f, 0.16f);
                case Outfit.Turtle: return Rgb(0.46f, 0.74f, 0.36f);
                case Outfit.Manta: return Rgb(0.20f, 0.25f, 0.40f);
                case Outfit.Skeleton: return Rgb(0.17f, 0.16f, 0.22f);
                case Outfit.Viking: return Rgb(0.56f, 0.40f, 0.26f);
                case Outfit.Dragon: return Rgb(0.12f, 0.62f, 0.48f);
                case Outfit.PolarBear: return Rgb(0.95f, 0.96f, 0.99f);
                case Outfit.Ranger: return Rgb(0.44f, 0.33f, 0.22f);
                case Outfit.Ronin: return Rgb(0.30f, 0.32f, 0.38f);
                case Outfit.Cyber: return Rgb(0.16f, 0.15f, 0.24f);
                case Outfit.Cook: return Snow;
                case Outfit.Detective: return Rgb(0.76f, 0.60f, 0.40f);
                case Outfit.Cowboy: return Rgb(0.74f, 0.26f, 0.20f);
                case Outfit.Octopus: return Rgb(0.62f, 0.34f, 0.78f);
                case Outfit.Magician: return Rgb(0.28f, 0.22f, 0.58f);
                case Outfit.Knight: return Rgb(0.66f, 0.71f, 0.80f);
                case Outfit.Astronaut: return Rgb(0.93f, 0.94f, 0.97f);
                case Outfit.Pajamas: return Rgb(0.60f, 0.78f, 0.95f);
                case Outfit.Mushroom: return Rgb(0.95f, 0.88f, 0.76f);
                case Outfit.Ninja: return Rgb(0.22f, 0.24f, 0.38f);
                case Outfit.AbyssKing: return Rgb(0.20f, 0.20f, 0.46f);
                case Outfit.Firefighter: return Rgb(0.20f, 0.23f, 0.36f);
                case Outfit.Aviator: return Rgb(0.56f, 0.34f, 0.20f);
                case Outfit.Musketeer: return Rgb(0.20f, 0.38f, 0.76f);
                case Outfit.Centurion: return Rgb(0.95f, 0.70f, 0.28f);
                default: return Rgb(1f, 0.52f, 0.12f);   // poisson-clown
            }
        }

        private static void DrawOutfit(Canvas c, Outfit outfit, bool side, bool back, int step)
        {
            if (outfit >= Outfit.Pajamas)
            {
                DrawPartyOutfit(c, outfit, side, back, step);
                return;
            }

            if (outfit >= Outfit.Ranger)
            {
                DrawMoreOutfit(c, outfit, side, back);
                return;
            }

            if (outfit >= Outfit.Islander)
            {
                DrawZoneOutfit(c, outfit, side, back);
                return;
            }

            Color main = ShirtOf(outfit), dark = Color.Lerp(main, Color.black, 0.28f), light = Color.Lerp(main, Color.white, 0.35f);
            bool front = !side && !back;
            int x0 = side ? 5 : 4, x1 = side ? 10 : 11;
            switch (outfit)
            {
                case Outfit.Raincoat:
                {
                    // Ciré jaune long, boutonné, bottes vertes et suroît au bord rabattu dans le cou.
                    Color boot = Rgb(0.16f, 0.42f, 0.36f);
                    Sleeves(c, main);
                    Legs(c, main, boot, boot);
                    for (int x = x0; x <= x1; x++) c.Paint(x, 20, dark, Part.Shorts);
                    if (front) for (int y = 14; y <= 19; y++) c.Paint(8, y, y % 2 == 0 ? Snow : dark);
                    if (side) for (int y = 16; y <= 17; y++) c.Paint(10, y, dark, Part.Shirt);
                    Dome(c, side ? 7.8f : 8f, 6.4f, side ? 3.7f : 4.1f, 3.4f, main, 7);
                    if (side) { Row(c, 7, 2, 12, main); Row(c, 8, 1, 5, dark); Row(c, 9, 1, 3, dark); }
                    else if (back) { Row(c, 7, 2, 13, main); Row(c, 8, 2, 13, main); Row(c, 9, 3, 12, dark); }
                    else { Row(c, 7, 2, 13, main); Row(c, 8, 3, 12, dark); }
                    break;
                }

                case Outfit.Captain:
                    // Veste bleu marine à boutons dorés, épaulettes, pantalon blanc, casquette blanche.
                    Sleeves(c, main);
                    Legs(c, Snow, Snow, Ink);
                    if (front)
                    {
                        Spots(c, Snow, 7, 13, 8, 13, 7, 14);
                        c.Paint(8, 14, Rgb(0.80f, 0.20f, 0.20f));
                        Spots(c, Gold, 6, 15, 9, 15, 6, 17, 9, 17);
                    }

                    if (side) Spots(c, Gold, 9, 15, 9, 17);
                    else Spots(c, Gold, 3, 13, 12, 13, 2, 14, 13, 14);
                    Dome(c, side ? 7.6f : 8f, 5.4f, side ? 4.4f : 4.9f, 2.5f, Snow, 6);
                    Row(c, 7, side ? 5 : 4, 11, main);
                    if (front) { Spots(c, Gold, 7, 6, 8, 6, 7, 7, 8, 7); Row(c, 8, 4, 11, Ink); }
                    if (side) { c.Paint(11, 6, Gold); Row(c, 8, 9, 13, Ink); }
                    break;

                case Outfit.Pirate:
                    // Grand manteau rouge galonné d'or, chemise blanche, ceinture, bottes, tricorne et bandeau sur l'oeil.
                    Sleeves(c, main);
                    Legs(c, Rgb(0.30f, 0.22f, 0.20f), Ink, Ink);
                    for (int y = 17; y <= 20; y++) foreach (int x in side ? new[] { 5, 6 } : back ? new[] { 4, 5, 6, 7, 8, 9, 10, 11 } : new[] { 4, 11 }) c.Paint(x, y, y == 20 ? Gold : main);
                    if (front)
                    {
                        for (int y = 13; y <= 16; y++) { Spots(c, Snow, 7, y, 8, y); Spots(c, Gold, 6, y, 9, y); }
                        Row(c, 17, 5, 10, Ink, Part.Shirt);
                        Spots(c, Gold, 7, 17, 8, 17);
                    }
                    else if (back) Row(c, 17, 5, 10, dark, Part.Shirt);
                    else { Row(c, 17, 7, 10, Ink, Part.Shirt); c.Paint(10, 17, Gold); }
                    for (int y = 2; y <= 6; y++) Row(c, y, (side ? 9 : 10) - y - (y > 4 ? 0 : 1), 5 + y + (y > 4 ? 0 : 1), Ink);
                    Row(c, 7, 1, 14, Ink);
                    Row(c, 5, side ? 3 : 2, 3, Ink); Row(c, 5, 12, 13, Ink);
                    Row(c, 6, 1, 14, Ink);
                    for (int x = 1; x <= 14; x++) if (x < 5 || x > 10) c.Paint(x, x < 3 || x > 12 ? 5 : 6, Gold, Part.Hat);
                    if (!back) { if (side) c.Paint(10, 4, Snow); else { Spots(c, Snow, 7, 4, 8, 4, 7, 5, 8, 5); } }
                    if (front) { Spots(c, Ink, 9, 9, 9, 10, 10, 9, 10, 10, 8, 8, 11, 8); }
                    if (side) { Spots(c, Ink, 10, 9, 10, 10, 9, 9, 8, 8); }
                    break;

                case Outfit.Diver:
                {
                    // Combinaison à bandes turquoise, bouteille jaune dans le dos, masque relevé et palmes.
                    Color band = Rgb(0.20f, 0.82f, 0.84f), fin = Rgb(1f, 0.78f, 0.14f), glass = Rgb(0.60f, 0.88f, 0.98f);
                    Sleeves(c, main);
                    Legs(c, main, main, fin);
                    if (side) { for (int y = 14; y <= 20; y++) c.Paint(9, y, band); c.Cylinder(3, 13, 4, 18, fin, Part.Tool, roundTop: true); c.Paint(3, 12, Ink); c.Set(4, 12, Ink, Part.Tool, 1f); }
                    else for (int y = 14; y <= 20; y++) Spots(c, band, 4, y, 11, y);
                    if (front) { Spots(c, Rgb(0.45f, 0.48f, 0.55f), 7, 14, 8, 15, 7, 16, 8, 17); c.Flat(3, 23, fin, Part.Sandal); c.Flat(12, 23, fin, Part.Sandal); }
                    if (back) { c.Cylinder(6, 13, 9, 18, fin, Part.Tool, roundTop: true); Row(c, 16, 6, 9, Ink, Part.Tool); c.Set(7, 12, Ink, Part.Tool, 1f); c.Set(8, 12, Ink, Part.Tool, 0.9f); }
                    Row(c, 6, side ? 5 : 4, 11, Ink);
                    if (front) { for (int y = 4; y <= 7; y++) Row(c, y, 4, 11, fin); foreach (int gx in new[] { 5, 9 }) { c.Flat(gx, 5, Color.white, Part.Hat); c.Flat(gx + 1, 5, glass, Part.Hat); c.Flat(gx, 6, glass, Part.Hat); c.Flat(gx + 1, 6, Rgb(0.34f, 0.66f, 0.88f), Part.Hat); } }
                    if (side) { for (int y = 4; y <= 7; y++) Row(c, y, 9, 11, fin); c.Flat(10, 5, Color.white, Part.Hat); c.Flat(11, 5, glass, Part.Hat); c.Flat(10, 6, glass, Part.Hat); c.Flat(11, 6, Rgb(0.34f, 0.66f, 0.88f), Part.Hat); }
                    break;
                }

                case Outfit.HardHat:
                {
                    // Scaphandrier à l'ancienne : gros casque de cuivre à hublots, toile épaisse, semelles de plomb.
                    Color copper = Rgb(0.76f, 0.38f, 0.18f), brass = Rgb(1f, 0.84f, 0.42f), lead = Rgb(0.42f, 0.44f, 0.50f);
                    Sleeves(c, main);
                    Legs(c, main, main, lead);
                    Row(c, 17, x0 - 1, x1 + 1, Rgb(0.42f, 0.28f, 0.18f), Part.Shirt);
                    if (front) Spots(c, lead, 5, 17, 6, 17, 9, 17, 10, 17);
                    float hx = side ? 7.8f : 7.5f, half = side ? 5f : 5.4f;
                    for (int x = 0; x < Width; x++)
                    {
                        for (int y = 2; y <= 13; y++)
                        {
                            float ox = (x - hx) / half, oy = (y - 7.8f) / 5.3f;
                            if (ox * ox + oy * oy > 1f) continue;
                            float fx = (x - (side ? 10.6f : 7.5f)) / (side ? 2f : 3.1f), fy = (y - 9.4f) / 2.7f, face = fx * fx + fy * fy;
                            float tone = 1.20f - (x - hx + half) / (half * 2f) * 0.45f - (y - 2) * 0.012f;
                            if (!back && face <= 1f) continue;
                            c.Set(x, y, !back && face < 2.1f ? brass : copper, Part.Hat, tone);
                        }
                    }

                    if (back) { Row(c, 8, 6, 9, brass); Row(c, 11, 6, 9, brass); }
                    if (side) { Spots(c, brass, 5, 8, 6, 8, 5, 10, 6, 10); Spots(c, Ink, 5, 9, 6, 9); }
                    if (front) { Row(c, 5, 6, 9, brass); c.Paint(7, 4, brass); c.Paint(8, 4, brass); }
                    c.Set(side ? 7 : 7, 2, brass, Part.Hat, 1.1f); c.Set(8, 2, brass, Part.Hat, 0.95f);
                    Row(c, 13, x0 - (side ? 0 : 1), x1 + (side ? 0 : 1), copper);
                    Row(c, 14, x0, x1, brass);
                    break;
                }

                case Outfit.Explorer:
                {
                    // Chemise à poches, foulard rouge, short, grandes chaussettes, chapeau de cuir et sac à dos.
                    Color leather = Rgb(0.52f, 0.32f, 0.18f), scarf = Rgb(0.86f, 0.24f, 0.22f), pack = Rgb(0.36f, 0.50f, 0.32f);
                    for (int x = 3; x <= 12; x++) { for (int y = 18; y <= 20; y++) c.Paint(x, y, Rgb(0.58f, 0.46f, 0.28f), Part.Shorts); c.Paint(x, 22, Snow, Part.Skin); c.Paint(x, 23, leather, Part.Sandal); }
                    if (front) { Spots(c, scarf, 6, 13, 7, 13, 8, 13, 9, 13, 7, 14, 8, 14); Spots(c, dark, 5, 15, 5, 16, 10, 15, 10, 16); Row(c, 18, 4, 11, leather); c.Paint(8, 18, Gold); Spots(c, pack, 4, 13, 11, 13, 4, 14, 11, 14); }
                    if (back) { c.Cylinder(4, 13, 11, 18, pack, Part.Tool, roundTop: true); Row(c, 13, 5, 10, Rgb(0.80f, 0.62f, 0.36f), Part.Tool); Row(c, 16, 5, 10, Color.Lerp(pack, Color.black, 0.3f), Part.Tool); Spots(c, Gold, 6, 16, 9, 16); }
                    if (side) { Spots(c, scarf, 9, 13, 10, 13, 10, 14); c.Cylinder(3, 13, 5, 18, pack, Part.Tool, roundTop: true); c.Paint(3, 13, Rgb(0.80f, 0.62f, 0.36f)); c.Paint(4, 13, Rgb(0.80f, 0.62f, 0.36f)); }
                    Dome(c, side ? 7.8f : 8f, 5.6f, side ? 3.3f : 3.7f, 3.2f, leather, 6);
                    c.Darken(side ? 8 : 7, 3, 0.2f); c.Darken(8, 3, 0.2f);
                    Row(c, 6, side ? 5 : 4, side ? 10 : 11, Rgb(0.90f, 0.74f, 0.42f));
                    Row(c, 7, 2, 13, leather); Row(c, 8, 3, 12, Color.Lerp(leather, Color.black, 0.25f));
                    break;
                }

                case Outfit.Yukata:
                {
                    // Yukata indigo à vaguelettes blanches, large ceinture rouge nouée dans le dos, chapeau de paille tressée.
                    Color obi = Rgb(0.90f, 0.30f, 0.26f), straw = Rgb(0.94f, 0.80f, 0.48f), wave = Rgb(0.80f, 0.88f, 0.98f);
                    Sleeves(c, main);
                    c.Cylinder(x0, 18, x1, 22, main, Part.Shorts);
                    for (int x = 1; x <= 14; x++) for (int y = 13; y <= 22; y++) if ((x + y * 2) % 5 == 0 && (x + y) % 2 == 0 && (c.Is(x, y, Part.Shirt) || c.Is(x, y, Part.Shorts))) c.Paint(x, y, wave);
                    if (front) { Spots(c, Snow, 6, 13, 7, 14, 8, 14, 9, 13); c.Paint(7, 15, Snow); for (int y = 19; y <= 22; y++) c.Paint(8, y, dark); }
                    Row(c, 17, x0, x1, obi); Row(c, 18, x0, x1, Color.Lerp(obi, Color.black, 0.15f));
                    if (back) { Spots(c, light, 6, 16, 9, 16); Spots(c, obi, 5, 16, 6, 16, 9, 16, 10, 16, 7, 16, 8, 16, 7, 19, 8, 19); }
                    if (side) Spots(c, obi, 4, 16, 4, 17, 4, 19);
                    for (int y = 3; y <= 7; y++) { int w = y == 7 ? 7 : (y - 2) * 3 / 2 + 1; Row(c, y, 8 - w, 7 + w, y % 2 == 0 ? straw : Color.Lerp(straw, Rgb(0.55f, 0.36f, 0.16f), 0.28f)); }
                    break;
                }

                case Outfit.Shark:
                    // Grenouillère de requin : capuche-gueule pleine de dents, ventre blanc, aileron et queue.
                    Suit(c, main, dark);
                    Hood(c, main, side, back);
                    if (front)
                    {
                        for (int y = 14; y <= 20; y++) Row(c, y, y < 16 ? 6 : 5, y < 16 ? 9 : 10, Snow, Part.None, paint: true);
                        Row(c, 6, 4, 11, Rgb(0.52f, 0.12f, 0.18f)); Row(c, 7, 4, 11, Rgb(0.52f, 0.12f, 0.18f));
                        Spots(c, Snow, 4, 7, 6, 7, 9, 7, 11, 7, 5, 6, 7, 6, 8, 6, 10, 6);
                        Spots(c, Ink, 4, 4, 11, 4); Spots(c, Snow, 5, 4, 10, 4);
                        Fin(c, main, 7, 1, 8, 1, 7, 2, 8, 2, 6, 3, 7, 3, 8, 3, 9, 3);
                    }
                    else if (back)
                    {
                        Fin(c, dark, 7, 1, 8, 1, 7, 2, 8, 2, 6, 3, 7, 3, 8, 3, 9, 3);
                        Fin(c, dark, 7, 13, 7, 14, 8, 14, 7, 15, 8, 15, 6, 16, 7, 16, 8, 16, 9, 16);
                        Fin(c, dark, 7, 19, 8, 19, 6, 20, 9, 20, 5, 21, 10, 21, 5, 22, 10, 22);
                    }
                    else
                    {
                        for (int y = 14; y <= 20; y++) c.Paint(10, y, Snow);
                        Row(c, 6, 9, 11, Rgb(0.52f, 0.12f, 0.18f)); Row(c, 7, 9, 12, Rgb(0.52f, 0.12f, 0.18f)); Spots(c, Snow, 9, 7, 11, 7, 10, 6); c.Paint(9, 4, Ink); c.Paint(8, 4, Snow);
                        Fin(c, main, 6, 1, 6, 2, 7, 2, 6, 3, 7, 3, 8, 3);
                        Fin(c, dark, 4, 14, 3, 15, 4, 15, 4, 16, 4, 20, 3, 20, 2, 19, 2, 20, 1, 18, 2, 21);
                    }
                    break;

                case Outfit.Lobster:
                {
                    // Costume de homard : grosses pinces, anneaux du ventre, yeux au bout des tiges et antennes.
                    Color claw = Rgb(0.96f, 0.32f, 0.22f), belly = Rgb(0.98f, 0.62f, 0.44f);
                    Suit(c, main, dark);
                    Hood(c, main, side, back);
                    for (int y = 14; y <= 20; y += 2) Row(c, y, side ? 8 : front ? 5 : 4, side ? 10 : front ? 10 : 11, front || side ? belly : dark, Part.None, paint: true);
                    if (side)
                    {
                        Fin(c, main, 9, 3, 9, 2, 6, 3); c.Set(9, 1, Snow, Part.Hat, 1f); c.Set(10, 1, Ink, Part.Hat, 1f);
                        Fin(c, dark, 7, 2, 6, 1, 5, 0, 4, 0);
                        c.Ellipse(10.5f, 17.5f, 2.5f, 2.1f, claw, Part.Tool); c.Clear(12, 17); c.Set(9, 19, dark, Part.Tool, 0.9f);
                        Fin(c, dark, 4, 19, 3, 20, 3, 21, 2, 21, 4, 20);
                    }
                    else
                    {
                        Fin(c, main, 5, 3, 10, 3, 5, 2, 10, 2);
                        c.Set(5, 1, back ? main : Snow, Part.Hat, 1f); c.Set(10, 1, back ? main : Snow, Part.Hat, 1f);
                        if (front) { c.Set(5, 2, Ink, Part.Hat, 1f); c.Set(10, 2, Ink, Part.Hat, 1f); }
                        Fin(c, dark, 3, 3, 2, 2, 1, 1, 12, 3, 13, 2, 14, 1);
                        c.Ellipse(2f, 17.4f, 2.1f, 2.5f, claw, Part.Tool); c.Ellipse(14f, 17.4f, 2.1f, 2.5f, claw, Part.Tool);
                        c.Clear(2, 19); c.Clear(13, 19); c.Darken(2, 18, 0.3f); c.Darken(13, 18, 0.3f);
                        if (back) Fin(c, dark, 7, 20, 8, 20, 6, 21, 7, 21, 8, 21, 9, 21, 5, 22, 6, 22, 9, 22, 10, 22);
                    }
                    break;
                }

                case Outfit.Tuxedo:
                {
                    // Smoking, noeud papillon, haut-de-forme à ruban : pour les soirées à l'aquarium.
                    Color red = Rgb(0.84f, 0.18f, 0.26f);
                    Sleeves(c, main);
                    Legs(c, main, main, Rgb(0.08f, 0.08f, 0.10f));
                    if (front) { for (int y = 14; y <= 16; y++) Spots(c, Snow, 7, y, 8, y); c.Paint(6, 14, Snow); c.Paint(9, 14, Snow); Spots(c, red, 6, 13, 7, 13, 8, 13, 9, 13); c.Paint(10, 15, red); c.Paint(8, 17, Gold); }
                    if (side) { c.Paint(10, 13, red); c.Paint(10, 14, Snow); c.Paint(10, 15, Snow); }
                    if (!front) { int t0 = side ? 5 : 5, t1 = side ? 6 : 10; for (int y = 18; y <= 21; y++) for (int x = t0; x <= t1; x++) if (side || x < 7 || x > 8 || y < 20) c.Set(x, y, main, Part.Shorts, 0.9f); }
                    for (int y = 1; y <= 6; y++) Row(c, y, side ? 5 : 5, 10, main);
                    Row(c, 6, 5, 10, red);
                    Row(c, 7, side ? 3 : 3, 12, main);
                    for (int y = 2; y <= 5; y++) c.Paint(6, y, Color.Lerp(main, Color.white, 0.25f));
                    break;
                }

                case Outfit.Winter:
                {
                    // Gros pull à frise blanche, écharpe verte, pantalon chaud, bottes fourrées et bonnet à pompon.
                    Color scarf = Rgb(0.22f, 0.56f, 0.42f), boot = Rgb(0.50f, 0.32f, 0.20f);
                    Sleeves(c, main);
                    Legs(c, Rgb(0.26f, 0.32f, 0.48f), boot, boot);
                    for (int x = 2; x <= 13; x++) { if (x % 2 == 0) c.Paint(x, 15, Snow, Part.Shirt); else c.Paint(x, 16, Snow, Part.Shirt); c.Paint(x, 18, dark, Part.Shirt); }
                    for (int x = 3; x <= 12; x++) c.Paint(x, 21, Snow, Part.Shorts);
                    Row(c, 13, x0, x1, scarf);
                    if (front) { c.Set(10, 14, scarf, Part.Shirt, 1f); c.Set(10, 15, scarf, Part.Shirt, 0.95f); c.Set(10, 16, light, Part.Shirt, 1f); }
                    if (side) { c.Set(4, 14, scarf, Part.Shirt, 0.9f); c.Set(4, 15, scarf, Part.Shirt, 0.85f); }
                    Dome(c, side ? 7.8f : 8f, 6.6f, side ? 3.8f : 4.2f, 3.2f, main, 7);
                    Row(c, 7, side ? 5 : 4, 11, Snow); Row(c, 8, side ? 5 : 4, 11, Snow);
                    for (int x = 5; x <= 10; x += 2) c.Paint(x, 5, Snow, Part.Hat);
                    c.Ellipse(side ? 7.6f : 8f, 2.6f, 1.8f, 1.6f, Snow, Part.Hat);
                    break;
                }

                default:
                    // Costume de poisson-clown : bandes blanches cernées de noir, nageoires sur les côtés et sur la tête.
                    Suit(c, main, Ink);
                    Hood(c, main, side, back);
                    foreach (int y in new[] { 14, 18 })
                    {
                        Row(c, y, 1, 14, Ink, Part.None, paint: true); Row(c, y + 1, 1, 14, Snow, Part.None, paint: true); Row(c, y + 2, 1, 14, Ink, Part.None, paint: true);
                    }

                    if (side) { for (int y = 4; y <= 11; y++) if (c.Is(6, y, Part.Hat)) { c.Paint(6, y, Snow); c.Paint(5, y, Ink); c.Paint(7, y, Ink); } }
                    else for (int x = 3; x <= 12; x++) { if (c.Is(x, 5, Part.Hat)) c.Paint(x, 5, Snow); if (c.Is(x, 4, Part.Hat)) c.Paint(x, 4, Ink); if (c.Is(x, 6, Part.Hat)) c.Paint(x, 6, Ink); }
                    Fin(c, main, 6, 2, 7, 1, 8, 1, 9, 2, 7, 2, 8, 2); c.Paint(7, 1, Ink); c.Paint(8, 1, Ink);
                    if (side) { Fin(c, main, 3, 17, 3, 18, 2, 17, 2, 19, 4, 18, 3, 19); Spots(c, Ink, 2, 17, 2, 19); }
                    else { Fin(c, main, 1, 9, 1, 10, 2, 10, 2, 9, 14, 9, 14, 10, 13, 10, 13, 9); Spots(c, Ink, 1, 9, 14, 9, 1, 10, 14, 10); }
                    if (back) { Fin(c, main, 7, 20, 8, 20, 6, 21, 9, 21, 7, 21, 8, 21, 6, 22, 9, 22); Spots(c, Ink, 6, 22, 9, 22); }
                    break;
            }
        }

        // ---------- Pièces communes ----------

        /// <summary>Manches longues : la peau des bras prend la couleur, sauf les mains (reconnues à leur lumière, voir les bras du pêcheur).</summary>
        private static void Sleeves(Canvas c, Color color)
        {
            for (int x = 0; x < Width; x++)
            {
                bool raised = x <= 2 || x >= 13;
                for (int y = raised ? 5 : 14; y <= 17; y++)
                {
                    float light = c.Light[x, y];
                    bool hand = Mathf.Abs(light - 1.1f) < 0.01f || Mathf.Abs(light - 0.85f) < 0.01f || x == 12 && light == 1f;
                    if (!hand) c.Paint(x, y, color, Part.Skin);
                }
            }
        }

        private static void Legs(Canvas c, Color top, Color low, Color shoes)
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 18; y <= 20; y++) c.Paint(x, y, top, Part.Shorts);
                for (int y = 21; y <= 22; y++) c.Paint(x, y, low, Part.Skin);
                for (int y = 21; y <= 23; y++) c.Paint(x, y, shoes, Part.Sandal);
            }
        }

        /// <summary>Grenouillère : une seule couleur du cou aux pieds.</summary>
        private static void Suit(Canvas c, Color color, Color feet)
        {
            Sleeves(c, color);
            Legs(c, color, color, feet);
        }

        /// <summary>Capuche ronde qui laisse voir le visage.</summary>
        private static void Hood(Canvas c, Color color, bool side, bool back)
        {
            float hx = side ? 7.4f : 7.5f, half = side ? 4.6f : 5f;
            for (int x = 0; x < Width; x++)
            {
                for (int y = 3; y <= 13; y++)
                {
                    float ox = (x - hx) / half, oy = (y - 8.2f) / 5.2f;
                    if (ox * ox + oy * oy > 1f) continue;
                    float fx = (x - (side ? 10.6f : 7.5f)) / (side ? 2.6f : 3.4f), fy = (y - 10f) / 2.7f;
                    if (!back && fx * fx + fy * fy <= 1f) continue;
                    c.Set(x, y, color, Part.Hat, 1.14f - (x - hx + half) / (half * 2f) * 0.38f);
                }
            }
        }

        private static void Dome(Canvas c, float cx, float cy, float rx, float ry, Color color, int maxY) => c.Ellipse(cx, cy, rx, ry, color, Part.Hat, maxY);

        /// <summary>Une rangée, éclairée à gauche. <paramref name="paint"/> : seulement là où le corps est déjà dessiné.</summary>
        private static void Row(Canvas c, int y, int x0, int x1, Color color, Part part = Part.Hat, bool paint = false)
        {
            for (int x = x0; x <= x1; x++)
            {
                if (paint) { if (c.Is(x, y, Part.Shirt) || c.Is(x, y, Part.Shorts)) c.Paint(x, y, color); }
                else c.Set(x, y, color, part, 1.12f - (x - x0) / Mathf.Max(1f, x1 - x0) * 0.3f);
            }
        }

        private static void Spots(Canvas c, Color color, params int[] xy)
        {
            for (int i = 0; i + 1 < xy.Length; i += 2) c.Paint(xy[i], xy[i + 1], color);
        }

        private static void Fin(Canvas c, Color color, params int[] xy)
        {
            for (int i = 0; i + 1 < xy.Length; i += 2) c.Set(xy[i], xy[i + 1], color, Part.Hat, xy[i] < 8 ? 1.08f : 0.9f);
        }
    }
}
