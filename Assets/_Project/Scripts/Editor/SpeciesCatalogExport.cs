using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using FishAndChill.Collection;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Catalogue des espèces (menu FishAndChill → Catalogue des espèces) : une page web autonome
    /// (<c>docs/catalogue-especes.html</c>, dessins intégrés) qui montre toutes les espèces du jeu zone par zone, avec leur
    /// dessin, leurs noms, leur rareté, leur taille, l'engin (canne ou épuisette), l'heure et la description. À relancer
    /// après un ajout d'espèce et une génération des poissons.
    /// </summary>
    public static class SpeciesCatalogExport
    {
        private const string OutputPath = "docs/catalogue-especes.html";

        /// <summary>Les zones dans l'ordre du jeu, puis la grotte de Chiyo.</summary>
        private static readonly string[] ZoneOrder = { "IleMahana", "LacAnnecy", "FleuveAmazone", "BaieJaponaise", "GrandeBarriere", "Maldives", "CoteDesSquelettes", "FjordsNorvege", "BaieHaLong", "GrotteHaLong", "Banquise" };

        private static readonly Dictionary<Rarity, string> RarityColors = new Dictionary<Rarity, string>
        {
            { Rarity.Common, "#8a9aa8" }, { Rarity.Uncommon, "#4caf6a" }, { Rarity.Rare, "#3d8be0" }, { Rarity.Epic, "#a45ce0" }, { Rarity.Legendary, "#e0a020" },
        };

        [MenuItem("FishAndChill/Catalogue des espèces")]
        public static void Export()
        {
            var html = new StringBuilder();
            html.Append("<!doctype html><html lang=\"fr\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">");
            html.Append("<title>Catalogue des espèces</title><style>");
            html.Append(":root{--bg:#f4efe2;--card:#fffaf0;--ink:#2b2118;--soft:#6b5a48;--line:#e2d6bf}");
            html.Append("@media (prefers-color-scheme: dark){:root{--bg:#14181f;--card:#1d232c;--ink:#ece6da;--soft:#a3a9b2;--line:#2c343f}}");
            html.Append("body{margin:0;background:var(--bg);color:var(--ink);font:15px/1.45 system-ui,sans-serif}main{max-width:1180px;margin:0 auto;padding:24px 16px}");
            html.Append("h1{margin:0 0 4px}nav{display:flex;flex-wrap:wrap;gap:8px;margin:12px 0 8px}nav a{color:var(--ink);background:var(--card);border:1px solid var(--line);border-radius:999px;padding:4px 12px;text-decoration:none;font-size:14px}");
            html.Append("h2{margin:32px 0 4px;padding-top:8px;border-top:2px solid var(--line)}h3{margin:16px 0 8px;color:var(--soft);font-size:15px;font-weight:600}.sub{color:var(--soft);margin:0 0 8px}");
            html.Append(".grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(250px,1fr));gap:12px}");
            html.Append(".card{background:var(--card);border:1px solid var(--line);border-radius:10px;padding:12px;display:flex;flex-direction:column;gap:6px}");
            html.Append(".art{height:110px;display:flex;align-items:center;justify-content:center;background:linear-gradient(#5b8fa6,#3f6f86);border-radius:8px}");
            html.Append(".art img{image-rendering:pixelated;max-width:92%;max-height:96px;transform:scale(1)}");
            html.Append(".name{font-weight:700;font-size:16px}.sci{font-style:italic;color:var(--soft);font-size:13px}.tags{display:flex;flex-wrap:wrap;gap:6px;font-size:12px}");
            html.Append(".tag{border:1px solid var(--line);border-radius:999px;padding:1px 8px;color:var(--soft)}.rar{color:#fff;border:none}.desc{font-size:13px;color:var(--soft)}");
            html.Append("</style></head><body><main><h1>Catalogue des espèces</h1>");

            var zones = new List<FishingZone>();
            foreach (string id in ZoneOrder)
            {
                var zone = AssetDatabase.LoadAssetAtPath<FishingZone>($"Assets/_Project/Data/Zones/{id}.asset");
                if (zone != null) zones.Add(zone);
            }

            int total = 0;
            foreach (FishingZone zone in zones) total += zone.Species.Count + zone.NetSpecies.Count;
            html.Append($"<p class=\"sub\">{total} espèces dans {zones.Count} zones (page générée depuis Unity).</p><nav>");
            foreach (FishingZone zone in zones) html.Append($"<a href=\"#{zone.Id}\">{Esc(zone.DisplayName)}</a>");
            html.Append("</nav>");

            foreach (FishingZone zone in zones)
            {
                html.Append($"<h2 id=\"{zone.Id}\">{Esc(zone.DisplayName)}</h2><p class=\"sub\">{Esc(zone.Region)}</p>");
                Section(html, "À la canne", zone.Species);
                Section(html, "À l'épuisette", zone.NetSpecies);
            }

            html.Append("</main></body></html>");
            File.WriteAllText(OutputPath, html.ToString(), new UTF8Encoding(false));
            Debug.Log($"[FishAndChill] Catalogue des espèces : {total} espèces → {Path.GetFullPath(OutputPath)}");
            EditorUtility.RevealInFinder(OutputPath);
        }

        private static void Section(StringBuilder html, string title, IReadOnlyList<FishingZone.SpeciesEntry> entries)
        {
            if (entries.Count == 0) return;
            html.Append($"<h3>{title} ({entries.Count})</h3><div class=\"grid\">");
            foreach (FishingZone.SpeciesEntry entry in entries)
            {
                FishSpecies s = entry.Species;
                if (s == null) continue;
                string color = RarityColors.TryGetValue(s.Rarity, out string c) ? c : "#888";
                string time = s.ActiveTime == ActiveTime.Night ? "La nuit" : s.ActiveTime == ActiveTime.Day ? "Le jour" : "Jour et nuit";
                html.Append("<div class=\"card\"><div class=\"art\">");
                string image = ImageData(s.Sprite);
                if (image != null) html.Append($"<img alt=\"{Esc(s.CommonName)}\" src=\"{image}\">");
                html.Append($"</div><div class=\"name\">{Esc(s.CommonName)}</div><div class=\"sci\">{Esc(s.ScientificName)}</div><div class=\"tags\">");
                html.Append($"<span class=\"tag rar\" style=\"background:{color}\">{Esc(s.Rarity.DisplayName())}</span>");
                html.Append($"<span class=\"tag\">{Esc(s.Kind.DisplayName())}</span>");
                html.Append($"<span class=\"tag\">{s.SizeRangeCm.x:0.#} à {s.SizeRangeCm.y:0.#} cm</span><span class=\"tag\">{time}</span></div>");
                html.Append($"<div class=\"desc\">{Esc(s.Description)}</div></div>");
            }

            html.Append("</div>");
        }

        /// <summary>Le dessin de l'espèce, intégré à la page (PNG en base 64), ou null.</summary>
        private static string ImageData(Sprite sprite)
        {
            if (sprite == null) return null;
            string path = AssetDatabase.GetAssetPath(sprite);
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
            return "data:image/png;base64," + System.Convert.ToBase64String(File.ReadAllBytes(path));
        }

        private static string Esc(string text) => WebUtility.HtmlEncode(text ?? string.Empty);
    }
}
