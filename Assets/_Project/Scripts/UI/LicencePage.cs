using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Onglet « Licences » de l'inventaire (<see cref="InventoryHud"/>) : le carnet de cuir ouvert, deux chapitres par page,
    /// un tampon par zone. Licence pas encore achetée : un cercle en tirets avec son prix ; zone trop lointaine : un cadenas
    /// gris. À côté du tampon de Mahana, le voilier tel qu'il est aujourd'hui.
    /// </summary>
    public sealed class LicencePage
    {
        private static readonly Color Ink = new Color(0.29f, 0.21f, 0.14f);
        private static readonly Color Title = new Color(0.49f, 0.21f, 0.26f);
        private static readonly Color Pale = new Color(0.62f, 0.51f, 0.33f);
        private static readonly Vector2 BookSize = new Vector2(1600f, 616f);

        private const float StampSize = 144f;

        private readonly RectTransform _page;
        private readonly Text _header;
        private readonly List<Slot> _slots = new List<Slot>();
        private Image _boat;
        private Text _boatText;
        private bool _built;

        private sealed class Slot
        {
            public FishingZone Zone;
            public Image Stamp;
            public Image Empty;
            public Image Lock;
            public Text Price;
        }

        public LicencePage(RectTransform page)
        {
            _page = page;
            _header = UiFactory.Label(page, "Titre", 32, TextAnchor.MiddleLeft, new Color(1f, 0.85f, 0.32f));
            UiFactory.Bold(_header);
            UiFactory.Center(_header.rectTransform, new Vector2(-220f, 312f), new Vector2(1140f, 40f));
        }

        private void Build(VoyagePlan plan)
        {
            _built = true;
            Image book = UiFactory.Plain(_page, "Carnet", Color.white);
            book.sprite = plan.Book;
            UiFactory.Center(book.rectTransform, new Vector2(0f, -22f), BookSize);
            RectTransform root = book.rectTransform;
            int tilt = 0;
            for (int c = 1; c <= plan.Stages.Count; c++)
            {
                // Deux chapitres par page : 1 et 2 à gauche, 3 et 4 à droite.
                float left = c <= 2 ? -750f : 34f;
                float top = c % 2 == 1 ? 266f : -10f;
                VoyagePlan.Stage stage = plan.At(c);
                Text name = UiFactory.Label(root, "Chapitre", 30, TextAnchor.MiddleLeft, Title, shadow: false);
                name.text = $"Chapitre {c} : {stage.Name}";
                UiFactory.Center(name.rectTransform, new Vector2(left + 350f, top), new Vector2(700f, 38f));
                for (int i = 0; i < stage.Licences.Length; i++)
                {
                    var at = new Vector2(left + 118f + i * 240f, top - 102f);
                    var slot = new Slot { Zone = stage.Licences[i].Zone };
                    slot.Empty = UiFactory.Plain(root, "Emplacement", Color.white);
                    slot.Empty.sprite = plan.EmptyStamp;
                    UiFactory.Center(slot.Empty.rectTransform, at, Vector2.one * StampSize);
                    slot.Lock = UiFactory.Plain(root, "Cadenas", Color.white);
                    slot.Lock.sprite = plan.FarLock;
                    UiFactory.Center(slot.Lock.rectTransform, at, new Vector2(36f, 42f));
                    slot.Price = UiFactory.Label(root, "Prix", 24, TextAnchor.MiddleCenter, Pale, shadow: false);
                    slot.Price.text = $"{stage.Price}\npièces";
                    UiFactory.Center(slot.Price.rectTransform, at, new Vector2(120f, 60f));
                    slot.Stamp = UiFactory.Plain(root, "Tampon", Color.white);
                    slot.Stamp.sprite = stage.Licences[i].Stamp;
                    UiFactory.Center(slot.Stamp.rectTransform, at, Vector2.one * StampSize);
                    slot.Stamp.rectTransform.localRotation = Quaternion.Euler(0f, 0f, new[] { 7f, -5f, 3f, -8f, 6f, -4f, 9f, -6f, 4f, -7f }[tilt++ % 10]);
                    Text zone = UiFactory.Label(root, "Zone", 23, TextAnchor.MiddleCenter, Ink, shadow: false);
                    zone.text = slot.Zone != null ? slot.Zone.DisplayName : "?";
                    UiFactory.Center(zone.rectTransform, at + new Vector2(0f, -88f), new Vector2(240f, 30f));
                    _slots.Add(slot);
                }
            }

            _boat = UiFactory.Plain(root, "Voilier", Color.white);
            UiFactory.Center(_boat.rectTransform, new Vector2(-350f, 170f), new Vector2(112f, 240f));
            _boat.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -90f);
            _boatText = UiFactory.Label(root, "État du voilier", 23, TextAnchor.MiddleCenter, Ink, shadow: false);
            UiFactory.Center(_boatText.rectTransform, new Vector2(-350f, 76f), new Vector2(480f, 30f));
        }

        public void Refresh()
        {
            Voyage voyage = Voyage.Instance;
            if (voyage == null) return;
            if (!_built) Build(voyage.Plan);
            _header.text = $"Carnet de licences : {voyage.Book.Count} / {voyage.Plan.LicenceCount}";
            foreach (Slot slot in _slots)
            {
                bool owned = voyage.Licensed(slot.Zone);
                bool near = voyage.InReach(slot.Zone);
                slot.Stamp.enabled = owned;
                slot.Empty.enabled = !owned;
                slot.Price.enabled = !owned && near;
                slot.Lock.enabled = !owned && !near;
            }

            VoyagePlan.Stage stage = voyage.Plan.At(Mathf.Max(1, voyage.Chapter));
            _boat.sprite = stage.Boat;
            _boatText.text = $"Ton voilier, avec {stage.Repair}";
        }

        public string Help => "Les licences s'achètent au ponton   •   ";
    }
}
