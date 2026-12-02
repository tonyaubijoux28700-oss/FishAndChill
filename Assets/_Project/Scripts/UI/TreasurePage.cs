using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Onglet « Trésors » de l'inventaire (<see cref="InventoryHud"/>) : dix étiquettes, une par zone. Le trésor déterré
    /// y est en couleur, la carte trouvée y est en miniature, le trésor encore inconnu en silhouette. À droite, une grande
    /// étiquette détaille le choix (souris, ou Haut / Bas) : l'objet et sa note, ou la carte en grand pour aller creuser.
    /// </summary>
    public sealed class TreasurePage
    {
        private static readonly Color Ink = new Color(0.22f, 0.13f, 0.07f);
        private static readonly Color Soft = new Color(0.42f, 0.32f, 0.22f);
        private static readonly Color Title = new Color(0.62f, 0.22f, 0.12f);
        private static readonly Color Gold = new Color(0.86f, 0.62f, 0.12f);
        private static readonly Color Shadow = new Color(0.30f, 0.22f, 0.16f, 0.45f);

        private static readonly Vector2 SlotSize = new Vector2(214f, 236f);
        private static readonly Vector2 DetailCenter = new Vector2(615f, -4f);
        private static readonly Vector2 DetailSize = new Vector2(400f, 608f);

        private readonly PlayerProgress _progress;
        private readonly Text _header;
        private readonly List<Slot> _slots = new List<Slot>();
        private readonly Image _bigPicture;
        private readonly Text _name;
        private readonly Text _zone;
        private readonly Text _note;
        private int _selected;
        private Vector2 _lastMouse = new Vector2(float.NaN, float.NaN);

        private sealed class Slot
        {
            public string ZoneId;
            public RectTransform Root;
            public Image Card;
            public Image Picture;
            public Text Caption;
        }

        public TreasurePage(RectTransform page, UiSkin skin, Sprite paper, PlayerProgress progress)
        {
            _progress = progress;
            _header = UiFactory.Label(page, "Titre", 32, TextAnchor.MiddleLeft, new Color(1f, 0.85f, 0.32f));
            UiFactory.Bold(_header);
            UiFactory.Center(_header.rectTransform, new Vector2(-250f, 290f), new Vector2(1140f, 40f));

            int index = 0;
            foreach (string zone in TreasureLore.ZoneIds)
            {
                int col = index % 5, row = index / 5;
                var slot = new Slot { ZoneId = zone };
                slot.Card = UiFactory.Sliced(page, $"Trésor {index + 1}", paper, paper != null ? Color.white : new Color(0.92f, 0.86f, 0.70f));
                slot.Root = slot.Card.rectTransform;
                UiFactory.Center(slot.Root, new Vector2(-730f + col * 232f, 130f - row * 262f), SlotSize);
                slot.Picture = UiFactory.Plain(slot.Root, "Image", Color.white);
                slot.Picture.preserveAspect = true;
                UiFactory.Center(slot.Picture.rectTransform, new Vector2(0f, 22f), new Vector2(160f, 160f));
                slot.Caption = UiFactory.Label(slot.Root, "Légende", 20, TextAnchor.MiddleCenter, Ink, shadow: false);
                slot.Caption.horizontalOverflow = HorizontalWrapMode.Wrap;
                UiFactory.Center(slot.Caption.rectTransform, new Vector2(0f, -86f), new Vector2(196f, 50f));
                _slots.Add(slot);
                index++;
            }

            Image detail = UiFactory.Sliced(page, "Étiquette du trésor", paper, paper != null ? Color.white : new Color(0.92f, 0.86f, 0.70f));
            UiFactory.Center(detail.rectTransform, DetailCenter, DetailSize);
            _bigPicture = UiFactory.Plain(detail.rectTransform, "Grande image", Color.white);
            _bigPicture.preserveAspect = true;
            UiFactory.Center(_bigPicture.rectTransform, new Vector2(0f, 120f), new Vector2(352f, 280f));
            _name = UiFactory.Label(detail.rectTransform, "Nom", 30, TextAnchor.MiddleCenter, Title, shadow: false);
            UiFactory.Bold(_name);
            _name.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_name.rectTransform, new Vector2(0f, -54f), new Vector2(360f, 70f));
            _zone = UiFactory.Label(detail.rectTransform, "Zone", 22, TextAnchor.MiddleCenter, Soft, shadow: false);
            UiFactory.Center(_zone.rectTransform, new Vector2(0f, -100f), new Vector2(360f, 30f));
            _note = UiFactory.Label(detail.rectTransform, "Note", 22, TextAnchor.UpperCenter, Ink, shadow: false);
            _note.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_note.rectTransform, new Vector2(0f, -200f), new Vector2(350f, 170f));
        }

        public string Help => "Souris ou Haut / Bas : choisir un trésor   •   ";

        private static TreasureDig Dig => TreasureDig.Instance;

        public void Refresh()
        {
            if (_progress == null) return;
            TreasureHunt hunt = _progress.Treasures;
            _header.text = hunt.HasShovel
                ? $"Trésors du cartographe : {hunt.DugCount} / {TreasureLore.Count}"
                : "Trésors : va voir le cartographe, au ponton de Mahana";
            for (int i = 0; i < _slots.Count; i++)
            {
                Slot slot = _slots[i];
                TreasureState state = hunt.StateOf(slot.ZoneId);
                Sprite icon = Dig != null ? Dig.TreasureSprite(i) : null;
                switch (state)
                {
                    case TreasureState.Dug:
                        slot.Picture.sprite = icon;
                        slot.Picture.color = Color.white;
                        slot.Caption.text = TreasureLore.At(i).Name;
                        break;
                    case TreasureState.Mapped:
                        slot.Picture.sprite = Dig != null ? Dig.MapSprite(slot.ZoneId) : null;
                        slot.Picture.color = Color.white;
                        slot.Caption.text = "Carte trouvée !";
                        break;
                    default:
                        slot.Picture.sprite = icon;
                        slot.Picture.color = Shadow;   // silhouette
                        slot.Caption.text = "???";
                        break;
                }

                slot.Caption.color = state == TreasureState.Mapped ? Title : Ink;
            }

            Select(_selected);
        }

        private void Select(int index)
        {
            _selected = Mathf.Clamp(index, 0, _slots.Count - 1);
            for (int i = 0; i < _slots.Count; i++)
            {
                _slots[i].Root.localScale = Vector3.one * (i == _selected ? 1.06f : 1f);
            }

            Slot slot = _slots[_selected];
            TreasureLore.Treasure lore = TreasureLore.At(_selected);
            TreasureState state = _progress != null ? _progress.Treasures.StateOf(slot.ZoneId) : TreasureState.Missing;
            _zone.text = Dig != null ? Dig.ZoneName(slot.ZoneId) : slot.ZoneId;
            switch (state)
            {
                case TreasureState.Dug:
                    _bigPicture.sprite = Dig != null ? Dig.TreasureSprite(_selected) : null;
                    _bigPicture.color = Color.white;
                    UiFactory.Center(_bigPicture.rectTransform, new Vector2(0f, 120f), new Vector2(240f, 240f));
                    _name.text = lore.Name;
                    _note.text = lore.Note;
                    break;
                case TreasureState.Mapped:
                    _bigPicture.sprite = Dig != null ? Dig.MapSprite(slot.ZoneId) : null;
                    _bigPicture.color = Color.white;
                    UiFactory.Center(_bigPicture.rectTransform, new Vector2(0f, 120f), new Vector2(370f, 290f));
                    _name.text = "Carte au trésor";
                    _note.text = "Trouve l'endroit de la croix, puis creuse : Espace, dos à l'eau. Si la terre sonne creux, tu n'es plus très loin.";
                    break;
                default:
                    _bigPicture.sprite = Dig != null ? Dig.TreasureSprite(_selected) : null;
                    _bigPicture.color = Shadow;
                    UiFactory.Center(_bigPicture.rectTransform, new Vector2(0f, 120f), new Vector2(240f, 240f));
                    _name.text = "???";
                    _note.text = _progress != null && _progress.Treasures.HasShovel
                        ? "Pas encore de carte. Pêche dans cette zone : une bouteille finira par la rapporter."
                        : "Le cartographe, au ponton de Mahana, cherche quelqu'un pour retrouver ses trésors.";
                    break;
            }
        }

        public void HandleInput()
        {
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            int count = _slots.Count;
            int step = 0;
            if (k != null && (k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame)) step = -1;
            if (k != null && (k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame)) step = 1;
            if (g != null && g.dpad.up.wasPressedThisFrame) step = -1;
            if (g != null && g.dpad.down.wasPressedThisFrame) step = 1;
            if (step != 0) Select((_selected + step + count) % count);

            Mouse mouse = Mouse.current;
            if (mouse == null) return;
            Vector2 p = mouse.position.ReadValue();
            if (p == _lastMouse && !mouse.leftButton.wasPressedThisFrame) return;
            _lastMouse = p;
            for (int i = 0; i < count; i++)
            {
                if (i != _selected && RectTransformUtility.RectangleContainsScreenPoint(_slots[i].Root, p, null))
                {
                    Select(i);
                    break;
                }
            }
        }
    }
}
