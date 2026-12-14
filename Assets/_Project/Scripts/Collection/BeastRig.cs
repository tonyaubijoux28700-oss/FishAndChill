using System;
using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Une bête en pièces animées, prête pour <see cref="BeastPainter"/> : les dessins des pièces sont rangés dans une seule
    /// planche. Créée par la génération (<c>Editor/BeastRigSetup</c>).
    /// </summary>
    public sealed class BeastRig : ScriptableObject
    {
        [SerializeField, Tooltip("La planche des pièces (lisible par le code, non compressée).")] private Texture2D _sheet;
        [SerializeField] private BeastPart[] _parts = new BeastPart[0];
        [SerializeField, Tooltip("Coin bas gauche de chaque pièce dans la planche.")] private Vector2Int[] _places = new Vector2Int[0];
        [SerializeField] private Vector2Int _size;
        [SerializeField, Tooltip("La place du dessin immobile (bords vides ôtés) dans le dessin entier.")] private RectInt _frame;
        [SerializeField] private BodyWave _wave;
        [SerializeField] private Color _ink;
        [SerializeField] private float _inkForce;
        [SerializeField, Tooltip("Le bébé, puis le jeune.")] private YoungShape[] _young = new YoungShape[0];

        public int PartCount => _parts.Length;

        /// <summary>Le milieu du dessin immobile, en part de l'image animée.</summary>
        public Vector2 Pivot(AgeStage stage) => stage != AgeStage.Adult
            ? Vector2.one * 0.5f
            : new Vector2((_frame.center.x + BeastPainter.Margin) / (_size.x + BeastPainter.Margin * 2f), (_frame.center.y + BeastPainter.Margin) / (_size.y + BeastPainter.Margin * 2f));

        /// <summary>Remplit la fiche (génération et tests).</summary>
        public void Configure(Texture2D sheet, BeastPart[] parts, Vector2Int[] places, Vector2Int size, RectInt frame, BodyWave wave, Color ink, float inkForce, YoungShape[] young)
        {
            _young = young;
            _sheet = sheet;
            _parts = parts;
            _places = places;
            _size = size;
            _frame = frame;
            _wave = wave;
            _ink = ink;
            _inkForce = inkForce;
        }

        /// <summary>Découpe la planche et prépare le dessinateur de la bête à cet âge.</summary>
        public IBeastPainter CreatePainter(AgeStage stage)
        {
            Color32[] sheet = _sheet.GetPixels32();
            int stride = _sheet.width;
            for (int i = 0; i < _parts.Length; i++)
            {
                RectInt area = _parts[i].Area;
                var pixels = new Color32[area.width * area.height];
                for (int y = 0; y < area.height; y++)
                    Array.Copy(sheet, (_places[i].y + y) * stride + _places[i].x, pixels, y * area.width, area.width);
                _parts[i].Pixels = pixels;
            }

            var adult = new BeastPainter(_parts, _size.x, _size.y, _wave, _ink, _inkForce);
            return stage == AgeStage.Adult ? adult : new YoungPainter(adult, _young[(int)stage], _frame);
        }
    }
}
