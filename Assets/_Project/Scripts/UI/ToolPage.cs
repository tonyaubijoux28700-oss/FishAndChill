using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Onglet « Outils » de l'inventaire (<see cref="InventoryHud"/>) : le mur à outils, planches de bois et crochets
    /// forgés, où pendent l'épuisette de Chiyo, la pelle du cartographe, le marteau et le pinceau de fouille, la lanterne à lucioles. Un outil
    /// pas encore reçu n'est qu'une silhouette peinte sur le mur. À droite, une fiche sur parchemin détaille l'outil
    /// choisi (souris, ou Haut / Bas) : qui l'a donné, à quoi il sert, et ce qu'on en a tiré.
    /// </summary>
    public sealed class ToolPage
    {
        /// <summary>Les outils, dans l'ordre des crochets du mur.</summary>
        public enum Tool { Net, Shovel, Hammer, Brush, Lantern }

        public const int ToolCount = 5;

        private static readonly Color Ink = new Color(0.22f, 0.13f, 0.07f);
        private static readonly Color Soft = new Color(0.42f, 0.32f, 0.22f);
        private static readonly Color Title = new Color(0.62f, 0.22f, 0.12f);
        private static readonly Color Shadow = new Color(0.30f, 0.22f, 0.16f, 0.45f);
        private static readonly Color FrameTint = new Color(0.78f, 0.56f, 0.24f);

        private const float Pixel = 4f;
        private static readonly Vector2 BoardCenter = new Vector2(-262f, -30f);
        private static readonly Vector2 NoteCenter = new Vector2(584f, -18f);
        private static readonly Vector2 NoteSize = new Vector2(466f, 540f);

        private readonly PlayerProgress _progress;
        private readonly FishingController _fishing;
        private readonly Text _header;
        private readonly Image _rim;
        private readonly Slot[] _slots = new Slot[ToolCount];
        private readonly Image _bigPicture;
        private readonly Text _name;
        private readonly Text _giver;
        private readonly Text _note;
        private readonly Text _count;
        private int _selected;
        private Vector2 _lastMouse = new Vector2(float.NaN, float.NaN);
        private FishIndex _index;

        private sealed class Slot
        {
            public Image Shape;
            public Image Picture;
            public RectTransform Area;
        }

        /// <param name="board">Le mur (planches, cadre, crochets).</param>
        /// <param name="tools">Le dessin de chaque outil, dans l'ordre de <see cref="Tool"/>.</param>
        /// <param name="shapes">Sa silhouette peinte, même ordre.</param>
        /// <param name="slots">Le centre de chaque crochet sur le mur, en pixels du dessin depuis le haut à gauche.</param>
        public ToolPage(RectTransform page, UiSkin skin, Sprite paper, Sprite rim, Sprite board, Sprite[] tools, Sprite[] shapes, Vector2[] slots,
            PlayerProgress progress, FishingController fishing)
        {
            _progress = progress;
            _fishing = fishing;
            _header = UiFactory.Label(page, "Titre", 32, TextAnchor.MiddleLeft, new Color(1f, 0.85f, 0.32f));
            UiFactory.Bold(_header);
            UiFactory.Center(_header.rectTransform, new Vector2(-250f, 296f), new Vector2(1140f, 40f));

            // Le mur, dans un cadre doré comme la carte des trésors.
            Vector2 boardSize = board != null ? new Vector2(board.rect.width, board.rect.height) * Pixel : new Vector2(1024f, 600f);
            Image frame = UiFactory.Sliced(page, "Cadre du mur", skin != null ? skin.Slot : null, FrameTint);
            UiFactory.Center(frame.rectTransform, BoardCenter, boardSize + new Vector2(20f, 20f));
            Image wall = UiFactory.Plain(page, "Mur à outils", Color.white);
            wall.sprite = board;
            UiFactory.Center(wall.rectTransform, BoardCenter, boardSize);

            _rim = UiFactory.Sliced(wall.rectTransform, "Outil choisi", rim, rim != null ? Color.white : new Color(1f, 0.85f, 0.32f, 0.5f));
            for (int i = 0; i < ToolCount; i++)
            {
                Sprite tool = tools != null && i < tools.Length ? tools[i] : null;
                Vector2 toolSize = tool != null ? new Vector2(tool.rect.width, tool.rect.height) * Pixel : new Vector2(256f, 512f);
                Vector2 at = slots != null && i < slots.Length
                    ? new Vector2(slots[i].x * Pixel - boardSize.x * 0.5f, boardSize.y * 0.5f - slots[i].y * Pixel)
                    : new Vector2((i - 2f) * 190f, 0f);
                var slot = new Slot();
                slot.Shape = UiFactory.Plain(wall.rectTransform, $"Silhouette {i + 1}", Color.white);
                slot.Shape.sprite = shapes != null && i < shapes.Length ? shapes[i] : null;
                UiFactory.Center(slot.Shape.rectTransform, at, toolSize);
                slot.Picture = UiFactory.Plain(wall.rectTransform, $"Outil {i + 1}", Color.white);
                slot.Picture.sprite = tool;
                UiFactory.Center(slot.Picture.rectTransform, at, toolSize);
                // Pivot sur le crochet : l'outil choisi s'y balance.
                float hook = 4f / 128f;
                slot.Picture.rectTransform.pivot = new Vector2(0.5f, 1f - hook);
                slot.Picture.rectTransform.anchoredPosition = at + new Vector2(0f, toolSize.y * (0.5f - hook));
                // Zone cliquable : le crochet et ce qui pend dessous, plus étroite que le dessin (les outils sont fins).
                var area = new GameObject($"Zone {i + 1}", typeof(RectTransform));
                slot.Area = area.GetComponent<RectTransform>();
                slot.Area.SetParent(wall.rectTransform, false);
                UiFactory.Center(slot.Area, at, new Vector2(176f, toolSize.y - 24f));
                _slots[i] = slot;
            }

            // La fiche : parchemin un peu de travers.
            Image note = UiFactory.Sliced(page, "Fiche de l'outil", paper, paper != null ? Color.white : new Color(0.92f, 0.86f, 0.70f));
            UiFactory.Center(note.rectTransform, NoteCenter, NoteSize);
            note.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -1.2f);
            RectTransform n = note.rectTransform;
            _bigPicture = UiFactory.Plain(n, "Grande image", Color.white);
            _bigPicture.preserveAspect = true;
            UiFactory.Center(_bigPicture.rectTransform, new Vector2(0f, 128f), new Vector2(128f, 256f));
            _name = UiFactory.Label(n, "Nom", 32, TextAnchor.MiddleCenter, Title, shadow: false);
            UiFactory.Bold(_name);
            UiFactory.Center(_name.rectTransform, new Vector2(0f, -30f), new Vector2(420f, 40f));
            _giver = UiFactory.Label(n, "Donné par", 22, TextAnchor.MiddleCenter, Soft, shadow: false);
            _giver.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_giver.rectTransform, new Vector2(0f, -66f), new Vector2(420f, 30f));
            _note = UiFactory.Label(n, "Note", 23, TextAnchor.UpperCenter, Ink, shadow: false);
            _note.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_note.rectTransform, new Vector2(0f, -150f), new Vector2(410f, 124f));
            _count = UiFactory.Label(n, "Compteur", 24, TextAnchor.MiddleCenter, Title, shadow: false);
            UiFactory.Bold(_count);
            UiFactory.Center(_count.rectTransform, new Vector2(0f, -236f), new Vector2(420f, 32f));
        }

        public string Help => "Souris ou Haut / Bas : choisir un outil   •   ";

        /// <summary>A-t-on reçu cet outil ?</summary>
        public bool Owns(Tool tool)
        {
            if (_progress == null) return false;
            switch (tool)
            {
                case Tool.Net: return _progress.HasNet;
                case Tool.Shovel: return _progress.Treasures.HasShovel;
                case Tool.Hammer: return _progress.Fossils.HasHammer;
                case Tool.Lantern: return _progress.Lantern.Owned;
                default: return _progress.Fossils.HasBrush;
            }
        }

        public void Refresh()
        {
            int owned = 0;
            for (int i = 0; i < ToolCount; i++)
            {
                bool has = Owns((Tool)i);
                if (has) owned++;
                _slots[i].Picture.gameObject.SetActive(has && _slots[i].Picture.sprite != null);
                _slots[i].Shape.gameObject.SetActive(!has && _slots[i].Shape.sprite != null);
            }

            _header.text = $"Mes outils : {owned} / {ToolCount}";
            Select(_selected);
        }

        private void Select(int index)
        {
            _selected = Mathf.Clamp(index, 0, ToolCount - 1);
            Slot slot = _slots[_selected];
            RectTransform at = slot.Area;
            UiFactory.Center(_rim.rectTransform, at.anchoredPosition + new Vector2(0f, 6f), new Vector2(186f, slot.Picture.rectTransform.sizeDelta.y + 8f));
            _rim.transform.SetAsFirstSibling();

            var tool = (Tool)_selected;
            bool has = Owns(tool);
            _bigPicture.sprite = slot.Picture.sprite;
            _bigPicture.color = has ? Color.white : Shadow;
            _bigPicture.enabled = _bigPicture.sprite != null;
            string dig = KeyNames.Of(Key.E, "E");
            switch (tool)
            {
                case Tool.Net:
                    _name.text = has ? "L'épuisette de Chiyo" : "???";
                    _giver.text = has ? "Offerte par Chiyo, à Izu" : string.Empty;
                    _note.text = has
                        ? "Là où des bulles remontent du fond, Espace sort l'épuisette : crabes, crevettes, coquillages et autres bestioles du bord de l'eau."
                        : "Une vieille pêcheuse vit dans la baie d'Izu. Elle a peut-être un filet à prêter.";
                    _count.text = has ? NetCount() : string.Empty;
                    break;
                case Tool.Shovel:
                    _name.text = has ? "La pelle du cartographe" : "???";
                    _giver.text = has ? "Offerte par le cartographe" : string.Empty;
                    _note.text = has
                        ? $"Sur la croix rouge d'une carte au trésor, {dig} pour creuser. Les cartes arrivent dans les bouteilles à la mer."
                        : "Le cartographe, au ponton de Mahana, cherche quelqu'un pour retrouver ses trésors.";
                    _count.text = has ? $"Trésors déterrés : {_progress.Treasures.DugCount} / {TreasureLore.Count}" : string.Empty;
                    break;
                case Tool.Hammer:
                    _name.text = has ? "Le marteau de Marco" : "???";
                    _giver.text = has ? "Trouvé dans son vieux coffre" : string.Empty;
                    _note.text = !has ? "La maison du vieux Marco cache peut-être encore quelques affaires."
                        : _progress.Fossils.Step >= FossilStep.Stone ? "Il casse la roche qui enferme les fossiles. Attention : il fend ceux qui affleurent."
                        : "Un long pic d'acier, deux lettres sur le manche : « M. R. ». À quoi lui servait-il ?";
                    _count.text = FossilCount();
                    break;
                case Tool.Lantern:
                    bool lit = has && _progress.Lantern.Lit;
                    _name.text = has ? "La lanterne à lucioles" : "???";
                    _giver.text = has ? "Achetée à la boutique de Mahana" : string.Empty;
                    _note.text = lit ? "Dès la tombée du jour, elle s'allume toute seule et t'éclaire où que tu ailles."
                        : has ? "Il lui manque des lucioles pour s'allumer. La nuit, approche-toi des lucioles par petits pas, puis Espace quand elles brillent."
                        : "La nuit, on n'y voit pas grand-chose. Le marchand de Mahana a peut-être de quoi t'éclairer.";
                    _count.text = has && !lit ? $"Lucioles : {_progress.Lantern.Fireflies} / {FireflyLantern.Needed}" : string.Empty;
                    break;
                default:
                    _name.text = has ? "Le pinceau de fouille" : "???";
                    _giver.text = has ? "Offert par la Dr Hina Teva" : string.Empty;
                    _note.text = has
                        ? "Il enlève la poussière et les gravats sans abîmer le fossile. Frotte doucement."
                        : "Un large pinceau, pour dégager doucement ce que la roche cache. Personne ne te l'a encore confié.";
                    _count.text = has ? FossilCount() : string.Empty;
                    break;
            }
        }

        private string FossilCount() => _progress != null && _progress.Fossils.Cleaned.Count > 0 ? $"Fossiles dégagés : {_progress.Fossils.Cleaned.Count}" : string.Empty;

        /// <summary>« Bestioles ramassées : n / m » : les espèces de l'épuisette de toutes les zones, grotte comprise.</summary>
        private string NetCount()
        {
            if (_index == null) _index = Object.FindAnyObjectByType<FishIndex>();
            if (_index == null || _fishing == null || _fishing.CatchLog == null) return string.Empty;
            var seen = new HashSet<string>();
            int found = 0;
            foreach (FishingZone zone in _index.ZonesAndCave)
            {
                if (zone == null) continue;
                foreach (FishingZone.SpeciesEntry entry in zone.NetSpecies)
                {
                    if (entry.Species == null || !seen.Add(entry.Species.Id)) continue;
                    if (_fishing.CatchLog.IsDiscovered(entry.Species.Id)) found++;
                }
            }

            return seen.Count > 0 ? $"Bestioles ramassées : {found} / {seen.Count}" : string.Empty;
        }

        /// <summary>L'outil choisi se balance doucement sur son crochet ; le liseré respire.</summary>
        private void Animate()
        {
            float t = Time.unscaledTime;
            for (int i = 0; i < ToolCount; i++)
            {
                float swing = i == _selected ? Mathf.Sin(t * 2.2f) * 1.5f : 0f;
                _slots[i].Picture.rectTransform.localRotation = Quaternion.Euler(0f, 0f, swing);
            }

            float breath = 0.5f + 0.5f * Mathf.Sin(t * 3f);
            _rim.color = new Color(1f, 1f, 1f, 0.6f + 0.4f * breath);
        }

        public void HandleInput()
        {
            Animate();
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            int step = 0;
            if (k != null && (k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame)) step = -1;
            if (k != null && (k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame)) step = 1;
            if (g != null && g.dpad.up.wasPressedThisFrame) step = -1;
            if (g != null && g.dpad.down.wasPressedThisFrame) step = 1;
            if (step != 0) Select((_selected + step + ToolCount) % ToolCount);

            Mouse mouse = Mouse.current;
            if (mouse == null) return;
            Vector2 p = mouse.position.ReadValue();
            if (p == _lastMouse && !mouse.leftButton.wasPressedThisFrame) return;
            _lastMouse = p;
            for (int i = 0; i < ToolCount; i++)
            {
                if (i != _selected && RectTransformUtility.RectangleContainsScreenPoint(_slots[i].Area, p, null))
                {
                    Select(i);
                    break;
                }
            }
        }
    }
}
