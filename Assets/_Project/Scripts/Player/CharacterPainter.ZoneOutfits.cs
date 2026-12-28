using UnityEngine;

namespace FishAndChill.Player
{
    /// <summary>Les tenues des zones, une par destination (mêmes outils que <c>CharacterPainter.Outfits.cs</c>).</summary>
    public static partial class CharacterPainter
    {
        private static void DrawZoneOutfit(Canvas c, Outfit outfit, bool side, bool back)
        {
            Color main = ShirtOf(outfit), dark = Color.Lerp(main, Color.black, 0.30f);
            bool front = !side && !back;
            int x0 = side ? 5 : 4, x1 = side ? 10 : 11;
            switch (outfit)
            {
                case Outfit.Islander:
                {
                    // Île Mahana : paréo rouge à fleurs, collier et couronne de fleurs fraîches.
                    Color cloth = Rgb(0.90f, 0.24f, 0.30f), leaf = Rgb(0.26f, 0.62f, 0.30f), pink = Rgb(1f, 0.56f, 0.70f), yellow = Rgb(1f, 0.86f, 0.30f);
                    Color[] flowers = { pink, Snow, yellow };
                    c.Cylinder(x0, 18, x1, 21, cloth, Part.Shorts);
                    for (int x = x0; x <= x1; x++)
                    {
                        for (int y = 18; y <= 21; y++) if ((x * 2 + y * 3) % 7 == 0) c.Paint(x, y, Snow);
                        c.Paint(x, 21, yellow, Part.Shorts);
                        c.Paint(x, 13, flowers[x % 3]);
                        if (front && x >= 5 && x <= 10) c.Paint(x, 14, flowers[(x + 1) % 3]);
                    }

                    if (front) Spots(c, pink, 7, 15, 8, 15);
                    if (side) Spots(c, pink, 9, 14, 10, 14);
                    Row(c, 6, side ? 4 : 4, 11, leaf);
                    for (int x = side ? 4 : 3; x <= (side ? 11 : 12); x++) c.Set(x, 5, x % 2 == 0 ? flowers[x / 2 % 3] : leaf, Part.Hat, x < 8 ? 1.1f : 0.95f);
                    for (int x = 5; x <= 10; x += 2) c.Set(x, 4, flowers[(x / 2 + 1) % 3], Part.Hat, 1.05f);
                    break;
                }

                case Outfit.Mountaineer:
                {
                    // Lac d'Annecy : gilet vert à boutons, chemise blanche, culotte de velours, chaussettes de laine, feutre à plume.
                    Color vest = Rgb(0.24f, 0.44f, 0.32f), velvet = Rgb(0.46f, 0.32f, 0.22f), wool = Rgb(0.82f, 0.30f, 0.26f), felt = Rgb(0.36f, 0.48f, 0.34f);
                    Sleeves(c, main);
                    Legs(c, velvet, wool, Rgb(0.34f, 0.22f, 0.15f));
                    for (int y = 13; y <= 17; y++) for (int x = x0; x <= x1; x++) if (!front || x < 7 || x > 8) c.Paint(x, y, vest, Part.Shirt);
                    if (front) { Spots(c, Gold, 6, 15, 9, 15, 6, 17, 9, 17); Spots(c, wool, 7, 13, 8, 13); }
                    if (back) Row(c, 17, 5, 10, Color.Lerp(vest, Color.black, 0.25f), Part.Shirt);
                    if (side) { c.Paint(10, 14, main); c.Paint(10, 15, main); }
                    Dome(c, side ? 7.8f : 8f, 5.8f, side ? 3.4f : 3.8f, 3.4f, felt, 6);
                    c.Darken(7, 3, 0.2f); c.Darken(8, 3, 0.2f);
                    Row(c, 6, side ? 5 : 4, side ? 10 : 11, wool);
                    Row(c, 7, 3, 12, felt);
                    if (!back) { int fx = side ? 6 : 11; Fin(c, Snow, fx, 4, fx, 3, fx + (side ? -1 : 1), 2, fx + (side ? -1 : 1), 1); c.Set(fx, 5, Gold, Part.Hat, 1f); }
                    break;
                }

                case Outfit.Macaw:
                {
                    // Fleuve Amazone : costume d'ara, bec crochu sur la capuche, ailes jaunes et bleues, longue queue.
                    Color blue = Rgb(0.16f, 0.42f, 0.88f), yellow = Rgb(1f, 0.82f, 0.20f), beak = Rgb(0.96f, 0.88f, 0.68f);
                    Suit(c, main, Rgb(0.36f, 0.34f, 0.38f));
                    Hood(c, main, side, back);
                    for (int x = 0; x < Width; x++)
                    {
                        if (!side && x > 3 && x < 12) continue;
                        if (side && (x < 6 || x > 8)) continue;
                        c.Paint(x, 15, yellow, side ? Part.None : Part.Skin); c.Paint(x, 15, yellow, Part.Shirt);
                        for (int y = 16; y <= 17; y++) { c.Paint(x, y, blue, Part.Skin); c.Paint(x, y, blue, Part.Shirt); }
                    }

                    if (front)
                    {
                        Spots(c, Snow, 4, 6, 5, 6, 10, 6, 11, 6, 4, 5, 5, 5, 10, 5, 11, 5); Spots(c, Ink, 5, 5, 10, 5);
                        Row(c, 5, 7, 8, beak); Row(c, 6, 6, 9, beak); Row(c, 7, 7, 8, Ink);
                        Fin(c, main, 7, 2, 8, 2, 8, 1);
                    }
                    else if (side)
                    {
                        Spots(c, Snow, 9, 5, 9, 6, 8, 5, 8, 6); c.Paint(9, 5, Ink);
                        Row(c, 5, 11, 12, beak); Row(c, 6, 11, 13, beak); c.Set(13, 7, Ink, Part.Hat, 1f);
                        Fin(c, main, 6, 2, 5, 2, 5, 1);
                        Fin(c, blue, 4, 18, 3, 19, 4, 19, 2, 20, 3, 20, 2, 21, 1, 22); c.Paint(4, 18, yellow);
                    }
                    else
                    {
                        Fin(c, main, 7, 2, 8, 2, 7, 1);
                        for (int y = 17; y <= 22; y++) { c.Set(7, y, y < 19 ? yellow : blue, Part.Hat, 1.08f); c.Set(8, y, y < 19 ? yellow : blue, Part.Hat, 0.9f); }
                        Fin(c, blue, 6, 19, 6, 20, 9, 19, 9, 20);
                    }
                    break;
                }

                case Outfit.Samurai:
                {
                    // Baie d'Izu : armure laquée rouge lacée d'or, épaulières, casque noir au grand croissant doré.
                    Color lacquer = Rgb(0.15f, 0.14f, 0.20f);
                    Sleeves(c, lacquer);
                    Legs(c, main, lacquer, Rgb(0.10f, 0.10f, 0.13f));
                    for (int x = x0; x <= x1; x++)
                    {
                        c.Paint(x, 14, x % 2 == 0 ? Gold : dark, Part.Shirt);
                        c.Paint(x, 16, x % 2 == 0 ? dark : Gold, Part.Shirt);
                        c.Paint(x, 18, lacquer, Part.Shorts);
                        c.Paint(x, 20, x % 2 == 0 ? Gold : dark, Part.Shorts);
                    }

                    if (front) Spots(c, Gold, 7, 18, 8, 18);
                    if (side) { Row(c, 13, 6, 9, main, Part.Shirt); Row(c, 14, 6, 9, Gold, Part.Shirt); Row(c, 15, 6, 9, main, Part.Shirt); }
                    else foreach (int sx in new[] { 1, 12 }) { Row(c, 13, sx, sx + 2, main, Part.Tool); Row(c, 14, sx, sx + 2, Gold, Part.Tool); Row(c, 15, sx, sx + 2, main, Part.Tool); }
                    Dome(c, side ? 7.6f : 8f, 6.8f, side ? 3.9f : 4.3f, 3.6f, lacquer, 7);
                    Row(c, 7, side ? 4 : 3, side ? 12 : 12, main);
                    if (side) { Row(c, 8, 3, 5, lacquer); Row(c, 9, 3, 5, main); Row(c, 10, 2, 5, lacquer); Fin(c, Gold, 11, 5, 11, 4, 12, 3, 12, 2, 12, 1); }
                    else if (back) for (int y = 8; y <= 11; y++) Row(c, y, 3, 12, y % 2 == 0 ? lacquer : main);
                    else { foreach (int x in new[] { 3, 12 }) { c.Set(x, 8, lacquer, Part.Hat, 1f); c.Set(x, 9, main, Part.Hat, 1f); c.Set(x, 10, lacquer, Part.Hat, 1f); } c.Paint(7, 6, Gold); c.Paint(8, 6, Gold); }
                    if (!side) Fin(c, Gold, 6, 5, 5, 4, 4, 3, 3, 2, 3, 1, 9, 5, 10, 4, 11, 3, 12, 2, 12, 1);
                    break;
                }

                case Outfit.Turtle:
                {
                    // Grande Barrière : tortue verte, ventre clair, vraie carapace dans le dos.
                    Color shell = Rgb(0.54f, 0.36f, 0.20f), seam = Rgb(0.88f, 0.72f, 0.40f), belly = Rgb(0.98f, 0.90f, 0.62f);
                    Suit(c, main, dark);
                    Hood(c, main, side, back);
                    if (front)
                    {
                        for (int y = 14; y <= 20; y++) Row(c, y, 5, 10, y % 3 == 0 ? Color.Lerp(belly, Color.black, 0.2f) : belly, Part.None, paint: true);
                        for (int y = 13; y <= 19; y++) { c.Set(3, y, shell, Part.Tool, 1.05f); c.Set(12, y, shell, Part.Tool, 0.85f); }
                        Spots(c, Snow, 4, 4, 5, 4, 10, 4, 11, 4); Spots(c, Ink, 5, 5, 10, 5, 7, 4, 8, 4);
                    }
                    else if (back)
                    {
                        c.Ellipse(8f, 16.8f, 5.6f, 4.8f, shell, Part.Tool);
                        for (int x = 2; x <= 13; x++) for (int y = 12; y <= 21; y++) if (c.Is(x, y, Part.Tool) && (Mathf.Abs(x - 7) + y == 15 || Mathf.Abs(x - 8) + y == 20 || y == 17 && (x < 6 || x > 9))) c.Paint(x, y, seam);
                        Fin(c, dark, 7, 22, 8, 22);
                    }
                    else
                    {
                        for (int y = 14; y <= 20; y++) c.Paint(10, y, belly);
                        c.Ellipse(4.2f, 16.6f, 2.9f, 4.4f, shell, Part.Tool);
                        Spots(c, seam, 4, 14, 3, 16, 5, 16, 4, 18, 2, 17); c.Paint(9, 4, Snow); c.Paint(9, 5, Ink);
                        Fin(c, dark, 3, 21);
                    }

                    foreach (int x in new[] { 5, 8, 10 }) if (c.Is(x, 3, Part.Hat)) c.Paint(x, 3, dark);
                    break;
                }

                case Outfit.Manta:
                {
                    // Maldives : raie manta, grandes ailes sous les bras, cornes de la tête, ventre blanc.
                    Suit(c, main, dark);
                    Hood(c, main, side, back);
                    if (side)
                    {
                        for (int y = 14; y <= 19; y++) c.Paint(10, y, Snow);
                        Fin(c, main, 11, 3, 12, 3, 12, 2, 10, 3); c.Paint(9, 5, Snow); c.Paint(9, 6, Ink);
                        for (int y = 14; y <= 19; y++) Row(c, y, 8 - (y - 13), 8, y == 19 ? Snow : dark, Part.Hat);
                        Fin(c, dark, 3, 20, 2, 21, 1, 21, 0, 22);
                    }
                    else
                    {
                        for (int y = 14; y <= 18; y++)
                        {
                            int reach = 18 - y;
                            Row(c, y, Mathf.Max(0, 3 - reach - 0), 3, y == 18 ? dark : main);
                            Row(c, y, 12, Mathf.Min(15, 12 + reach), y == 18 ? dark : main);
                        }

                        Fin(c, main, 4, 3, 4, 2, 5, 3, 11, 3, 11, 2, 10, 3); Spots(c, Snow, 4, 2, 11, 2);
                        if (front) { for (int y = 14; y <= 20; y++) Row(c, y, 5, 10, Snow, Part.None, paint: true); foreach (int y in new[] { 15, 17 }) Spots(c, Rgb(0.62f, 0.66f, 0.74f), 5, y, 6, y, 9, y, 10, y); Spots(c, Snow, 4, 6, 11, 6); Spots(c, Ink, 4, 7, 11, 7); }
                        else { Spots(c, Snow, 5, 14, 6, 15, 10, 14, 9, 15, 5, 17, 10, 17, 2, 15, 13, 15); Fin(c, dark, 7, 19, 8, 19, 7, 20, 7, 21, 8, 22, 8, 23); }
                    }
                    break;
                }

                case Outfit.Skeleton:
                {
                    // Côte des Squelettes : combinaison noire aux os peints, capuche en crâne.
                    Suit(c, main, Ink);
                    Hood(c, Snow, side, back);
                    if (side)
                    {
                        Spots(c, Ink, 9, 5, 10, 5, 9, 6, 10, 6, 6, 6);
                        Spots(c, Snow, 9, 14, 10, 14, 9, 16, 10, 16, 7, 15, 7, 16, 7, 18, 7, 19, 7, 21, 8, 21);
                    }
                    else
                    {
                        if (front) { foreach (int x in new[] { 4, 5, 10, 11 }) { c.Paint(x, 5, Ink); c.Paint(x, 6, Ink); } Spots(c, Ink, 7, 6, 8, 6); }
                        else Spots(c, Rgb(0.72f, 0.72f, 0.74f), 7, 4, 7, 5, 8, 6, 7, 7, 8, 8);
                        foreach (int y in new[] { 14, 16 }) Row(c, y, 5, 10, Snow, Part.None, paint: true);
                        for (int y = 13; y <= 18; y++) c.Paint(7, y, Snow);
                        c.Paint(8, 18, Snow); c.Paint(6, 18, Snow); c.Paint(9, 18, Snow);
                        foreach (int x in new[] { 2, 13 }) { c.Paint(x, 14, Snow); c.Paint(x, 15, Snow); c.Paint(x, 17, Snow); }
                        foreach (int x in new[] { 5, 10 }) { c.Paint(x, 19, Snow); c.Paint(x, 20, Snow); c.Paint(x, 22, Snow); }
                    }
                    break;
                }

                case Outfit.Viking:
                {
                    // Fjords de Norvège : tunique à galon, col de fourrure, cape bleue, casque à cornes.
                    Color fur = Rgb(0.80f, 0.76f, 0.70f), steel = Rgb(0.66f, 0.70f, 0.78f), cape = Rgb(0.20f, 0.36f, 0.62f), boot = Rgb(0.34f, 0.23f, 0.16f);
                    Sleeves(c, Rgb(0.80f, 0.68f, 0.48f));
                    Legs(c, main, Rgb(0.36f, 0.34f, 0.36f), boot);
                    Row(c, 17, x0, x1, boot, Part.Shirt);
                    for (int x = x0; x <= x1; x++) c.Paint(x, 19, x % 2 == 0 ? Gold : Rgb(0.76f, 0.22f, 0.20f), Part.Shorts);
                    if (front) { Spots(c, Gold, 7, 17, 8, 17); Spots(c, Rgb(0.76f, 0.22f, 0.20f), 7, 15, 8, 15); }
                    if (back) for (int y = 14; y <= 21; y++) Row(c, y, 3, 12, y == 21 ? Color.Lerp(cape, Color.black, 0.3f) : cape);
                    if (side) for (int y = 14; y <= 21; y++) Row(c, y, y > 17 ? 3 : 4, 5, cape);
                    Row(c, 13, side ? 4 : 2, side ? 10 : 13, fur, Part.Tool);
                    if (!side) { Row(c, 14, 2, 4, fur, Part.Tool); Row(c, 14, 11, 13, fur, Part.Tool); }
                    Dome(c, side ? 7.6f : 8f, 6.8f, side ? 3.8f : 4.2f, 3.6f, steel, 7);
                    Row(c, 7, side ? 4 : 4, 11, Gold);
                    for (int y = 3; y <= 6; y++) { c.Paint(side ? 8 : 7, y, Gold, Part.Hat); if (!side) c.Paint(8, y, Gold, Part.Hat); }
                    if (front) { c.Set(7, 8, Gold, Part.Hat, 1f); c.Set(8, 8, Gold, Part.Hat, 1f); }
                    if (side) Fin(c, Snow, 6, 5, 5, 5, 5, 4, 4, 3, 4, 2, 5, 1);
                    else Fin(c, Snow, 3, 6, 2, 6, 2, 5, 1, 4, 1, 3, 2, 2, 12, 6, 13, 6, 13, 5, 14, 4, 14, 3, 13, 2);
                    break;
                }

                case Outfit.Dragon:
                {
                    // Baie d'Ha Long : dragon de jade, ventre doré, bois dorés, crinière et crête rouges.
                    Color mane = Rgb(0.92f, 0.28f, 0.22f), belly = Rgb(1f, 0.88f, 0.50f), scale = Rgb(0.34f, 0.84f, 0.62f);
                    Suit(c, main, Gold);
                    Hood(c, main, side, back);
                    for (int x = 1; x <= 14; x++) for (int y = 14; y <= 21; y++) if ((x + y) % 4 == 0 && y % 2 == 0 && c.Filled(x, y) && c.Base[x, y] == main) c.Paint(x, y, scale);
                    if (side)
                    {
                        for (int y = 14; y <= 20; y++) c.Paint(10, y, y % 2 == 0 ? belly : Gold);
                        Fin(c, Gold, 7, 3, 6, 2, 6, 1, 5, 0, 7, 1); Fin(c, mane, 4, 5, 3, 6, 3, 7, 4, 7, 2, 8, 3, 9, 3, 11, 2, 11, 4, 14, 3, 14, 4, 16, 3, 17);
                        c.Paint(9, 5, Snow); c.Paint(10, 5, Ink); Fin(c, main, 11, 6, 12, 6); Fin(c, Gold, 13, 7, 13, 8);
                        Fin(c, main, 4, 19, 3, 20, 2, 20, 1, 19, 1, 18); c.Set(1, 17, mane, Part.Hat, 1f);
                    }
                    else
                    {
                        Fin(c, Gold, 5, 3, 4, 2, 4, 1, 3, 0, 5, 1, 10, 3, 11, 2, 11, 1, 12, 0, 10, 1);
                        Fin(c, mane, 2, 6, 2, 8, 1, 7, 2, 10, 13, 6, 13, 8, 14, 7, 13, 10);
                        if (front)
                        {
                            for (int y = 14; y <= 20; y++) Row(c, y, 5, 10, y % 2 == 0 ? belly : Gold, Part.None, paint: true);
                            Spots(c, Snow, 4, 5, 5, 5, 10, 5, 11, 5); Spots(c, Ink, 5, 5, 10, 5); Spots(c, scale, 7, 5, 8, 5, 7, 6, 8, 6); Spots(c, Ink, 6, 6, 9, 6); Spots(c, Snow, 6, 7, 9, 7);
                        }
                        else
                        {
                            for (int y = 3; y <= 19; y += 2) { c.Set(7, y, mane, Part.Hat, 1.05f); c.Set(8, y, mane, Part.Hat, 0.9f); c.Paint(7, y + 1, mane); }
                            Fin(c, main, 7, 20, 8, 20, 8, 21, 9, 21, 9, 22, 10, 22); c.Set(11, 21, mane, Part.Hat, 1f); c.Set(11, 22, mane, Part.Hat, 1f);
                        }
                    }
                    break;
                }

                default:
                {
                    // Banquise : grenouillère d'ours polaire, oreilles rondes, museau et coussinets.
                    Color shade = Rgb(0.78f, 0.84f, 0.92f), pinkish = Rgb(0.94f, 0.72f, 0.74f);
                    Suit(c, main, shade);
                    Hood(c, main, side, back);
                    if (side)
                    {
                        c.Ellipse(6f, 3.6f, 1.7f, 1.7f, main, Part.Hat); c.Paint(5, 3, pinkish);
                        Row(c, 6, 11, 12, shade); Row(c, 7, 10, 12, shade); c.Set(12, 6, Ink, Part.Hat, 1f); c.Paint(9, 5, Ink);
                        for (int y = 15; y <= 19; y++) c.Paint(10, y, shade);
                        Fin(c, main, 4, 19, 3, 19, 3, 20);
                    }
                    else
                    {
                        c.Ellipse(4.3f, 3.6f, 1.8f, 1.8f, main, Part.Hat); c.Ellipse(11.7f, 3.6f, 1.8f, 1.8f, main, Part.Hat);
                        if (front)
                        {
                            Spots(c, pinkish, 4, 3, 11, 3); Spots(c, Ink, 5, 5, 10, 5);
                            Row(c, 6, 6, 9, shade); Row(c, 7, 6, 9, shade); Spots(c, Ink, 7, 6, 8, 6);
                            for (int y = 15; y <= 19; y++) Row(c, y, y == 15 || y == 19 ? 6 : 5, y == 15 || y == 19 ? 9 : 10, shade, Part.None, paint: true);
                        }
                        else c.Ellipse(8f, 19.4f, 1.8f, 1.6f, shade, Part.Hat);
                    }

                    for (int x = 4; x <= 11; x++) if (x != 6 && x != 9) c.Paint(x, 23, Ink, Part.Sandal);
                    break;
                }
            }
        }
    }
}
