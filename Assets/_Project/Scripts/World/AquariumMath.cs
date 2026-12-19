using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Règles de la vie des bassins (logique pure, testée) : bancs des petites espèces, trois plans de profondeur
    /// (couleur, vitesse, hauteur de nage) et cadrage de la vue de près.
    /// </summary>
    public static class AquariumMath
    {
        /// <summary>
        /// Nombre de poissons dans le banc d'une espèce, selon la longueur de sa miniature (en cases) : 5 pour les tout
        /// petits, 3 pour les petits, seul sinon. Les bêtes du fond vivent seules.
        /// </summary>
        public static int SchoolSize(float lengthUnits, bool onBottom)
        {
            if (onBottom) return 1;
            if (lengthUnits < 0.95f) return 5;
            if (lengthUnits < 1.35f) return 3;
            return 1;
        }

        /// <summary>Teinte d'un plan : le fond du bassin tire vers la couleur de l'eau, le devant reste vif.</summary>
        public static Color PlaneTint(int plane, Color water)
        {
            float amount = plane <= 0 ? 0.5f : plane == 1 ? 0.2f : 0f;
            Color far = Color.Lerp(water, Color.white, 0.35f);
            far.a = 1f;
            return Color.Lerp(Color.white, far, amount);
        }

        /// <summary>Les poissons du fond du bassin paraissent nager plus lentement.</summary>
        public static float PlaneSpeed(int plane) => plane <= 0 ? 0.75f : plane == 1 ? 0.9f : 1f;

        /// <summary>
        /// Hauteur de nage (0 au fond, 1 en surface) d'un plan, pour un tirage <paramref name="roll"/> entre 0 et 1 :
        /// le plan du fond nage plutôt haut, celui de devant plutôt bas, pour que tout le bassin soit habité.
        /// </summary>
        public static float DepthInPlane(int plane, float roll)
        {
            float r = Mathf.Clamp01(roll);
            return plane <= 0 ? Mathf.Lerp(0.4f, 1f, r) : plane == 1 ? Mathf.Lerp(0.15f, 0.9f, r) : Mathf.Lerp(0f, 0.65f, r);
        }

        /// <summary>
        /// Vue de près : taille orthographique (demi-hauteur visible) pour que le bassin <paramref name="tank"/> tienne
        /// en entier avec une marge, sur un écran d'un rapport <paramref name="aspect"/> (largeur / hauteur).
        /// </summary>
        public static float CloseUpSize(Rect tank, float aspect, float margin = 0.6f)
        {
            float byHeight = tank.height * 0.5f + margin;
            float byWidth = (tank.width * 0.5f + margin) / Mathf.Max(0.1f, aspect);
            return Mathf.Max(byHeight, byWidth);
        }

        /// <summary>Le milieu d'une espèce absente de la table : le fond et les petits au premier, les géants au dernier.</summary>
        public static int DefaultHabitat(float lengthUnits, bool onBottom, int habitats)
        {
            if (onBottom || habitats <= 1 || lengthUnits < 1.6f) return 0;
            return lengthUnits > 2.5f ? habitats - 1 : Mathf.Min(1, habitats - 1);
        }

        /// <summary>Hauteur du fond à <paramref name="x"/> cases, entre deux relevés pris toutes les cases.</summary>
        public static float GroundAt(float[] heights, float x)
        {
            if (heights == null || heights.Length == 0) return 0f;
            float at = Mathf.Clamp(x, 0f, heights.Length - 1);
            int i = Mathf.Min((int)at, heights.Length - 1), next = Mathf.Min(i + 1, heights.Length - 1);
            return Mathf.Lerp(heights[i], heights[next], at - i);
        }

        /// <summary>
        /// Place de la copie <paramref name="index"/> dans un banc centré sur le premier poisson (index 0, au milieu) : des
        /// rangées en quinconce, espacées selon la taille du dessin, pour qu'aucun n'en cache un autre.
        /// </summary>
        /// <summary>
        /// Attente avant qu'un poisson de banc ne suive le demi-tour du premier : plus il est loin de lui, plus il tourne
        /// tard (la vague passe d'un voisin à l'autre), sans dépasser 0,6 seconde.
        /// </summary>
        public static float SchoolTurnDelay(float offsetX, float fishLength)
        {
            float neighbours = Mathf.Abs(offsetX) / Mathf.Max(0.1f, fishLength);
            return Mathf.Min(0.6f, 0.06f + neighbours * 0.12f);
        }

        public static Vector2 SchoolSlot(int index, int count, Vector2 fish)
        {
            if (index <= 0 || count <= 1) return Vector2.zero;
            int rows = count <= 2 ? 1 : count <= 6 ? 2 : 3;
            int columns = Mathf.CeilToInt(count / (float)rows);
            int center = (rows / 2) * columns + columns / 2;
            int cell = index <= center ? index - 1 : index;   // la case du milieu est celle du premier
            Vector2 At(int c) => new Vector2((c % columns + (c / columns % 2) * 0.45f) * fish.x * 1.1f, c / columns * fish.y * 1.15f);
            return At(cell) - At(center);
        }

        /// <summary>Place de la copie <paramref name="index"/> à fleur d'eau ou sur le sable : tous sur la même ligne, espacés, de part et d'autre du premier.</summary>
        public static Vector2 LineSlot(int index, float fish) => new Vector2((index % 2 == 1 ? 1f : -1f) * ((index + 1) / 2) * fish * 1.7f, 0f);

        /// <summary>
        /// Le coin d'une espèce dans son milieu (<paramref name="span"/>, en cases) : un peu moins de la moitié, réparti sur
        /// toute la longueur selon son <paramref name="rank"/>, pour que les espèces ne s'attroupent pas au même endroit.
        /// <paramref name="schoolHalf"/> : demi-longueur de son banc et <paramref name="fish"/> : longueur du poisson, qui lui
        /// gardent la place de nager.
        /// </summary>
        public static Vector2 Territory(Vector2 span, int rank, float schoolHalf, float fish = 0f)
        {
            float length = Mathf.Max(0f, span.y - span.x);
            float width = Mathf.Min(length, Mathf.Max(length * 0.42f, schoolHalf * 2f + fish + 4f));
            float at = Mathf.Repeat(0.1f + rank * 0.618f, 1f);   // nombre d'or : deux voisins de rang tombent loin l'un de l'autre
            float start = Mathf.Lerp(span.x, span.y - width, at);
            return new Vector2(start, start + width);
        }

        /// <summary>Vue de près d'une grande vitre : on n'en voit qu'un morceau, jamais plus de <paramref name="half"/> cases de demi-hauteur.</summary>
        public static float WindowCloseUpSize(float fitted, float half = 2.9f) => Mathf.Min(fitted, half);
    }
}
