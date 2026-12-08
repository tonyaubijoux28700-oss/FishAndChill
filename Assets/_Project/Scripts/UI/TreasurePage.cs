using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Onglet « Trésors » de l'inventaire (<see cref="InventoryHud"/>) : une carte au trésor du monde. Les dix zones à
    /// leur vraie place sur un vieux parchemin (<see cref="TreasureChartArt"/>), reliées par une route rouge en
    /// pointillés. Trésor déterré : son dessin dans un médaillon doré ; carte trouvée : la croix rouge, qui bat ;
    /// trésor inconnu : un « ? » à l'encre. À droite, un billet cacheté de cire détaille le choix (souris, ou Haut / Bas
    /// le long de la route) : l'objet et sa note, ou la carte en grand pour aller creuser.
    /// </summary>
    public sealed class TreasurePage
    {
        private static readonly Color Ink = new Color(0.22f, 0.13f, 0.07f);
        private static readonly Color Soft = new Color(0.42f, 0.32f, 0.22f);
        private static readonly Color Title = new Color(0.62f, 0.22f, 0.12f);
        private static readonly Color Shadow = new Color(0.30f, 0.22f, 0.16f, 0.45f);
        private static readonly Color FrameTint = new Color(0.78f, 0.56f, 0.24f);

        private const float Pixel = 4f;
        private const float MarkerRadius = 40f;
        private static readonly Vector2 MapCenter = new Vector2(-262f, -18f);
        private static readonly Vector2 MapSize = new Vector2(TreasureChartArt.Width, TreasureChartArt.Height) * Pixel;
        private static readonly Vector2 NoteCenter = new Vector2(584f, -18f);
        private static readonly Vector2 NoteSize = new Vector2(466f, 540f);

        private readonly PlayerProgress _progress;
        private readonly UiSkin _skin;
        private readonly Sprite _paper;
        private readonly Text _header;
        private readonly RectTransform _map;
        private readonly Image _chart;
        private readonly Image _ring;
        private readonly List<Slot> _slots = new List<Slot>();
        private readonly Image _bigPicture;
        private readonly Text _name;
        private readonly Text _zone;
        private readonly Text _note;
        private int[] _route = new int[0];
        private bool _built;
        private int _selected;
        private Vector2 _lastMouse = new Vector2(float.NaN, float.NaN);

        private sealed class Slot
        {
            public string ZoneId;
            public RectTransform Root;
            public Image Medallion;
            public Image Picture;
            public Image Cross;
            public Text Unknown;
            public Image Tag;
            public Text Caption;
            public TreasureState State;
        }

        public TreasurePage(RectTransform page, UiSkin skin, Sprite paper, PlayerProgress progress)
        {
            _progress = progress;
            _skin = skin;
            _paper = paper;
            _header = UiFactory.Label(page, "Titre", 32, TextAnchor.MiddleLeft, new Color(1f, 0.85f, 0.32f));
            UiFactory.Bold(_header);
            UiFactory.Center(_header.rectTransform, new Vector2(-250f, 290f), new Vector2(1140f, 40f));

            // La carte : un cadre doré, le parchemin du monde, puis les repères des zones par-dessus.
            Image frame = UiFactory.Sliced(page, "Cadre de la carte", skin != null ? skin.Slot : null, FrameTint);
            UiFactory.Center(frame.rectTransform, MapCenter, MapSize + new Vector2(20f, 20f));
            _chart = UiFactory.Plain(page, "Carte au trésor du monde", Color.white);
            _map = _chart.rectTransform;
            UiFactory.Center(_map, MapCenter, MapSize);
            _ring = UiFactory.Plain(_map, "Zone choisie", Color.white);
            _ring.sprite = TreasureChartArt.ToSprite(TreasureChartArt.Ring(30));
            _ring.rectTransform.sizeDelta = new Vector2(120f, 120f);

            Sprite medallion = TreasureChartArt.ToSprite(TreasureChartArt.Medallion(22));
            int index = 0;
            foreach (string zone in TreasureLore.ZoneIds)
            {
                var slot = new Slot { ZoneId = zone };
                var go = new GameObject($"Trésor {index + 1}", typeof(RectTransform));
                slot.Root = go.GetComponent<RectTransform>();
                slot.Root.SetParent(_map, false);
                slot.Root.sizeDelta = Vector2.one * MarkerRadius * 2f;
                slot.Medallion = UiFactory.Plain(slot.Root, "Médaillon", Color.white);
                slot.Medallion.sprite = medallion;
                UiFactory.Stretch(slot.Medallion.rectTransform);
                slot.Picture = UiFactory.Plain(slot.Root, "Trésor", Color.white);
                slot.Picture.preserveAspect = true;
                UiFactory.Center(slot.Picture.rectTransform, Vector2.zero, new Vector2(60f, 60f));
                slot.Cross = UiFactory.Plain(slot.Root, "Croix", Color.white);
                slot.Cross.preserveAspect = true;
                UiFactory.Center(slot.Cross.rectTransform, Vector2.zero, new Vector2(70f, 70f));
                slot.Unknown = UiFactory.Label(slot.Root, "Inconnu", 64, TextAnchor.MiddleCenter, new Color(0.36f, 0.22f, 0.10f), shadow: false);
                slot.Unknown.text = "?";
                UiFactory.Stretch(slot.Unknown.rectTransform);
                slot.Tag = UiFactory.Sliced(_map, "Étiquette", paper, paper != null ? Color.white : new Color(0.92f, 0.86f, 0.70f));
                slot.Caption = UiFactory.Label(slot.Tag.rectTransform, "Zone", 18, TextAnchor.MiddleCenter, Ink, shadow: false);
                UiFactory.Stretch(slot.Caption.rectTransform);
                _slots.Add(slot);
                index++;
            }

            // Le billet : parchemin un peu de travers, cacheté de cire rouge en haut.
            Image note = UiFactory.Sliced(page, "Billet du trésor", paper, paper != null ? Color.white : new Color(0.92f, 0.86f, 0.70f));
            UiFactory.Center(note.rectTransform, NoteCenter, NoteSize);
            note.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -1.2f);
            RectTransform n = note.rectTransform;
            Image seal = UiFactory.Plain(n, "Sceau", Color.white);
            seal.sprite = TreasureChartArt.ToSprite(TreasureChartArt.Seal(18));
            UiFactory.Center(seal.rectTransform, new Vector2(0f, NoteSize.y * 0.5f - 6f), new Vector2(72f, 72f));
            _bigPicture = UiFactory.Plain(n, "Grande image", Color.white);
            _bigPicture.preserveAspect = true;
            _name = UiFactory.Label(n, "Nom", 32, TextAnchor.MiddleCenter, Title, shadow: false);
            UiFactory.Bold(_name);
            _name.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_name.rectTransform, new Vector2(0f, -34f), new Vector2(420f, 72f));
            _zone = UiFactory.Label(n, "Zone", 22, TextAnchor.MiddleCenter, Soft, shadow: false);
            UiFactory.Center(_zone.rectTransform, new Vector2(0f, -80f), new Vector2(420f, 30f));
            _note = UiFactory.Label(n, "Note", 23, TextAnchor.UpperCenter, Ink, shadow: false);
            _note.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_note.rectTransform, new Vector2(0f, -180f), new Vector2(410f, 170f));
        }

        public string Help => "Souris ou Haut / Bas : choisir un trésor   •   ";

        private static TreasureDig Dig => TreasureDig.Instance;

        /// <summary>Dessine la carte et place les repères (au premier affichage : il faut la liste des zones du voyage).</summary>
        private void Build()
        {
            if (_built || Dig == null) return;
            _built = true;
            var positions = new List<Vector2>();
            foreach (Slot slot in _slots) positions.Add(Dig.MapPositionOf(slot.ZoneId));
            _route = TreasureChartLayout.RouteOrder(positions);
            var route = new List<Vector2>();
            foreach (int i in _route) route.Add(positions[i]);
            Texture2D chart = TreasureChartArt.Chart(route);
            _chart.sprite = Sprite.Create(chart, new Rect(0, 0, chart.width, chart.height), new Vector2(0.5f, 0.5f), 32f);

            var markers = new List<Vector2>();
            var tags = new List<Vector2>();
            for (int i = 0; i < _slots.Count; i++)
            {
                Slot slot = _slots[i];
                Vector2 at = new Vector2((positions[i].x - 0.5f) * MapSize.x, (positions[i].y - 0.5f) * MapSize.y);
                slot.Root.anchoredPosition = at;
                markers.Add(at);
                slot.Caption.text = Dig.ZoneName(slot.ZoneId);
                tags.Add(new Vector2(slot.Caption.preferredWidth + 18f, 26f));
                slot.Cross.sprite = Dig.MarkSprite;
            }

            TreasureChartLayout.Side[] sides = TreasureChartLayout.LabelSides(markers, MarkerRadius, tags);
            for (int i = 0; i < _slots.Count; i++)
            {
                UiFactory.Center(_slots[i].Tag.rectTransform, TreasureChartLayout.LabelCenter(markers[i], sides[i], MarkerRadius, tags[i]), tags[i]);
            }
        }

        public void Refresh()
        {
            if (_progress == null) return;
            Build();
            TreasureHunt hunt = _progress.Treasures;
            _header.text = hunt.HasShovel
                ? $"Trésors du cartographe : {hunt.DugCount} / {TreasureLore.Count}"
                : "Trésors : va voir le cartographe, au ponton de Mahana";
            for (int i = 0; i < _slots.Count; i++)
            {
                Slot slot = _slots[i];
                slot.State = hunt.StateOf(slot.ZoneId);
                bool dug = slot.State == TreasureState.Dug;
                slot.Medallion.gameObject.SetActive(dug);
                slot.Picture.gameObject.SetActive(dug);
                slot.Picture.sprite = Dig != null ? Dig.TreasureSprite(i) : null;
                slot.Cross.gameObject.SetActive(slot.State == TreasureState.Mapped && slot.Cross.sprite != null);
                slot.Unknown.gameObject.SetActive(slot.State == TreasureState.Missing || (slot.State == TreasureState.Mapped && slot.Cross.sprite == null));
                slot.Caption.color = slot.State == TreasureState.Mapped ? Title : Ink;
            }

            Select(_selected);
        }

        private void Select(int index)
        {
            _selected = Mathf.Clamp(index, 0, _slots.Count - 1);
            Slot slot = _slots[_selected];
            _ring.rectTransform.anchoredPosition = slot.Root.anchoredPosition;
            _ring.transform.SetAsFirstSibling();
            TreasureLore.Treasure lore = TreasureLore.At(_selected);
            TreasureState state = _progress != null ? _progress.Treasures.StateOf(slot.ZoneId) : TreasureState.Missing;
            string zone = Dig != null ? Dig.ZoneName(slot.ZoneId) : slot.ZoneId;
            switch (state)
            {
                case TreasureState.Dug:
                    _bigPicture.sprite = Dig != null ? Dig.TreasureSprite(_selected) : null;
                    _bigPicture.color = Color.white;
                    UiFactory.Center(_bigPicture.rectTransform, new Vector2(0f, 102f), new Vector2(200f, 200f));
                    _name.text = lore.Name;
                    _zone.text = $"{zone}  •  déterré";
                    _note.text = lore.Note;
                    break;
                case TreasureState.Mapped:
                    _bigPicture.sprite = Dig != null ? Dig.MapSprite(slot.ZoneId) : null;
                    _bigPicture.color = Color.white;
                    UiFactory.Center(_bigPicture.rectTransform, new Vector2(0f, 110f), new Vector2(400f, 196f));
                    _name.text = "Carte au trésor";
                    _zone.text = $"{zone}  •  carte en poche";
                    _note.text = "Compare la carte au paysage : à l'endroit du trésor, une croix rouge est peinte au sol. Creuse dessus.";
                    break;
                default:
                    _bigPicture.sprite = Dig != null ? Dig.TreasureSprite(_selected) : null;
                    _bigPicture.color = Shadow;
                    UiFactory.Center(_bigPicture.rectTransform, new Vector2(0f, 102f), new Vector2(200f, 200f));
                    _name.text = "???";
                    _zone.text = zone;
                    _note.text = _progress != null && _progress.Treasures.HasShovel
                        ? "Pas encore de carte. Pêche dans cette zone : une bouteille finira par la rapporter."
                        : "Le cartographe, au ponton de Mahana, cherche quelqu'un pour retrouver ses trésors.";
                    break;
            }

            _bigPicture.enabled = _bigPicture.sprite != null;
        }

        /// <summary>Les croix rouges battent doucement, l'anneau de la zone choisie respire.</summary>
        private void Animate()
        {
            float t = Time.unscaledTime;
            float beat = 1f + 0.10f * Mathf.Max(0f, Mathf.Sin(t * 4f));
            for (int i = 0; i < _slots.Count; i++)
            {
                Slot slot = _slots[i];
                slot.Cross.rectTransform.localScale = Vector3.one * beat;
                slot.Root.localScale = Vector3.one * (i == _selected ? 1.12f : 1f);
            }

            float breath = 0.5f + 0.5f * Mathf.Sin(t * 3f);
            _ring.rectTransform.localScale = Vector3.one * (1f + 0.06f * breath);
            _ring.color = new Color(1f, 1f, 1f, 0.65f + 0.35f * breath);
        }

        public void HandleInput()
        {
            Animate();
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            int count = _slots.Count;
            int step = 0;
            if (k != null && (k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame)) step = -1;
            if (k != null && (k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame)) step = 1;
            if (g != null && g.dpad.up.wasPressedThisFrame) step = -1;
            if (g != null && g.dpad.down.wasPressedThisFrame) step = 1;
            if (step != 0 && count > 0)
            {
                // Haut / Bas suit la route, d'ouest en est.
                int along = _route.Length == count ? System.Array.IndexOf(_route, _selected) : _selected;
                along = (along + step + count) % count;
                Select(_route.Length == count ? _route[along] : along);
            }

            Mouse mouse = Mouse.current;
            if (mouse == null) return;
            Vector2 p = mouse.position.ReadValue();
            if (p == _lastMouse && !mouse.leftButton.wasPressedThisFrame) return;
            _lastMouse = p;
            for (int i = 0; i < count; i++)
            {
                Slot slot = _slots[i];
                if (i == _selected) continue;
                if (RectTransformUtility.RectangleContainsScreenPoint(slot.Root, p, null) || RectTransformUtility.RectangleContainsScreenPoint(slot.Tag.rectTransform, p, null))
                {
                    Select(i);
                    break;
                }
            }
        }
    }
}
