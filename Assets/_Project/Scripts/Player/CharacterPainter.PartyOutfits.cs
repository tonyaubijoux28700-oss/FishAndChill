using UnityEngine;

namespace FishAndChill.Player
{
    /// <summary>
    /// Tenues de fête et de fantaisie (mêmes outils que <c>CharacterPainter.Outfits.cs</c>). Certaines bougent avec le pas
    /// (<c>step</c> : 0 à l'arrêt, 1 et 2 en marchant) (écharpe, algues).
    /// </summary>
    public static partial class CharacterPainter
    {
        private static void DrawPartyOutfit(Canvas c, Outfit outfit, bool side, bool back, int step)
        {
            Color main = ShirtOf(outfit), dark = Color.Lerp(main, Color.black, 0.30f), light = Color.Lerp(main, Color.white, 0.35f);
            bool front = !side && !back;
            int x0 = side ? 5 : 4, x1 = side ? 10 : 11;
            switch (outfit)
            {
                case Outfit.Pajamas:
                {
                    // Pyjama à petits poissons, bonnet de nuit qui retombe, chaussons roses.
                    Color fish = Rgb(1f, 0.62f, 0.26f), cap = Rgb(0.36f, 0.46f, 0.80f), slipper = Rgb(0.96f, 0.56f, 0.68f);
                    Sleeves(c, main);
                    Legs(c, main, main, slipper);
                    for (int x = x0; x <= x1; x++) c.Paint(x, 18, dark, Part.Shorts);
                    if (side) Spots(c, fish, 6, 15, 7, 15, 9, 17, 10, 17, 7, 19, 8, 19);
                    else Spots(c, fish, 5, 15, 6, 15, 9, 14, 10, 14, 9, 17, 10, 17, 5, 19, 6, 19, 10, 20, 11, 20);
                    if (front) { Spots(c, Snow, 7, 13, 8, 13); Spots(c, cap, 8, 14, 8, 16); }
                    Dome(c, side ? 7.6f : 8f, 6f, side ? 3.9f : 4.3f, 4f, cap, 6);
                    for (int x = 3; x <= 12; x++) { c.Paint(x, 3, light, Part.Hat); c.Paint(x, 5, light, Part.Hat); }
                    Row(c, 7, side ? 4 : 3, side ? 11 : 12, Snow);
                    if (side) { Fin(c, cap, 5, 2, 4, 3, 3, 3, 3, 4, 2, 5, 2, 6); Fin(c, light, 4, 2, 2, 4); Fin(c, Snow, 1, 7, 2, 7, 1, 8, 2, 8); }
                    else { Fin(c, cap, 10, 2, 11, 3, 12, 3, 12, 4, 13, 5, 13, 6); Fin(c, light, 11, 2, 13, 4); Fin(c, Snow, 13, 7, 14, 7, 13, 8, 14, 8); }
                    break;
                }

                case Outfit.Mushroom:
                {
                    // Champignon : énorme chapeau rouge à pois blancs, collerette et pied crème.
                    Color cap = Rgb(0.88f, 0.20f, 0.18f), gill = Rgb(0.90f, 0.78f, 0.62f), foot = Rgb(0.56f, 0.40f, 0.28f);
                    Suit(c, main, foot);
                    Row(c, 18, x0, x1, gill, Part.Shorts);
                    Row(c, 13, x0 - 1, x1 + 1, Snow, Part.Shirt);
                    for (int x = x0 - 1; x <= x1 + 1; x += 2) c.Paint(x, 14, Snow);
                    c.Ellipse(8f, 7.4f, 8f, 7f, cap, Part.Hat, 7);
                    Row(c, 8, 2, 13, gill);
                    for (int x = 3; x <= 13; x += 2) c.Paint(x, 8, Color.Lerp(gill, foot, 0.4f));
                    if (back) Row(c, 9, 4, 11, Color.Lerp(gill, foot, 0.3f));
                    if (side) Spots(c, Snow, 2, 5, 3, 5, 2, 6, 3, 6, 6, 2, 7, 2, 6, 3, 7, 3, 8, 5, 9, 5, 9, 6, 8, 6, 12, 3, 12, 4, 13, 4, 14, 6, 14, 7, 5, 7);
                    else Spots(c, Snow, 2, 4, 3, 4, 2, 5, 3, 5, 7, 4, 8, 4, 7, 5, 8, 5, 7, 3, 8, 3, 6, 4, 9, 4, 12, 3, 13, 4, 12, 4, 5, 1, 6, 1, 1, 7, 4, 7, 5, 7, 11, 6, 12, 6, 14, 6, 14, 7, 10, 1);
                    break;
                }

                case Outfit.Ninja:
                {
                    // Ninja : cagoule, plastron croisé, écharpe rouge qui flotte, sabre dans le dos.
                    Color scarf = Rgb(0.90f, 0.22f, 0.24f), wrap = Rgb(0.62f, 0.64f, 0.74f), hilt = Rgb(0.86f, 0.72f, 0.36f), sheath = Rgb(0.36f, 0.18f, 0.20f);
                    int wave = step == 1 ? -1 : 0;
                    Sleeves(c, main);
                    Legs(c, main, wrap, Ink);
                    for (int x = 0; x < Width; x++) c.Paint(x, 16, wrap, Part.Skin);
                    Row(c, 17, x0, x1, wrap, Part.Shirt);
                    Hood(c, main, side, back);
                    if (!back)
                    {
                        // Seuls les yeux dépassent.
                        for (int x = side ? 7 : 4; x <= 12; x++) for (int y = 11; y <= 13; y++) if (c.Is(x, y, Part.Skin)) c.Cover(x, y, main, Part.Hat);
                        for (int x = side ? 7 : 4; x <= 12; x++) c.Paint(x, 8, dark, Part.Skin);
                        if (front) { Row(c, 7, 4, 11, wrap); Spots(c, light, 5, 14, 6, 15, 7, 16, 10, 14, 9, 15); }
                        else { Row(c, 7, 4, 11, wrap); Spots(c, light, 9, 14, 10, 15); }
                    }
                    else Row(c, 7, 3, 12, wrap);
                    if (front) { Fin(c, sheath, 12, 11, 13, 10); Fin(c, hilt, 13, 9, 14, 8); Fin(c, sheath, 14, 7, 15, 6); Row(c, 13, 4, 11, scarf); Fin(c, scarf, 3, 14 + wave, 2, 14 + wave, 1, 15 + wave); }
                    if (back)
                    {
                        for (int i = 0; i < 8; i++) c.Set(4 + i, 19 - i, sheath, Part.Tool, 1f);
                        Fin(c, hilt, 12, 11, 11, 10, 13, 12); Fin(c, sheath, 13, 10, 14, 9);
                        Row(c, 13, 4, 11, scarf); Fin(c, scarf, 6, 14, 5, 15, 5, 16, 4, 17 + wave, 7, 14, 7, 15, 7, 16, 8, 17 + wave);
                    }

                    if (side)
                    {
                        Fin(c, wrap, 3, 7, 2, 8 + wave, 3, 8);
                        for (int i = 0; i < 6; i++) c.Set(3 + i / 2, 18 - i, sheath, Part.Tool, 1f);
                        Fin(c, hilt, 4, 12, 5, 12, 6, 12); Fin(c, sheath, 5, 11, 5, 10, 6, 9);
                        Row(c, 13, 5, 10, scarf); Fin(c, scarf, 4, 14, 3, 14 + wave, 2, 14 + wave, 1, 15 + wave, 0, 15, 3, 15 + wave, 2, 15 + wave);
                    }
                    break;
                }

                case Outfit.Firefighter:
                {
                    // Pompier : casque chromé à visière relevée, veste marine à bandes réfléchissantes, bouteille d'air, bottes.
                    Color chrome = Rgb(0.84f, 0.87f, 0.92f), steel = Rgb(0.56f, 0.61f, 0.70f), band = Rgb(0.90f, 0.96f, 0.24f), silver = Rgb(0.88f, 0.90f, 0.92f), visor = Rgb(0.96f, 0.66f, 0.20f), red = Rgb(0.86f, 0.18f, 0.16f);
                    Sleeves(c, main);
                    Legs(c, main, main, Ink);
                    for (int x = 0; x < Width; x++) { c.Paint(x, 15, band, Part.Skin); c.Paint(x, 21, band, Part.Skin); c.Paint(x, 22, Ink, Part.Skin); }
                    for (int x = side ? 5 : 3; x <= (side ? 10 : 12); x++) { c.Paint(x, 16, band, Part.Shirt); c.Paint(x, 17, silver, Part.Shirt); c.Paint(x, 19, band, Part.Shorts); }
                    if (front) { Spots(c, dark, 8, 14, 8, 15, 8, 18); Spots(c, red, 5, 14, 6, 14); Spots(c, steel, 10, 14); Row(c, 13, 5, 10, dark, Part.Shirt); }
                    if (side)
                    {
                        Row(c, 8, 4, 6, dark); Row(c, 9, 4, 6, dark); Row(c, 10, 4, 5, dark); Row(c, 11, 4, 5, dark);
                        c.Cylinder(2, 12, 4, 18, red, Part.Tool, roundTop: true); c.Set(3, 11, steel, Part.Tool, 1f); Spots(c, silver, 2, 15, 3, 15, 4, 15);
                    }

                    if (back)
                    {
                        for (int y = 8; y <= 12; y++) Row(c, y, 4, 11, dark);
                        c.Cylinder(6, 12, 9, 18, red, Part.Tool, roundTop: true); Fin(c, steel, 7, 11, 8, 11); Row(c, 15, 6, 9, silver, Part.Tool);
                    }

                    Dome(c, side ? 7.4f : 8f, 6.6f, side ? 4.8f : 5.2f, 5f, chrome, 7);
                    if (front)
                    {
                        Row(c, 5, 4, 11, visor); Row(c, 6, 3, 12, Color.Lerp(visor, Color.black, 0.22f)); Spots(c, Color.white, 5, 5, 6, 5);
                        Row(c, 7, 3, 12, steel); Fin(c, red, 7, 3, 8, 3, 7, 4, 8, 4); Fin(c, steel, 3, 8, 12, 8, 3, 9, 12, 9);
                    }

                    if (side) { Row(c, 5, 8, 12, visor); Row(c, 6, 8, 12, Color.Lerp(visor, Color.black, 0.22f)); c.Paint(10, 5, Color.white); Row(c, 7, 3, 11, steel); Spots(c, red, 6, 5, 7, 5, 6, 6, 7, 6); Fin(c, steel, 6, 8, 6, 9); }
                    if (back) { Row(c, 7, 3, 12, steel); for (int y = 2; y <= 6; y++) c.Paint(8, y, steel); Row(c, 5, 6, 9, band); }
                    break;
                }

                case Outfit.Aviator:
                {
                    // Aviateur des premiers vols : bonnet de cuir, grosses lunettes, blouson à col de mouton, écharpe blanche au vent.
                    Color wool = Rgb(0.95f, 0.87f, 0.70f), cap = Rgb(0.36f, 0.21f, 0.13f), khaki = Rgb(0.70f, 0.60f, 0.42f), boot = Rgb(0.26f, 0.16f, 0.12f), brass = Rgb(0.92f, 0.70f, 0.30f), glass = Rgb(0.54f, 0.84f, 0.96f);
                    int wave = step == 1 ? -1 : 0;
                    Sleeves(c, main);
                    Legs(c, khaki, boot, boot);
                    for (int x = 0; x < Width; x++) c.Paint(x, 16, wool, Part.Skin);
                    Row(c, 18, x0, x1, wool, Part.Shorts);
                    if (front) { Spots(c, brass, 8, 15, 8, 16, 8, 17); Spots(c, dark, 5, 16, 6, 16, 10, 16, 11, 16); Spots(c, brass, 10, 15, 11, 15); }
                    if (side) { Spots(c, dark, 7, 16, 8, 16); c.Paint(10, 16, brass); }
                    if (back) { Row(c, 16, 5, 10, dark, Part.Shirt); Spots(c, dark, 8, 15, 8, 17); }
                    Hood(c, cap, side, back);
                    if (front)
                    {
                        Row(c, 5, 4, 11, brass); Row(c, 6, 4, 11, brass); Row(c, 7, 4, 11, cap);
                        foreach (int x in new[] { 5, 9 }) { c.Flat(x, 5, Color.white, Part.Hat); c.Flat(x + 1, 5, glass, Part.Hat); c.Flat(x, 6, glass, Part.Hat); c.Flat(x + 1, 6, glass, Part.Hat); }
                        Row(c, 13, 3, 12, wool); Row(c, 14, 4, 5, wool); Row(c, 14, 10, 11, wool);
                        Row(c, 13, 6, 9, Color.white); Fin(c, Color.white, 6, 14, 7, 14, 6, 15, 7, 15, 6, 16 + wave); Fin(c, brass, 4, 12, 11, 12);
                    }

                    if (side)
                    {
                        Row(c, 6, 3, 8, boot); Row(c, 5, 9, 12, brass); Row(c, 6, 9, 12, brass); c.Flat(10, 5, Color.white, Part.Hat); c.Flat(11, 5, glass, Part.Hat); c.Flat(10, 6, glass, Part.Hat); c.Flat(11, 6, glass, Part.Hat);
                        Row(c, 13, 4, 9, wool); Row(c, 14, 4, 6, wool);
                        Fin(c, Color.white, 9, 13, 10, 13, 5, 12, 4, 12, 3, 12 + wave, 2, 12 + wave, 1, 13 + wave, 0, 13, 3, 13 + wave, 2, 13 + wave, 1, 14 + wave);
                    }

                    if (back)
                    {
                        Row(c, 6, 3, 12, boot); for (int y = 3; y <= 11; y++) c.Paint(8, y, boot, Part.Hat);
                        Row(c, 12, 4, 11, wool); Row(c, 13, 3, 12, wool); Row(c, 14, 4, 11, wool);
                        Fin(c, Color.white, 5, 13, 6, 13, 5, 14, 6, 14, 5, 15, 6, 15, 4 - wave, 16, 5 - wave, 16, 4, 17, 5, 17);
                    }
                    break;
                }

                case Outfit.Musketeer:
                {
                    // Mousquetaire : casaque bleue à croix blanche, col de dentelle, grandes bottes à revers, rapière et feutre à plume.
                    Color felt = Rgb(0.26f, 0.19f, 0.20f), boot = Rgb(0.46f, 0.28f, 0.16f), plume = Rgb(0.98f, 0.96f, 0.92f), blade = Rgb(0.80f, 0.86f, 0.94f), trousers = Rgb(0.62f, 0.20f, 0.22f);
                    Sleeves(c, Snow);
                    Legs(c, trousers, boot, Color.Lerp(boot, Color.black, 0.4f));
                    for (int x = 0; x < Width; x++) c.Paint(x, 21, Color.Lerp(boot, Color.white, 0.3f), Part.Skin);
                    for (int y = 14; y <= 19; y++) Row(c, y, x0, x1, y == 19 ? Gold : main, y < 18 ? Part.Shirt : Part.Shorts);
                    if (!side)
                    {
                        for (int y = 14; y <= 18; y++) Spots(c, Snow, 7, y, 8, y);
                        Row(c, 16, 5, 10, Snow, Part.Shirt); Spots(c, Gold, 7, 16, 8, 16);
                        Row(c, 13, 4, 11, Color.white); Fin(c, Color.white, 5, 14, 10, 14);
                    }
                    else { Spots(c, Snow, 9, 14, 9, 15, 9, 16, 9, 17, 9, 18, 8, 16, 10, 16); Row(c, 13, 5, 10, Color.white); }

                    if (front) { Fin(c, Gold, 11, 17, 12, 16, 11, 18); for (int i = 0; i < 4; i++) c.Set(12 + i, 18 + i, blade, Part.Tool, 1.05f); }
                    if (back) { Fin(c, Gold, 4, 17, 3, 16, 4, 18); for (int i = 0; i < 4; i++) c.Set(3 - i, 18 + i, blade, Part.Tool, 1.05f); }
                    if (side) { Fin(c, Gold, 6, 17, 7, 16, 6, 18); for (int i = 0; i < 5; i++) c.Set(5 - i, 18 + (i + 1) * 3 / 4, blade, Part.Tool, 1.05f); }
                    Dome(c, side ? 7.6f : 8f, 5.6f, side ? 3.6f : 4f, 3.8f, felt, 6);
                    Row(c, 6, 4, side ? 10 : 11, Gold);
                    Row(c, 7, 1, 14, felt);
                    if (side) { Fin(c, felt, 13, 6, 14, 6); Fin(c, plume, 8, 5, 7, 4, 6, 3, 5, 3, 4, 3, 3, 4, 2, 4, 1, 5, 0, 6, 6, 2, 5, 2, 4, 2, 3, 3, 2, 5, 1, 6, 4, 4, 3, 5); }
                    else
                    {
                        int s = back ? -1 : 1, o = back ? 15 : 0;
                        Fin(c, felt, o + s, 6, o + s * 2, 6, o + s, 5);
                        Fin(c, plume, o + s * 9, 5, o + s * 10, 4, o + s * 10, 3, o + s * 11, 3, o + s * 11, 2, o + s * 12, 2, o + s * 12, 3, o + s * 13, 3, o + s * 13, 4, o + s * 14, 4, o + s * 14, 5, o + s * 15, 6, o + s * 12, 4, o + s * 11, 4, o + s * 13, 5, o + s * 15, 5);
                    }
                    break;
                }

                case Outfit.Centurion:
                {
                    // Centurion : cuirasse dorée, lanières de cuir, jambières, cape rouge et casque à grande crête en travers.
                    Color cape = Rgb(0.78f, 0.13f, 0.16f), fold = Rgb(0.56f, 0.08f, 0.13f), leather = Rgb(0.46f, 0.26f, 0.16f), helmet = Rgb(0.80f, 0.83f, 0.88f), shade = Rgb(0.66f, 0.42f, 0.16f), crest = Rgb(0.94f, 0.22f, 0.18f);
                    for (int x = 0; x < Width; x++) { c.Paint(x, 14, cape, Part.Skin); c.Paint(x, 16, Gold, Part.Skin); c.Paint(x, 21, main, Part.Skin); c.Paint(x, 22, main, Part.Skin); }
                    for (int x = x0; x <= x1; x++) { c.Paint(x, 18, x % 2 == 0 ? leather : Gold, Part.Shorts); c.Paint(x, 19, x % 2 == 0 ? leather : cape, Part.Shorts); c.Paint(x, 20, x % 2 == 0 ? Gold : cape, Part.Shorts); }
                    Row(c, 17, x0, x1, leather, Part.Shirt);
                    if (front)
                    {
                        Spots(c, light, 5, 14, 6, 14, 9, 14); Spots(c, shade, 5, 15, 6, 15, 7, 14, 7, 15, 9, 15, 10, 15, 7, 16, 8, 16); Spots(c, Gold, 7, 17, 8, 17);
                        Row(c, 13, 3, 12, cape); Spots(c, Gold, 4, 13, 11, 13);
                        for (int y = 14; y <= 21; y++) { Under(c, 3, y, cape); Under(c, 12, y, fold); if (y > 17) { Under(c, 2 - (step == 2 ? 1 : 0), y, cape); Under(c, 2, y, cape); Under(c, 13, y, fold); Under(c, 13 + (step == 1 ? 1 : 0), y, fold); } }
                    }

                    if (back)
                    {
                        for (int y = 13; y <= 21; y++)
                        {
                            int w = y < 15 ? 4 : y < 18 ? 5 : 6, sway = y < 19 || step == 0 ? 0 : step == 1 ? -1 : 1;
                            Row(c, y, 8 - w + sway, 7 + w + sway, cape);
                            Spots(c, fold, 5 + sway, y, 8 + sway, y, 11 + sway, y);
                        }

                        Row(c, 21, 3, 12, Gold); Spots(c, Gold, 4, 13, 11, 13);
                    }

                    if (side)
                    {
                        for (int y = 13; y <= 21; y++)
                        {
                            int left = 5 - (y - 12) / (step == 0 ? 4 : 2);
                            for (int x = left; x <= 5; x++) c.Set(x, y, (x + step) % 3 == 0 ? fold : cape, Part.Hat, 1.08f);
                        }

                        Row(c, 13, 5, 8, cape); Spots(c, Gold, 8, 13); Spots(c, shade, 9, 15, 10, 16, 8, 16);
                    }

                    // Le casque à couvre-joues, et sa crête en travers.
                    Hood(c, helmet, side, back);
                    for (int x = 4; x <= 11; x++) if (!back) c.Paint(x, 7, Gold, Part.Hat);
                    if (front) { Fin(c, Gold, 7, 6, 8, 6); Fin(c, helmet, 4, 11, 4, 12, 11, 11, 11, 12, 5, 12, 10, 12); }
                    if (side) { Fin(c, helmet, 8, 11, 8, 12, 9, 12, 12, 7); Fin(c, Gold, 3, 11, 4, 12, 2, 12); c.Paint(7, 10, Gold); }
                    if (back) { Row(c, 11, 3, 12, Gold); Row(c, 12, 3, 12, helmet); }
                    if (side)
                    {
                        for (int y = 0; y <= 5; y++) for (int x = 6; x <= 8; x++) c.Set(x, y, y > 3 ? Gold : crest, Part.Hat, x == 6 ? 1.15f : x == 7 ? 1f : 0.8f);
                    }
                    else
                    {
                        for (int x = 1; x <= 14; x++)
                        {
                            for (int y = 0; y <= 6; y++)
                            {
                                float u = x - 7.5f, v = y - 7.2f, d = Mathf.Sqrt(u * u + v * v);
                                if (d > 7.3f || d < 4.3f) continue;
                                c.Set(x, y, d < 5.1f ? Gold : x % 2 == 0 ? crest : Color.Lerp(crest, Color.black, 0.22f), Part.Hat, 1.12f - x * 0.02f);
                            }
                        }
                    }
                    break;
                }

                default:
                {
                    // Roi des abysses : robe de nuit étoilée de lueurs, cape d'algues, couronne de corail, trident et lanterne de baudroie.
                    Color weed = Rgb(0.16f, 0.46f, 0.38f), weedDark = Rgb(0.09f, 0.30f, 0.28f), coral = Rgb(1f, 0.42f, 0.40f), glow = Rgb(0.44f, 1f, 0.92f);
                    Sleeves(c, main);
                    c.Cylinder(x0, 18, x1, 22, main, Part.Shorts);
                    Row(c, 17, x0, x1, Gold, Part.Shirt);
                    for (int x = x0; x <= x1; x++) c.Paint(x, 22, x % 2 == 0 ? glow : dark, Part.Shorts);
                    if (front)
                    {
                        for (int y = 14; y <= 22; y++) { Color a = y % 3 == 0 ? weedDark : weed; if (y > 17) { c.Set(3, y, a, Part.Hat, 1.05f); c.Set(12, y, a, Part.Hat, 0.88f); } Under(c, 2 - (y + step) % 2, y, a); Under(c, 2, y, a); if (y > 17) Under(c, 13, y, a); }
                        Row(c, 13, 3, 12, weed); Spots(c, Gold, 7, 13, 8, 13); c.Paint(8, 14, glow);
                        Glow(c, glow, 6, 15, 9, 16, 5, 19, 9, 20, 7, 18);
                    }

                    if (back)
                    {
                        for (int y = 13; y <= 22; y++)
                        {
                            int w = y < 15 ? 5 : 6;
                            for (int x = 8 - w; x <= 7 + w; x++) c.Set(x, y, (x + (y + step) / 3) % 3 == 0 ? weedDark : weed, Part.Hat, 1.12f - (x - 8 + w) / (2f * w) * 0.3f);
                        }

                        foreach (int x in new[] { 3, 6, 9, 12 }) c.Clear(x, 22);
                        Glow(c, glow, 5, 16, 10, 18, 7, 20);
                    }

                    if (side)
                    {
                        for (int y = 13; y <= 22; y++) for (int x = 4 - (y - 12) / 4; x <= 6; x++) c.Set(x, y, (x + (y + step) / 3) % 3 == 0 ? weedDark : weed, Part.Hat, 1f);
                        Row(c, 13, 5, 9, weed); c.Paint(9, 13, Gold); Glow(c, glow, 9, 15, 8, 19, 10, 20);
                    }

                    // La couronne de corail.
                    int k0 = side ? 5 : 4, k1 = side ? 10 : 11;
                    Row(c, 6, k0, k1, coral); Row(c, 5, k0, k1, coral);
                    for (int x = k0; x <= k1; x += 2) c.Set(x + (x > 7 && !side ? 1 : 0), 4, coral, Part.Hat, 1.05f);
                    Fin(c, coral, k0, 3, k1, 3); Spots(c, Gold, k0 + 1, 6, k1 - 1, 6); Glow(c, glow, side ? 9 : 7, 6, side ? 9 : 8, 6);

                    // La lanterne, au bout de sa tige, un peu devant le front.
                    if (side) { Fin(c, weedDark, 8, 3, 9, 2, 10, 1, 11, 1, 12, 1, 13, 2); foreach (int x in new[] { 13, 14 }) foreach (int y in new[] { 3, 4 }) c.Flat(x, y, x == 13 && y == 3 ? Color.white : glow, Part.Hat); }
                    else if (front) { Fin(c, weedDark, 8, 4, 8, 3, 8, 2, 7, 1, 6, 1, 5, 1); foreach (int x in new[] { 4, 5 }) foreach (int y in new[] { 2, 3 }) c.Flat(x, y, x == 4 && y == 2 ? Color.white : glow, Part.Hat); }
                    else { Fin(c, weedDark, 7, 4, 7, 3, 7, 2, 8, 1, 9, 1, 10, 1); foreach (int x in new[] { 10, 11 }) foreach (int y in new[] { 2, 3 }) c.Flat(x, y, glow, Part.Hat); }

                    // Le trident : tenu de face, porté dans le dos sinon.
                    int tx = front ? 13 : 2;
                    for (int y = 9; y <= 22; y++) c.Set(tx, y, Gold, Part.Tool, y % 5 == 0 ? 0.8f : 1f);
                    for (int dx = -2; dx <= 2; dx++) for (int y = dx % 2 == 0 ? 4 : 7; y <= 7; y++) c.Set(tx + dx, y, Gold, Part.Tool, dx < 1 ? 1.08f : 0.88f);
                    break;
                }
            }
        }

        /// <summary>Un point derrière le personnage : seulement là où rien n'est dessiné.</summary>
        private static void Under(Canvas c, int x, int y, Color color)
        {
            if (!c.Filled(x, y)) c.Set(x, y, color, Part.Hat, x < 8 ? 1.08f : 0.9f);
        }
    }
}
