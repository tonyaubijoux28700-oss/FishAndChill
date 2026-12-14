using System.Collections.Generic;
using System.Linq;
using FishAndChill.Collection;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// La page « Préhistoire » du carnet (<see cref="FishIndex"/>). À gauche, les deux ou trois bêtes de la zone : leur dessin
    /// (une silhouette tant qu'elles ne sont pas ranimées) et leur fossile, dont les morceaux trouvés se posent sur
    /// l'empreinte. À droite, la fiche de la bête choisie et une frise des époques.
    /// </summary>
    public sealed class PrehistoryPage
    {
        /// <summary>Bêtes par zone, au plus : une par ligne sur la page de gauche.</summary>
        public const int PerZone = 3;

        private static readonly Color Ink = new Color(0.26f, 0.16f, 0.08f);
        private static readonly Color InkSoft = new Color(0.50f, 0.38f, 0.24f);
        private static readonly Color Gold = new Color(1.00f, 0.84f, 0.30f);
        private static readonly Color CellTint = new Color(0.86f, 0.80f, 0.66f);
        private static readonly Color Silhouette = new Color(0.10f, 0.08f, 0.06f, 0.85f);
        private static readonly Color DarkWater = new Color(0.62f, 0.60f, 0.56f);
        private static readonly Color Green = new Color(0.24f, 0.50f, 0.20f);
        private static readonly Color Rust = new Color(0.72f, 0.36f, 0.08f);

        private static readonly Color[] PeriodColors =
        {
            new Color(0.45f, 0.62f, 0.45f), new Color(0.58f, 0.48f, 0.72f), new Color(0.80f, 0.56f, 0.28f), new Color(0.40f, 0.62f, 0.64f), new Color(0.82f, 0.42f, 0.30f),
            new Color(0.28f, 0.60f, 0.78f), new Color(0.50f, 0.72f, 0.34f), new Color(0.88f, 0.64f, 0.40f), new Color(0.90f, 0.80f, 0.34f),
        };

        private static readonly float[] PeriodWidths = { 70f, 80f, 70f, 86f, 62f, 76f, 62f, 56f, 64f };

        private sealed class CardView
        {
            public Image Frame;
            public Image Water;
            public Image Beast;
            public Text Name;
            public FossilView Fossil;
            public Text Count;
            public Text State;
            public Text Title;
        }

        /// <summary>L'empreinte du fossile et, par-dessus, les morceaux trouvés.</summary>
        private sealed class FossilView
        {
            public Image Imprint;
            public readonly List<Image> Pieces = new List<Image>();
        }

        private readonly UiSkin _skin;
        private readonly Sprite _cell;
        private readonly PlayerProgress _progress;
        private readonly Dictionary<string, List<PrehistoricSpecies>> _byZone;
        private readonly RectTransform _left;
        private readonly RectTransform _right;
        private readonly CardView[] _cards = new CardView[PerZone];
        private readonly Image[] _periods = new Image[GeologicTime.Periods.Length];
        private readonly Text[] _periodNames = new Text[GeologicTime.Periods.Length];
        private readonly Text[] _stats = new Text[3];
        private Text _zoneName;
        private Text _counter;
        private Text _name;
        private Text _scientific;
        private Image _water;
        private Image _beast;
        private Text _description;

        public PrehistoryPage(RectTransform leftPage, RectTransform rightPage, UiSkin skin, Sprite cell, IEnumerable<PrehistoricSpecies> species, PlayerProgress progress)
        {
            _skin = skin;
            _cell = cell;
            _progress = progress;
            _byZone = species.Where(s => s != null).GroupBy(s => s.ZoneId).ToDictionary(g => g.Key, g => g.Take(PerZone).ToList());
            _left = Layer(leftPage);
            _right = Layer(rightPage);
            BuildLeft();
            BuildRight();
            Show(false);
        }

        private FossilHunt Hunt => _progress != null ? _progress.Fossils : null;

        private List<PrehistoricSpecies> In(string zoneId) =>
            zoneId != null && _byZone.TryGetValue(zoneId, out List<PrehistoricSpecies> list) ? list : new List<PrehistoricSpecies>();

        public int Count(string zoneId) => In(zoneId).Count;

        public int RevivedCount(string zoneId) => Hunt != null ? In(zoneId).Count(s => Hunt.IsRevived(s.Id)) : 0;

        public void Show(bool shown)
        {
            ShowLeft(shown);
            ShowRight(shown);
        }

        public void ShowLeft(bool shown) => _left.gameObject.SetActive(shown);

        public void ShowRight(bool shown) => _right.gameObject.SetActive(shown);

        /// <summary>La bête sous le pointeur (0 à 2), -1 s'il n'y en a pas.</summary>
        public int CardAt(Vector2 screen)
        {
            for (int i = 0; i < _cards.Length; i++)
            {
                RectTransform rect = _cards[i].Frame.rectTransform;
                if (rect.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(rect, screen)) return i;
            }

            return -1;
        }

        // ---------- Rafraîchissement ----------

        public void RefreshLeft(string zoneId, string zoneName)
        {
            List<PrehistoricSpecies> species = In(zoneId);
            _zoneName.text = zoneName;
            _counter.text = $"Bêtes ranimées : {RevivedCount(zoneId)} / {species.Count}";
            for (int i = 0; i < _cards.Length; i++)
            {
                CardView card = _cards[i];
                bool exists = i < species.Count;
                card.Frame.gameObject.SetActive(exists);
                if (!exists) continue;

                Place(card, i, species.Count > 2);
                PrehistoricSpecies s = species[i];
                int total = s.Pieces.Count, found = Found(s);
                bool alive = Alive(s);
                PaintBeast(card.Beast, card.Water, s, alive);
                card.Name.text = found > 0 ? s.DisplayName : "???";
                card.Fossil.Imprint.sprite = s.Imprint;
                for (int k = 0; k < card.Fossil.Pieces.Count; k++)
                {
                    bool has = k < total && Hunt != null && Hunt.HasPiece(s.Id, k + 1, total);
                    card.Fossil.Pieces[k].gameObject.SetActive(has);
                    if (has) card.Fossil.Pieces[k].sprite = s.Pieces[k];
                }

                card.Count.text = total == 1 ? (found > 0 ? "Trouvé en un morceau" : "0 / 1 morceau") : $"{found} / {total} morceaux";
                card.State.text = alive ? AgeText(s) : found == total ? "À ranimer au laboratoire" : found > 0 ? "Incomplet" : "À découvrir";
                card.State.color = alive ? Green : found == total ? Rust : InkSoft;
            }
        }

        public void RefreshRight(string zoneId, int selected)
        {
            List<PrehistoricSpecies> species = In(zoneId);
            if (selected < 0 || selected >= species.Count)
            {
                ShowRight(false);
                return;
            }

            PrehistoricSpecies s = species[selected];
            int total = s.Pieces.Count, found = Found(s);
            bool known = found > 0, alive = Alive(s);
            _name.text = known ? s.DisplayName : "???";
            _scientific.text = known ? s.ScientificName : "Espèce inconnue";
            PaintBeast(_beast, _water, s, alive);
            _description.text = alive ? s.Description
                : found == total ? "Le fossile est complet. La Dr Teva a une cuve, au laboratoire, qui pourrait bien le ranimer..."
                : known ? "Il manque encore des morceaux pour savoir à quoi ressemblait cette bête."
                : "Son fossile dort encore dans la roche de cette zone. Un orage finira par le dégager...";
            _stats[0].text = "Taille\n" + (alive ? PrehistoricTable.SizeText(s.SizeRangeCm.x, s.SizeRangeCm.y) : "?");
            _stats[1].text = "Il y a\n" + (known ? $"{s.AgeMillionYears} millions d'années" : "?");
            _stats[2].text = $"Fossile\n{found} / {total}";

            int period = known ? GeologicTime.IndexOf(s.Period) : -1;
            for (int i = 0; i < _periods.Length; i++)
            {
                bool on = i == period;
                _periods[i].color = on ? Color.Lerp(PeriodColors[i], Color.white, 0.25f) : Color.Lerp(PeriodColors[i], CellTint, 0.72f);
                _periods[i].rectTransform.sizeDelta = new Vector2(PeriodWidths[i] + (on ? 10f : 0f), on ? 50f : 36f);
                _periodNames[i].color = on ? Ink : InkSoft;
                if (on) _periods[i].transform.SetAsLastSibling();
            }
        }

        /// <summary>Case choisie qui pulse, case survolée éclaircie, et la bête qui flotte doucement.</summary>
        public void Animate(int selected, int hovered)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f);
            for (int i = 0; i < _cards.Length; i++)
            {
                _cards[i].Frame.color = i == selected ? Color.Lerp(Color.white, Gold, 0.25f + 0.35f * pulse) : i == hovered ? Color.Lerp(CellTint, Color.white, 0.6f) : CellTint;
                _cards[i].Frame.rectTransform.localScale = Vector3.one * (i == selected ? 1.02f : i == hovered ? 1.01f : 1f);
            }

            _beast.rectTransform.anchoredPosition = new Vector2(Mathf.Sin(Time.unscaledTime * 1.3f) * 6f, Mathf.Sin(Time.unscaledTime * 2.6f) * 4f);
        }

        private int Found(PrehistoricSpecies s) => Hunt != null ? Hunt.FoundPieces(s.Id, s.Pieces.Count) : 0;

        /// <summary>Où en est une bête ranimée : bébé, jeune ou adulte.</summary>
        private string AgeText(PrehistoricSpecies s)
        {
            switch (_progress.Nursery.StageOf(s.Id))
            {
                case AgeStage.Baby: return "Bébé, à la nurserie";
                case AgeStage.Young: return "Jeune, à la nurserie";
                case AgeStage.Adult: return !_progress.Nursery.IsReleased(s.Id) ? "Adulte, à la nurserie" : s.Feminine ? "Relâchée" : "Relâché";
                default: return s.Feminine ? "Ranimée" : "Ranimé";
            }
        }

        private bool Alive(PrehistoricSpecies s) => Hunt != null && Hunt.IsRevived(s.Id);

        private void PaintBeast(Image beast, Image water, PrehistoricSpecies s, bool alive)
        {
            beast.sprite = s.Sprite;
            beast.color = alive ? Color.white : Silhouette;
            Color clear = _skin != null ? Color.white : new Color(0.2f, 0.55f, 0.65f);
            water.color = alive ? clear : clear * DarkWater;
        }

        // ---------- Construction ----------

        private static RectTransform Layer(RectTransform page)
        {
            var go = new GameObject("Préhistoire", typeof(RectTransform));
            go.transform.SetParent(page, false);
            var rect = go.GetComponent<RectTransform>();
            UiFactory.Stretch(rect);
            return rect;
        }

        private static Text Label(RectTransform parent, string name, int size, TextAnchor anchor, Color color, Vector2 position, Vector2 box)
        {
            Text text = UiFactory.Label(parent, name, size, anchor, color, shadow: false);
            UiFactory.Center(text.rectTransform, position, box);
            return text;
        }

        private static Image Picture(RectTransform parent, string name, Vector2 position, Vector2 box)
        {
            Image image = UiFactory.Plain(parent, name, Color.white);
            image.preserveAspect = true;
            UiFactory.Center(image.rectTransform, position, box);
            return image;
        }

        private Image Water(RectTransform parent, Vector2 position, Vector2 box)
        {
            Image water = UiFactory.Sliced(parent, "Fond d'eau", _skin != null ? _skin.WaterBackdrop : null, Color.white);
            UiFactory.Center(water.rectTransform, position, box);
            return water;
        }

        private void BuildLeft()
        {
            _zoneName = Label(_left, "Zone", 38, TextAnchor.MiddleLeft, Ink, new Vector2(-40f, 352f), new Vector2(580f, 50f));
            UiFactory.Bold(_zoneName);
            _counter = Label(_left, "Compteur", 24, TextAnchor.MiddleRight, InkSoft, new Vector2(190f, 348f), new Vector2(280f, 34f));
            int most = _byZone.Values.SelectMany(l => l).Select(s => s.Pieces.Count).DefaultIfEmpty(1).Max();
            for (int i = 0; i < _cards.Length; i++)
            {
                Image frame = UiFactory.Sliced(_left, $"Bête {i + 1}", _cell, CellTint);
                RectTransform rect = frame.rectTransform;
                UiFactory.Center(rect, new Vector2(0f, 160f - i * 322f), new Vector2(660f, 296f));
                Image water = Water(rect, new Vector2(-150f, 24f), new Vector2(330f, 212f));
                var card = new CardView
                {
                    Frame = frame,
                    Water = water,
                    Beast = Picture(water.rectTransform, "Bête", Vector2.zero, new Vector2(296f, 170f)),
                    Name = Label(rect, "Nom", 30, TextAnchor.MiddleCenter, Ink, new Vector2(-150f, -112f), new Vector2(330f, 40f)),
                    Fossil = new FossilView(),
                };
                card.Title = Label(rect, "Titre du fossile", 20, TextAnchor.MiddleCenter, InkSoft, new Vector2(170f, 114f), new Vector2(260f, 26f));
                card.Title.text = "Fossile";
                var place = new Vector2(170f, 22f);
                var box = new Vector2(280f, 140f);
                card.Fossil.Imprint = Picture(rect, "Empreinte", place, box);
                for (int k = 0; k < most; k++) card.Fossil.Pieces.Add(Picture(rect, $"Morceau {k + 1}", place, box));
                card.Count = Label(rect, "Morceaux", 22, TextAnchor.MiddleCenter, Ink, new Vector2(170f, -80f), new Vector2(280f, 30f));
                card.State = Label(rect, "État", 22, TextAnchor.MiddleCenter, InkSoft, new Vector2(170f, -112f), new Vector2(280f, 30f));
                _cards[i] = card;
            }
        }

        /// <summary>Range une ligne : hautes pour deux bêtes, plus basses pour trois.</summary>
        private static void Place(CardView card, int row, bool compact)
        {
            void Put(Graphic part, float x, float y, float w, float h)
            {
                part.rectTransform.anchoredPosition = new Vector2(x, y);
                part.rectTransform.sizeDelta = new Vector2(w, h);
            }

            Put(card.Frame, 0f, compact ? 205f - row * 214f : 160f - row * 322f, 660f, compact ? 204f : 296f);
            Put(card.Water, -150f, compact ? 19f : 24f, 330f, compact ? 142f : 212f);
            Put(card.Beast, 0f, 0f, 296f, compact ? 122f : 170f);
            Put(card.Name, -150f, compact ? -75f : -112f, 330f, 40f);
            Put(card.Title, 170f, compact ? 80f : 114f, 260f, 26f);
            foreach (Image part in card.Fossil.Pieces.Append(card.Fossil.Imprint)) Put(part, 170f, compact ? 15f : 22f, 280f, compact ? 100f : 140f);
            Put(card.Count, 170f, compact ? -51f : -80f, 280f, 30f);
            Put(card.State, 170f, compact ? -78f : -112f, 280f, 30f);
        }

        private void BuildRight()
        {
            _name = Label(_right, "Nom", 42, TextAnchor.MiddleCenter, Ink, new Vector2(0f, 330f), new Vector2(680f, 54f));
            UiFactory.Bold(_name);
            _scientific = Label(_right, "Nom scientifique", 22, TextAnchor.MiddleCenter, InkSoft, new Vector2(0f, 290f), new Vector2(680f, 30f));
            _scientific.fontStyle = FontStyle.Italic;
            _water = Water(_right, new Vector2(0f, 124f), new Vector2(650f, 290f));
            _beast = Picture(_water.rectTransform, "Bête", Vector2.zero, new Vector2(600f, 250f));
            _description = Label(_right, "Description", 23, TextAnchor.UpperCenter, Ink, new Vector2(0f, -92f), new Vector2(640f, 100f));
            _description.horizontalOverflow = HorizontalWrapMode.Wrap;
            _description.lineSpacing = 1.05f;

            float[] widths = { 190f, 240f, 190f };
            for (int i = 0; i < _stats.Length; i++)
            {
                Image box = UiFactory.Sliced(_right, $"Chiffre {i + 1}", _cell, CellTint);
                UiFactory.Center(box.rectTransform, new Vector2((i - 1) * 225f, -196f), new Vector2(widths[i], 78f));
                _stats[i] = Label(box.rectTransform, "Texte", 22, TextAnchor.MiddleCenter, Ink, Vector2.zero, new Vector2(widths[i], 78f));
            }

            const float gap = 4f;
            float x = -(PeriodWidths.Sum() + gap * (PeriodWidths.Length - 1)) * 0.5f;
            for (int i = 0; i < _periods.Length; i++)
            {
                _periods[i] = UiFactory.Sliced(_right, GeologicTime.Periods[i], _cell, CellTint);
                UiFactory.Center(_periods[i].rectTransform, new Vector2(x + PeriodWidths[i] * 0.5f, -282f), new Vector2(PeriodWidths[i], 36f));
                _periodNames[i] = Label(_periods[i].rectTransform, "Époque", 15, TextAnchor.MiddleCenter, InkSoft, Vector2.zero, new Vector2(PeriodWidths[i], 36f));
                _periodNames[i].text = GeologicTime.Periods[i];
                x += PeriodWidths[i] + gap;
            }

            Label(_right, "Début de la frise", 16, TextAnchor.MiddleLeft, InkSoft, new Vector2(-225f, -320f), new Vector2(200f, 22f)).text = "Le plus ancien";
            Label(_right, "Fin de la frise", 16, TextAnchor.MiddleRight, InkSoft, new Vector2(225f, -320f), new Vector2(200f, 22f)).text = "Le plus récent";
        }
    }
}
