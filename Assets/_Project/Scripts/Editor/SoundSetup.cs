using System.Linq;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using FishAndChill.Sound;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les sons : réglages d'import, banque <c>Data/Sons.asset</c> (volumes réglés ici) et chef d'orchestre dans la scène.
    /// Pour remplacer un son, garder son nom de fichier dans <c>Audio/</c> ; pour un volume, changer le chiffre ici.
    /// </summary>
    public static class SoundSetup
    {
        private const string Folder = "Assets/_Project/Audio/";
        private const string BankPath = "Assets/_Project/Data/Sons.asset";

        [MenuItem("FishAndChill/Prototype/Installer seulement les sons")]
        public static void InstallInOpenScene()
        {
            var controller = Object.FindAnyObjectByType<FishingController>();
            if (controller == null || EditorApplication.isPlaying)
            {
                Debug.LogWarning("Sons : ouvrir la scène du jeu, hors du mode Play.");
                return;
            }

            Install(controller.gameObject);
            EditorSceneManager.MarkSceneDirty(controller.gameObject.scene);
            EditorSceneManager.SaveScene(controller.gameObject.scene);
        }

        /// <summary>Pose le son sur l'objet de la partie (toutes les autres pièces sont déjà dans la scène).</summary>
        public static void Install(GameObject game)
        {
            SoundBank bank = BuildBank();
            var director = game.GetComponent<SoundDirector>();
            if (director == null) director = game.AddComponent<SoundDirector>();
            var so = new SerializedObject(director);
            so.FindProperty("_bank").objectReferenceValue = bank;
            so.FindProperty("_fishing").objectReferenceValue = Object.FindAnyObjectByType<FishingController>();
            so.FindProperty("_player").objectReferenceValue = Object.FindAnyObjectByType<PlayerMovement>();
            so.FindProperty("_progress").objectReferenceValue = Object.FindAnyObjectByType<PlayerProgress>();
            var map = Object.FindAnyObjectByType<WorldMap>();
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_weather").objectReferenceValue = Object.FindAnyObjectByType<WeatherSystem>();
            so.FindProperty("_cycle").objectReferenceValue = Object.FindAnyObjectByType<DayNightCycle>();
            so.FindProperty("_title").objectReferenceValue = Object.FindAnyObjectByType<TitleScreen>();
            so.FindProperty("_paving").objectReferenceValue = map == null ? null
                : map.GetComponentsInChildren<Tilemap>(true).FirstOrDefault(t => t.name == "Rendu - Pavés");
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static SoundBank BuildBank()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { Folder.TrimEnd('/') }))
            {
                SetImport(AssetDatabase.GUIDToAssetPath(guid));
            }

            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>(BankPath);
            if (bank == null)
            {
                bank = ScriptableObject.CreateInstance<SoundBank>();
                AssetDatabase.CreateAsset(bank, BankPath);
            }

            var flat = Vector2.one;
            var step = new Vector2(0.92f, 1.08f);
            SoundCue[] cues =
            {
                new SoundCue(SoundId.Splash, 0.7f, new Vector2(0.95f, 1.1f), Clip("Peche/Plouf")),
                new SoundCue(SoundId.Nibble, 0.35f, new Vector2(1.25f, 1.45f), Clip("Peche/Bulle")),
                new SoundCue(SoundId.Bite, 0.8f, new Vector2(0.95f, 1f), Clip("Peche/Bulle")),
                new SoundCue(SoundId.QteHit, 0.5f, new Vector2(0.98f, 1.04f), Clip("Interface/Touche1"), Clip("Interface/Touche2")),
                new SoundCue(SoundId.QteMiss, 0.3f, flat, Clip("Interface/Erreur")),
                new SoundCue(SoundId.Catch, 0.8f, flat, Clip("Peche/Prise")),
                new SoundCue(SoundId.RareCatch, 0.65f, flat, Clip("Peche/PriseRare")),
                new SoundCue(SoundId.Fail, 0.5f, flat, Clip("Peche/Rate")),
                new SoundCue(SoundId.Coins, 0.7f, step, Clip("Objets/Pieces1"), Clip("Objets/Pieces2")),
                new SoundCue(SoundId.DoorOpen, 0.28f, step, Clip("Objets/PorteOuvre1"), Clip("Objets/PorteOuvre2")),
                new SoundCue(SoundId.DoorClose, 0.22f, step, Clip("Objets/PorteFerme1"), Clip("Objets/PorteFerme2")),
                new SoundCue(SoundId.MenuOpen, 0.35f, flat, Clip("Interface/Ouvrir")),
                new SoundCue(SoundId.MenuClose, 0.2f, flat, Clip("Interface/Fermer")),
                new SoundCue(SoundId.MenuMove, 0.3f, flat, Clip("Interface/Choisir")),
                new SoundCue(SoundId.MenuConfirm, 0.35f, flat, Clip("Interface/Valider")),
                new SoundCue(SoundId.StepSand, 0.16f, step, Clips("Pas/Doux", 4)),
                new SoundCue(SoundId.StepGrass, 0.16f, new Vector2(1.05f, 1.2f), Clips("Pas/Doux", 4)),
                new SoundCue(SoundId.StepSnow, 0.2f, new Vector2(0.75f, 0.85f), Clips("Pas/Doux", 4)),
                new SoundCue(SoundId.StepStone, 0.11f, step, Clips("Pas/Net", 6)),
                new SoundCue(SoundId.StepWood, 0.13f, new Vector2(0.75f, 0.85f), Clips("Pas/Net", 6)),
                new SoundCue(SoundId.NetDip, 0.45f, new Vector2(0.9f, 1.1f), Clips("Objets/Epuisette", 2)),
                new SoundCue(SoundId.NetBag, 0.5f, new Vector2(0.95f, 1.08f), Clips("Objets/Sac", 2)),
                new SoundCue(SoundId.PackOpen, 0.6f, new Vector2(0.95f, 1.05f), Clips("Objets/PaquetOuvre", 2)),
                new SoundCue(SoundId.CardDeal, 0.5f, new Vector2(0.95f, 1.05f), Clip("Objets/CartePose")),
                new SoundCue(SoundId.CardFlip, 0.5f, new Vector2(0.9f, 1.1f), Clips("Objets/CarteRetourne", 3)),
                new SoundCue(SoundId.Speech, 1f, new Vector2(0.94f, 1.07f), Clips("Voix/Syllabe", 18)),
                new SoundCue(SoundId.FossilHammer, 0.5f, new Vector2(0.94f, 1.06f), Clips("Fossile/Marteau", 6)),
                new SoundCue(SoundId.FossilBrush, 0.45f, new Vector2(0.92f, 1.1f), Clips("Fossile/Pinceau", 3)),
                new SoundCue(SoundId.FossilCrack, 0.45f, new Vector2(0.95f, 1.05f), Clips("Fossile/Fissure", 2)),
                new SoundCue(SoundId.Thunder, 0.6f, new Vector2(0.85f, 1.05f), Clip("Ambiance/Tonnerre")),
                new SoundCue(SoundId.SailFlap, 1f, new Vector2(0.92f, 1.05f), Clips("Voyage/Toile", 3)),
                new SoundCue(SoundId.BoatDock, 0.9f, new Vector2(0.95f, 1.05f), Clip("Voyage/Ponton")),
                new SoundCue(SoundId.HullCreak, 0.8f, new Vector2(0.9f, 1.05f), Clips("Voyage/Bois", 3)),
            };

            // Zone, vagues, grillons, musique (la seule pour l'instant est une musique de plage : zones chaudes seulement),
            // vent (zones froides et arides), oiseaux le jour (lacs, fleuve, côtes boisées).
            ZoneAmbience[] zones =
            {
                new ZoneAmbience("IleMahana", 1f, 0.8f, true, 0f, 0.25f),
                new ZoneAmbience("LacAnnecy", 0.35f, 0.8f, false, 0f, 0.8f),
                new ZoneAmbience("FleuveAmazone", 0.25f, 1f, false, 0f, 1f),
                new ZoneAmbience("BaieJaponaise", 0.9f, 0.6f, false, 0.1f, 0.3f),
                new ZoneAmbience("GrandeBarriere", 1f, 0.5f, true),
                new ZoneAmbience("Maldives", 1f, 0.6f, true),
                new ZoneAmbience("CoteDesSquelettes", 1f, 0.3f, false, 0.8f, 0f),
                new ZoneAmbience("FjordsNorvege", 0.6f, 0.2f, false, 0.6f, 0.15f),
                new ZoneAmbience("BaieHaLong", 0.5f, 0.9f, false, 0f, 0.4f),
                new ZoneAmbience("Banquise", 0.5f, 0f, false, 1f, 0f),
                new ZoneAmbience("GrotteHaLong", 0.3f, 0f, false),
            };

            // Les voix : nom du bandeau, hauteur (1 = la voix d'homme enregistrée), secondes entre deux syllabes, volume.
            VillagerVoice[] voices =
            {
                new VillagerVoice("Tavita", 0.98f, 0.13f),
                new VillagerVoice("Hinano", 1.6f, 0.11f),
                new VillagerVoice("Manu", 2f, 0.095f),
                new VillagerVoice("Mamie Rose", 1.42f, 0.14f),
                new VillagerVoice("Le conservateur", 1.12f, 0.13f),
                new VillagerVoice("Le cartographe", 0.92f, 0.125f),
                new VillagerVoice("Chiyo", 1.36f, 0.15f),
                new VillagerVoice("Josette", 1.5f, 0.11f),
                new VillagerVoice("Camille", 1.68f, 0.105f),
                new VillagerVoice("Émile", 0.95f, 0.135f),
                new VillagerVoice("Anik", 1.33f, 0.14f),
                new VillagerVoice("Siku", 1.18f, 0.11f),
                new VillagerVoice("Nuka", 1.95f, 0.095f),
                new VillagerVoice("Mai", 1.55f, 0.105f),
                new VillagerVoice("Bao", 0.9f, 0.15f),
                new VillagerVoice("Nam", 1.88f, 0.095f),
                new VillagerVoice("Linh", 2.12f, 0.1f),
                new VillagerVoice("Iara", 1.64f, 0.11f),
                new VillagerVoice("Seu Raimundo", 0.94f, 0.14f),
                new VillagerVoice("Cauã", 2.05f, 0.09f),
                new VillagerVoice("Ingrid", 1.38f, 0.125f),
                new VillagerVoice("Sander", 1.92f, 0.1f),
                new VillagerVoice("Halvor", 1.02f, 0.14f),
                new VillagerVoice("Naar", 0.76f, 0.17f, 0.7f),
                new VillagerVoice("Aïcha", 1.62f, 0.105f),
                new VillagerVoice("Ibrahim", 0.88f, 0.14f),
                new VillagerVoice("Yassir", 1.34f, 0.1f),
                new VillagerVoice("Tilly", 1.66f, 0.1f),
                new VillagerVoice("Lachlan", 1.14f, 0.105f),
                new VillagerVoice("Barnaby", 0.97f, 0.135f),
                new VillagerVoice("Hana", 1.72f, 0.11f),
                new VillagerVoice("Genzo", 0.86f, 0.15f),
                new VillagerVoice("Fumiko", 1.45f, 0.125f),
                new VillagerVoice(LabBuilding.ScientistName, 1.56f, 0.1f),
                new VillagerVoice(Talk.Merchant, 1.05f, 0.11f),
                new VillagerVoice(Talk.PetSeller, 1.22f, 0.105f),
                new VillagerVoice(Talk.Dressmaker, 1.34f, 0.095f),
                new VillagerVoice(Talk.CardSeller, 1.74f, 0.1f),
            };

            var so = new SerializedObject(bank);
            WriteVoices(so.FindProperty("_voices"), voices);
            WriteCues(so.FindProperty("_cues"), cues);
            WriteZones(so.FindProperty("_zones"), zones);
            so.FindProperty("_reel").objectReferenceValue = Clip("Peche/Moulinet");
            so.FindProperty("_reelVolume").floatValue = 0.9f;
            SetClips(so.FindProperty("_waves"), Clips("Ambiance/Vague", 4));
            so.FindProperty("_wavesVolume").floatValue = 0.5f;
            so.FindProperty("_rain").objectReferenceValue = Clip("Ambiance/Pluie");
            so.FindProperty("_rainVolume").floatValue = 0.22f;
            so.FindProperty("_crickets").objectReferenceValue = Clip("Ambiance/Grillons");
            so.FindProperty("_cricketsVolume").floatValue = 0.9f;
            so.FindProperty("_wind").objectReferenceValue = Clip("Ambiance/Vent");
            so.FindProperty("_windVolume").floatValue = 0.35f;
            so.FindProperty("_birds").objectReferenceValue = Clip("Ambiance/Oiseaux");
            so.FindProperty("_birdsVolume").floatValue = 0.3f;
            so.FindProperty("_cave").objectReferenceValue = Clip("Ambiance/Grotte");
            so.FindProperty("_caveVolume").floatValue = 0.55f;
            SetClips(so.FindProperty("_bubbles"), Clips("Ambiance/Bulles", 2));
            so.FindProperty("_bubblesVolume").floatValue = 0.25f;
            so.FindProperty("_hull").objectReferenceValue = Clip("Voyage/Etrave");
            so.FindProperty("_hullVolume").floatValue = 0.35f;
            so.FindProperty("_music").objectReferenceValue = Clip("Musique/Plage");
            so.FindProperty("_musicVolume").floatValue = 0.6f;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(bank);
            AssetDatabase.SaveAssetIfDirty(bank);
            return bank;
        }

        private static void WriteCues(SerializedProperty list, SoundCue[] cues)
        {
            list.arraySize = cues.Length;
            for (int i = 0; i < cues.Length; i++)
            {
                SerializedProperty item = list.GetArrayElementAtIndex(i);
                item.FindPropertyRelative("_id").intValue = (int)cues[i].Id;
                item.FindPropertyRelative("_volume").floatValue = cues[i].Volume;
                item.FindPropertyRelative("_pitch").vector2Value = cues[i].Pitch;
                SetClips(item.FindPropertyRelative("_clips"), cues[i].Clips);
            }
        }

        private static void WriteZones(SerializedProperty list, ZoneAmbience[] zones)
        {
            list.arraySize = zones.Length;
            for (int i = 0; i < zones.Length; i++)
            {
                SerializedProperty item = list.GetArrayElementAtIndex(i);
                item.FindPropertyRelative("_zoneId").stringValue = zones[i].ZoneId;
                item.FindPropertyRelative("_waves").floatValue = zones[i].Waves;
                item.FindPropertyRelative("_crickets").floatValue = zones[i].Crickets;
                item.FindPropertyRelative("_music").boolValue = zones[i].Music;
                item.FindPropertyRelative("_wind").floatValue = zones[i].Wind;
                item.FindPropertyRelative("_birds").floatValue = zones[i].Birds;
            }
        }

        private static void WriteVoices(SerializedProperty list, VillagerVoice[] voices)
        {
            list.arraySize = voices.Length;
            for (int i = 0; i < voices.Length; i++)
            {
                SerializedProperty item = list.GetArrayElementAtIndex(i);
                item.FindPropertyRelative("_speaker").stringValue = voices[i].Speaker;
                item.FindPropertyRelative("_pitch").floatValue = voices[i].Pitch;
                item.FindPropertyRelative("_gap").floatValue = voices[i].Gap;
                item.FindPropertyRelative("_volume").floatValue = voices[i].Volume;
            }
        }

        private static void SetClips(SerializedProperty list, AudioClip[] clips)
        {
            list.arraySize = clips.Length;
            for (int i = 0; i < clips.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = clips[i];
        }

        private static AudioClip[] Clips(string name, int count) => Enumerable.Range(1, count).Select(i => Clip(name + i)).ToArray();

        /// <summary>Le son de ce nom, quel que soit son format (.wav, .ogg, .flac, .mp3).</summary>
        private static AudioClip Clip(string name)
        {
            foreach (string extension in new[] { ".wav", ".ogg", ".flac", ".mp3" })
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Folder + name + extension);
                if (clip != null) return clip;
            }

            Debug.LogError($"Son introuvable : {Folder}{name}");
            return null;
        }

        /// <summary>Longs sons lus au fil de l'eau, bruitages gardés prêts en mémoire.</summary>
        private static void SetImport(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as AudioImporter;
            if (importer == null) return;
            bool music = path.Contains("/Musique/");
            bool loop = path.Contains("/Pluie") || path.Contains("/Grillons") || path.Contains("/Vent") || path.Contains("/Oiseaux") || path.Contains("/Grotte") || path.Contains("/Bulles");
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            AudioClipLoadType load = music ? AudioClipLoadType.Streaming : loop ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            if (settings.loadType == load && settings.compressionFormat == AudioCompressionFormat.Vorbis && Mathf.Approximately(settings.quality, 0.7f)) return;
            settings.loadType = load;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.7f;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }
    }
}
