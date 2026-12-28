using UnityEngine;

namespace FishAndChill.Player
{
    /// <summary>Tenues de métiers, d'aventure et d'ailleurs (mêmes outils que <c>CharacterPainter.Outfits.cs</c>).</summary>
    public static partial class CharacterPainter
    {
        private static void DrawMoreOutfit(Canvas c, Outfit outfit, bool side, bool back)
        {
            Color main = ShirtOf(outfit), dark = Color.Lerp(main, Color.black, 0.30f), light = Color.Lerp(main, Color.white, 0.35f);
            bool front = !side && !back;
            int x0 = side ? 5 : 4, x1 = side ? 10 : 11;
            switch (outfit)
            {
                case Outfit.Ranger:
                {
                    // Rôdeur des bois : cape verte à capuche pointue, broche en feuille, tunique de cuir, arc et carquois dans le dos.
                    Color cloak = Rgb(0.22f, 0.42f, 0.28f), shade = Rgb(0.14f, 0.29f, 0.21f), leather = Rgb(0.58f, 0.38f, 0.20f), wood = Rgb(0.80f, 0.56f, 0.30f), feather = Rgb(0.90f, 0.32f, 0.26f);
                    Sleeves(c, Rgb(0.66f, 0.60f, 0.44f));
                    Legs(c, Rgb(0.34f, 0.28f, 0.24f), leather, Rgb(0.32f, 0.21f, 0.14f));
                    Row(c, 17, x0, x1, leather, Part.Shirt);
                    for (int x = x0; x <= x1; x++) c.Paint(x, 18, main, Part.Shorts);
                    Hood(c, cloak, side, back);
                    if (front)
                    {
                        Fin(c, cloak, 7, 2, 8, 2, 8, 1);
                        Spots(c, Gold, 7, 17, 8, 17);
                        for (int y = 14; y <= 21; y++) { c.Set(3, y, y % 3 == 0 ? shade : cloak, Part.Hat, 1.05f); c.Set(12, y, y % 3 == 0 ? shade : cloak, Part.Hat, 0.85f); }
                        Row(c, 13, 4, 11, cloak); Row(c, 14, 4, 5, cloak); Row(c, 14, 10, 11, shade);
                        Spots(c, Gold, 7, 13, 8, 13); c.Paint(8, 14, light);
                        Fin(c, wood, 13, 8, 14, 7, 14, 6); Fin(c, feather, 13, 6, 12, 5, 13, 5);
                    }
                    else if (back)
                    {
                        Fin(c, cloak, 7, 2, 8, 2, 7, 1);
                        for (int y = 13; y <= 21; y++) Row(c, y, y < 15 ? 4 : 3, y < 15 ? 11 : 12, y == 21 ? shade : cloak);
                        foreach (int x in new[] { 5, 8, 10 }) for (int y = 16; y <= 21; y++) c.Paint(x, y, shade);
                        for (int i = 0; i < 6; i++) Row(c, 12 + i, 9 - i / 2, 10 - i / 2, leather, Part.Tool);
                        Fin(c, feather, 10, 10, 11, 10, 10, 11, 11, 11); c.Set(12, 10, Snow, Part.Hat, 1f);
                        Fin(c, wood, 3, 10, 2, 11, 2, 12, 1, 13, 1, 14, 1, 15, 1, 16, 2, 17, 2, 18, 3, 19);
                    }
                    else
                    {
                        Fin(c, cloak, 5, 3, 4, 3, 3, 4, 4, 4);
                        for (int y = 13; y <= 21; y++) Row(c, y, y > 17 ? 3 : 4, y > 17 ? 6 : 6, y == 21 ? shade : cloak);
                        Row(c, 13, 4, 9, cloak); c.Paint(9, 13, Gold);
                        for (int y = 11; y <= 16; y++) c.Set(3, y, leather, Part.Tool, 1f);
                        Fin(c, feather, 2, 9, 3, 9, 2, 10, 3, 10);
                    }
                    break;
                }

                case Outfit.Ronin:
                {
                    // Samouraï sans maître : kimono gris usé, hakama, écharpe rouge, deux sabres et grand chapeau conique ébréché.
                    Color hakama = Rgb(0.20f, 0.20f, 0.28f), scarf = Rgb(0.80f, 0.18f, 0.18f), straw = Rgb(0.78f, 0.62f, 0.38f), weave = Rgb(0.56f, 0.42f, 0.26f), sheath = Rgb(0.36f, 0.12f, 0.14f);
                    Sleeves(c, main);
                    c.Cylinder(x0, 18, x1, 22, hakama, Part.Shorts);
                    for (int y = 19; y <= 22; y++) foreach (int x in side ? new[] { 7, 9 } : new[] { 5, 8, 10 }) c.Paint(x, y, Rgb(0.13f, 0.13f, 0.19f));
                    c.Paint(side ? 6 : 9, 22, main); c.Paint(x1, 21, dark);
                    Row(c, 17, x0, x1, Rgb(0.62f, 0.56f, 0.46f), Part.Shirt);
                    if (front)
                    {
                        Spots(c, Snow, 6, 14, 7, 15, 9, 14, 8, 15); c.Paint(7, 14, Rgb(0.90f, 0.72f, 0.56f)); c.Paint(8, 14, Rgb(0.90f, 0.72f, 0.56f));
                        for (int i = 0; i < 4; i++) c.Set(12 + i, 18 + i / 2, sheath, Part.Tool, 1f);
                        Fin(c, Gold, 11, 17); Fin(c, Snow, 10, 16, 9, 16);
                    }

                    if (back)
                    {
                        Spots(c, light, 7, 15, 8, 15, 7, 16, 8, 16);   // blason effacé
                        for (int i = 0; i < 5; i++) c.Set(4 - i, 17 + i / 2, sheath, Part.Tool, 1f);
                        Fin(c, scarf, 10, 14, 11, 15, 11, 16, 12, 17, 12, 18);
                    }

                    if (side)
                    {
                        for (int i = 0; i < 6; i++) c.Set(6 - i, 17 + i / 2, sheath, Part.Tool, 1f);
                        Fin(c, Gold, 8, 16); Fin(c, Snow, 9, 15, 10, 15);
                        Fin(c, scarf, 4, 13, 3, 13, 3, 14, 2, 14, 1, 15);
                    }

                    Row(c, 13, x0, x1, scarf);
                    if (!back) Row(c, 12, side ? 6 : 5, side ? 9 : 10, scarf);
                    for (int y = 2; y <= 7; y++)
                    {
                        int w = (y - 1) * 5 / 4 + (y == 7 ? 0 : 1);
                        Row(c, y, 8 - w, 7 + w, y % 2 == 0 ? straw : Color.Lerp(straw, weave, 0.45f));
                    }

                    c.Clear(3, 7); c.Paint(11, 7, weave); c.Paint(6, 5, weave); c.Paint(10, 4, weave); c.Clear(13, 7);
                    break;
                }

                case Outfit.Cyber:
                {
                    // Pêcheur de néons : blouson sombre à liserés lumineux, visière, crête de fibres et circuits sur les jambes.
                    Color cyan = Rgb(0.20f, 0.96f, 1f), pink = Rgb(1f, 0.26f, 0.72f), plate = Rgb(0.30f, 0.30f, 0.44f);
                    Sleeves(c, main);
                    Legs(c, Rgb(0.11f, 0.11f, 0.17f), plate, pink);
                    Dome(c, side ? 7.6f : 8f, 7.2f, side ? 3.9f : 4.9f, 4.4f, plate, 7);
                    if (side)
                    {
                        Row(c, 8, 4, 6, main); Row(c, 9, 4, 6, main);
                        for (int x = 7; x <= 12; x++) { c.Flat(x, 8, plate, Part.Hat); c.Flat(x, 9, cyan, Part.Hat); }
                        c.Flat(11, 9, Color.white, Part.Hat); c.Flat(5, 9, pink, Part.Hat);
                        Glow(c, cyan, 10, 14, 10, 15, 10, 16, 8, 15, 6, 17, 7, 17, 8, 19, 8, 20, 8, 21); Glow(c, pink, 5, 13, 6, 13, 7, 13);
                    }
                    else if (front)
                    {
                        for (int x = 3; x <= 12; x++) { c.Flat(x, 8, plate, Part.Hat); c.Flat(x, 9, cyan, Part.Hat); }
                        for (int x = 4; x <= 11; x++) c.Flat(x, 10, Rgb(0.10f, 0.58f, 0.78f), Part.Hat);
                        c.Flat(5, 9, Color.white, Part.Hat); c.Flat(6, 9, Color.white, Part.Hat);
                        Spots(c, plate, 5, 14, 10, 14, 5, 15, 10, 15);
                        Glow(c, cyan, 7, 14, 8, 15, 7, 16, 8, 17, 5, 19, 5, 20, 10, 20, 10, 21); Glow(c, pink, 5, 13, 6, 13, 9, 13, 10, 13, 5, 17, 10, 17, 2, 15, 13, 15);
                    }
                    else
                    {
                        Row(c, 8, 4, 11, main); Row(c, 9, 4, 11, plate); Row(c, 10, 5, 10, main); Glow(c, pink, 6, 9, 9, 9);
                        c.Cylinder(6, 13, 9, 17, plate, Part.Tool, roundTop: true);
                        Glow(c, cyan, 7, 14, 8, 14, 7, 16, 8, 16, 5, 19, 5, 20, 10, 20, 10, 21, 2, 15, 13, 15); Glow(c, pink, 7, 15, 8, 15);
                    }

                    // La crête, du rose au bleu.
                    if (side) for (int i = 0; i < 6; i++) { c.Flat(4 + i, i < 1 ? 4 : 3, Color.Lerp(cyan, pink, i / 5f), Part.Hat); if (i > 0) c.Flat(4 + i - 1, 2, Color.Lerp(cyan, pink, i / 5f), Part.Hat); if (i % 2 == 1) c.Flat(3 + i, 1, pink, Part.Hat); }
                    else
                    {
                        for (int y = 1; y <= 6; y++)
                        {
                            Color strand = Color.Lerp(pink, cyan, (y - 1) / 5f);
                            for (int x = y < 5 ? 6 : 7; x <= (y < 5 ? 9 : 8); x++) c.Flat(x, y, x % 2 == 0 ? strand : Color.Lerp(strand, Color.black, 0.22f), Part.Hat);
                        }

                        c.Flat(6, 0, pink, Part.Hat);
                        c.Flat(8, 0, pink, Part.Hat);
                    }
                    break;
                }

                case Outfit.Cook:
                {
                    // Cuisinier : grande toque bouffante, foulard, veste croisée et tablier taché.
                    Color check = Rgb(0.36f, 0.42f, 0.54f), red = Rgb(0.88f, 0.28f, 0.24f), fold = Rgb(0.80f, 0.84f, 0.90f), apron = Rgb(0.42f, 0.66f, 0.86f);
                    Sleeves(c, main);
                    Legs(c, check, check, Ink);
                    for (int x = x0; x <= x1; x++) for (int y = 18; y <= 22; y++) if ((x + y) % 2 == 0) c.Paint(x, y, Color.Lerp(check, Color.white, 0.4f), y < 21 ? Part.Shorts : Part.Skin);
                    if (!back)
                    {
                        int a0 = side ? 8 : 5;
                        for (int y = 16; y <= 20; y++) Row(c, y, a0, 10, y == 16 ? Color.Lerp(apron, Color.black, 0.2f) : apron, Part.Shorts);
                        c.Paint(9, 19, red); c.Paint(side ? 9 : 6, 18, Gold);
                        Spots(c, red, side ? 9 : 6, 13, side ? 9 : 9, 13, side ? 10 : 7, 13, side ? 10 : 8, 13, side ? 10 : 7, 14);
                        if (front) Spots(c, check, 6, 15, 9, 15);
                    }
                    else { Row(c, 16, 4, 11, apron, Part.Shirt); Spots(c, apron, 6, 17, 9, 17, 6, 18, 9, 18); Row(c, 13, 5, 10, red); }
                    float mx = side ? 7.4f : 8f;
                    c.Ellipse(mx - 2.6f, 3.0f, 2.6f, 2.4f, main, Part.Hat); c.Ellipse(mx + 2.6f, 3.0f, 2.6f, 2.4f, main, Part.Hat); c.Ellipse(mx, 2.5f, 3f, 2.5f, main, Part.Hat);
                    Row(c, 5, side ? 4 : 4, side ? 10 : 11, fold); Row(c, 6, side ? 4 : 4, side ? 10 : 11, main); Row(c, 7, side ? 4 : 4, side ? 10 : 11, main);
                    foreach (int x in new[] { 5, 8, 10 }) c.Paint(x, 4, fold, Part.Hat);
                    break;
                }

                case Outfit.Detective:
                {
                    // Détective : imperméable beige à col relevé, ceinture, et chapeau mou penché sur l'oeil.
                    Color belt = Rgb(0.42f, 0.28f, 0.18f), felt = Rgb(0.40f, 0.33f, 0.30f);
                    Sleeves(c, main);
                    Legs(c, main, Rgb(0.28f, 0.26f, 0.32f), Ink);
                    for (int y = 18; y <= 21; y++) Row(c, y, x0, x1, y == 21 ? dark : main, Part.Shorts);
                    Row(c, 17, x0, x1, belt, Part.Shirt);
                    if (front)
                    {
                        Spots(c, Snow, 7, 13, 8, 13); Spots(c, Rgb(0.74f, 0.20f, 0.24f), 7, 14, 8, 14, 8, 15);
                        Spots(c, dark, 6, 14, 9, 14, 6, 15, 9, 15, 8, 18, 8, 19, 8, 20, 8, 21); Spots(c, belt, 6, 16, 10, 16, 6, 19, 10, 19); Spots(c, Gold, 7, 17, 8, 17);
                        Fin(c, main, 4, 12, 11, 12, 4, 13, 11, 13);
                    }
                    else if (back) { Row(c, 12, 4, 11, main); Row(c, 13, 4, 11, dark); for (int y = 18; y <= 21; y++) c.Paint(8, y, dark); }
                    else { Fin(c, main, 5, 12, 6, 12, 5, 13, 9, 13); c.Paint(10, 17, Gold); Spots(c, dark, 10, 18, 10, 19, 10, 20, 9, 14); }
                    Dome(c, side ? 7.6f : 8f, 5.8f, side ? 3.6f : 4.0f, 3.6f, felt, 6);
                    c.Darken(7, 2, 0.3f); c.Darken(8, 3, 0.25f);
                    Row(c, 6, side ? 4 : 4, 11, Ink);
                    Row(c, 7, side ? 3 : 2, 13, felt);
                    if (front) { Row(c, 8, 8, 13, Color.Lerp(felt, Color.black, 0.3f)); c.Clear(2, 7); }
                    if (side) Row(c, 8, 10, 13, Color.Lerp(felt, Color.black, 0.3f));
                    break;
                }

                case Outfit.Cowboy:
                {
                    // Cow-boy : chemise rouge, gilet de vachette, foulard, étoile, jambières et grand chapeau relevé.
                    Color vest = Rgb(0.95f, 0.92f, 0.86f), spot = Rgb(0.34f, 0.22f, 0.16f), hat = Rgb(0.66f, 0.42f, 0.22f), jean = Rgb(0.30f, 0.42f, 0.66f), blue = Rgb(0.24f, 0.62f, 0.72f);
                    Sleeves(c, main);
                    Legs(c, jean, Rgb(0.52f, 0.32f, 0.18f), Rgb(0.38f, 0.22f, 0.13f));
                    for (int y = 14; y <= 17; y++) for (int x = x0; x <= x1; x++) if (!front || x < 7 || x > 8) c.Paint(x, y, (x * 3 + y * 5) % 7 < 2 ? spot : vest, Part.Shirt);
                    for (int x = x0; x <= x1; x++) c.Paint(x, 18, spot, Part.Shorts);
                    if (front) { Row(c, 13, 5, 10, blue); Spots(c, blue, 7, 14, 8, 14); c.Paint(7, 15, blue); Spots(c, Gold, 7, 18, 8, 18, 10, 15); foreach (int x in new[] { 5, 10 }) for (int y = 19; y <= 20; y++) c.Paint(x, y, hat, Part.Shorts); }
                    if (side) { Row(c, 13, 6, 9, blue); c.Paint(10, 14, blue); c.Paint(10, 18, Gold); }
                    if (back) { Row(c, 13, 5, 10, blue); Spots(c, blue, 7, 14, 8, 14); }
                    Dome(c, side ? 7.6f : 8f, 5.4f, side ? 3.4f : 3.8f, 3.8f, hat, 6);
                    c.Clear(side ? 7 : 7, 1); c.Darken(7, 2, 0.3f); c.Darken(8, 2, 0.2f);
                    Row(c, 6, side ? 4 : 4, 11, spot); if (!back) c.Paint(side ? 10 : 8, 6, Gold);
                    Row(c, 7, 2, 13, hat);
                    Fin(c, hat, 1, 6, 0, 5, 14, 6, 15, 5, 1, 5, 14, 5);
                    break;
                }

                case Outfit.Octopus:
                {
                    // Pieuvre : tête bombée tachetée, gros yeux, tentacules à ventouses autour de la taille.
                    Color sucker = Rgb(1f, 0.72f, 0.84f), spot = Rgb(0.84f, 0.52f, 0.92f);
                    Suit(c, main, dark);
                    Hood(c, main, side, back);
                    c.Ellipse(side ? 6.8f : 8f, 4.4f, side ? 4.6f : 5.2f, 4.2f, main, Part.Hat, 6);
                    Spots(c, spot, side ? 4 : 5, 2, side ? 5 : 6, 2, side ? 7 : 10, 1, side ? 3 : 11, 4, side ? 6 : 8, 3);
                    if (front) { foreach (int x in new[] { 4, 10 }) { c.Flat(x, 5, Snow, Part.Hat); c.Flat(x + 1, 5, Snow, Part.Hat); c.Flat(x, 6, Snow, Part.Hat); c.Flat(x + 1, 6, Snow, Part.Hat); } c.Flat(5, 6, Ink, Part.Hat); c.Flat(10, 6, Ink, Part.Hat); }
                    if (side) { c.Flat(9, 5, Snow, Part.Hat); c.Flat(10, 5, Snow, Part.Hat); c.Flat(9, 6, Snow, Part.Hat); c.Flat(10, 6, Ink, Part.Hat); }
                    if (side)
                    {
                        Fin(c, main, 4, 18, 3, 19, 2, 20, 1, 20, 0, 19, 5, 19, 4, 20, 4, 21, 3, 22, 2, 22, 10, 18, 11, 19, 12, 20, 13, 20, 14, 19, 8, 19, 8, 20, 9, 21, 10, 21);
                        Fin(c, sucker, 2, 21, 12, 21, 1, 21);
                        for (int y = 14; y <= 17; y++) c.Paint(10, y, sucker);
                    }
                    else
                    {
                        Fin(c, main, 3, 18, 2, 19, 1, 20, 0, 19, 0, 18, 12, 18, 13, 19, 14, 20, 15, 19, 15, 18, 4, 19, 3, 20, 3, 21, 2, 22, 1, 22, 11, 19, 12, 20, 12, 21, 13, 22, 14, 22, 6, 19, 6, 20, 5, 21, 9, 19, 9, 20, 10, 21);
                        Fin(c, sucker, 1, 21, 14, 21, 4, 20, 4, 21, 11, 20, 11, 21, 6, 21, 9, 21);
                        if (front) for (int y = 14; y <= 17; y++) Row(c, y, 6, 9, y % 2 == 0 ? sucker : Color.Lerp(sucker, main, 0.35f), Part.None, paint: true);
                    }
                    break;
                }

                case Outfit.Magician:
                {
                    // Sorcier des marées : longue robe étoilée, barbe d'écume, chapeau pointu tordu à la lune d'or.
                    Color trim = Rgb(0.34f, 0.80f, 0.86f);
                    Sleeves(c, main);
                    c.Cylinder(x0, 18, x1, 22, main, Part.Shorts);
                    if (!side) { c.Set(3, 21, main, Part.Shorts, 1.05f); c.Set(3, 22, main, Part.Shorts, 1.05f); c.Set(12, 21, main, Part.Shorts, 0.8f); c.Set(12, 22, main, Part.Shorts, 0.8f); }
                    for (int x = 3; x <= 12; x++) c.Paint(x, 22, trim, Part.Shorts);
                    for (int x = 1; x <= 14; x++) for (int y = 14; y <= 21; y++) if ((x * 5 + y * 3) % 17 == 0 && (c.Is(x, y, Part.Shirt) || c.Is(x, y, Part.Shorts))) c.Paint(x, y, Gold);
                    Row(c, 17, x0, x1, trim, Part.Shirt);
                    if (front) { Row(c, 13, 5, 10, Snow); Row(c, 14, 6, 9, Snow); Row(c, 15, 7, 8, Snow); c.Set(8, 16, Snow, Part.Hat, 0.95f); Spots(c, Snow, 5, 12, 10, 12, 6, 12, 9, 12); }
                    if (side) { Fin(c, Snow, 9, 13, 10, 13, 11, 13, 10, 14, 11, 14, 10, 15); Spots(c, Snow, 9, 12, 10, 12, 11, 12); }
                    for (int y = 1; y <= 6; y++)
                    {
                        int lean = side ? (y < 3 ? -2 : y < 4 ? -1 : 0) : y < 3 ? 2 : y < 4 ? 1 : 0;
                        int w = y < 3 ? y : y - 1;
                        Row(c, y, 8 - Mathf.Min(4, w) + lean, 7 + Mathf.Min(4, w) + lean - (side && y > 4 ? 1 : 0), main);
                    }

                    c.Set(side ? 4 : 11, 0, Gold, Part.Hat, 1f);
                    Row(c, 6, side ? 4 : 4, side ? 10 : 11, trim);
                    Row(c, 7, 1, 14, main);
                    if (!back) Spots(c, Gold, side ? 8 : 7, 3, side ? 7 : 6, 4, side ? 8 : 7, 5);
                    else Spots(c, Gold, 6, 4, 9, 5);
                    break;
                }

                case Outfit.Knight:
                {
                    // Chevalier : armure d'acier, tabard bleu au poisson d'or, heaume à visière relevée et panache rouge.
                    Color cloth = Rgb(0.20f, 0.38f, 0.74f), plume = Rgb(0.90f, 0.22f, 0.24f), joint = Rgb(0.40f, 0.44f, 0.54f);
                    Sleeves(c, main);
                    Legs(c, joint, main, joint);
                    for (int x = 0; x < Width; x++) { c.Paint(x, 16, joint, Part.Skin); c.Paint(x, 22, joint, Part.Skin); }
                    int t0 = side ? 6 : 5, t1 = side ? 9 : 10;
                    for (int y = 14; y <= 20; y++) Row(c, y, t0, t1, y == 20 ? Gold : cloth, y < 18 ? Part.Shirt : Part.Shorts);
                    if (side) Row(c, 17, 5, 10, Rgb(0.42f, 0.28f, 0.18f), Part.Shirt);
                    if (front) { Spots(c, Gold, 7, 15, 8, 15, 6, 16, 7, 16, 8, 16, 9, 15, 9, 17, 7, 17, 8, 17); c.Paint(7, 16, Ink); }
                    if (!side) foreach (int sx in new[] { 2, 11 }) { Row(c, 13, sx, sx + 2, main, Part.Tool); Row(c, 14, sx, sx + (sx == 2 ? 1 : 2), light, Part.Tool); }
                    Hood(c, main, side, back);
                    if (front) { Row(c, 6, 3, 12, joint); Row(c, 5, 3, 12, light); Spots(c, Ink, 5, 6, 7, 6, 8, 6, 10, 6); Spots(c, Gold, 3, 7, 12, 7); }
                    if (side) { Row(c, 6, 7, 12, joint); Row(c, 5, 7, 12, light); Spots(c, Ink, 9, 6, 11, 6); c.Paint(6, 7, Gold); }
                    if (back) { for (int y = 4; y <= 12; y++) c.Paint(8, y, joint, Part.Hat); Row(c, 12, 4, 11, joint); }
                    if (side) Fin(c, plume, 8, 2, 7, 2, 6, 1, 7, 1, 5, 1, 5, 2, 4, 2, 4, 3, 3, 3, 3, 4, 2, 5, 3, 5, 2, 6, 2, 7);
                    else Fin(c, plume, 7, 2, 8, 2, 7, 1, 8, 1, 8, 0, 9, 1, 9, 0, 6, 1);
                    if (back) for (int y = 3; y <= 9; y++) { c.Set(7, y, plume, Part.Hat, 1.05f); if (y < 8) c.Set(8, y, plume, Part.Hat, 0.88f); }
                    break;
                }

                default:
                {
                    // Astronaute : combinaison blanche matelassée, bulle de verre, boîtier de contrôle et sac de survie.
                    Color orange = Rgb(1f, 0.52f, 0.16f), grey = Rgb(0.62f, 0.66f, 0.74f), glass = Rgb(0.62f, 0.90f, 1f), blue = Rgb(0.24f, 0.44f, 0.84f);
                    Suit(c, main, grey);
                    for (int x = 0; x < Width; x++) { c.Paint(x, 16, orange, Part.Skin); c.Paint(x, 21, orange, Part.Skin); }
                    Row(c, 18, x0, x1, grey, Part.Shorts);
                    float hx = side ? 7.8f : 7.5f, half = side ? 5.6f : 6.2f;
                    for (int x = 0; x < Width; x++)
                    {
                        for (int y = 1; y <= 13; y++)
                        {
                            float ox = (x - hx) / half, oy = (y - 7.4f) / 6.2f, d = ox * ox + oy * oy;
                            if (d > 1f) continue;
                            float tone = 1.14f - (x - hx + half) / (half * 2f) * 0.34f;
                            bool shell = back ? true : side ? x < 6 : false;
                            if (shell) c.Set(x, y, main, Part.Hat, tone);
                            else if (d > 0.74f) c.Set(x, y, y > 11 ? grey : main, Part.Hat, tone);
                            else if (!c.Filled(x, y)) c.Flat(x, y, Color.Lerp(glass, blue, 0.18f + (y - 2) * 0.02f), Part.Hat);
                        }
                    }

                    if (front) { Spots(c, Color.white, 4, 4, 5, 3, 4, 5, 5, 4); Spots(c, grey, 5, 14, 6, 14, 7, 14, 8, 14, 9, 14, 10, 14, 5, 15, 10, 15); Spots(c, orange, 6, 15); Spots(c, blue, 7, 15, 8, 15); Spots(c, Rgb(0.90f, 0.24f, 0.24f), 9, 15); }
                    if (side) { Spots(c, Color.white, 9, 3, 10, 3, 11, 4); c.Cylinder(2, 13, 4, 19, grey, Part.Tool, roundTop: true); Spots(c, orange, 3, 15, 3, 17); Spots(c, blue, 10, 15); }
                    if (back) { Row(c, 6, 5, 10, orange); c.Cylinder(4, 12, 11, 19, grey, Part.Tool, roundTop: true); Row(c, 14, 5, 10, Color.Lerp(grey, Color.black, 0.25f), Part.Tool); Spots(c, orange, 6, 16, 9, 16); Spots(c, blue, 7, 17, 8, 17); }
                    break;
                }
            }
        }

        /// <summary>Points qui brillent : pleine lumière, sans ombre.</summary>
        private static void Glow(Canvas c, Color color, params int[] xy)
        {
            for (int i = 0; i + 1 < xy.Length; i += 2) if (c.Filled(xy[i], xy[i + 1])) c.Flat(xy[i], xy[i + 1], color, c.Parts[xy[i], xy[i + 1]]);
        }
    }
}
