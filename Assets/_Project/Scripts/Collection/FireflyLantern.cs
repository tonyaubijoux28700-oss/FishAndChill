using System;

namespace FishAndChill.Collection
{
    /// <summary>
    /// La lanterne à lucioles (logique pure, testée) : achetée vide au marchand, elle ne s'allume qu'une fois ses cinq
    /// lucioles attrapées. Ensuite elle éclaire le pêcheur toutes les nuits, pour toujours.
    /// </summary>
    public sealed class FireflyLantern
    {
        public const int Price = 100;
        public const int Needed = 5;

        public event Action Changed;

        /// <summary>A-t-on acheté la lanterne (vide ou pleine) ?</summary>
        public bool Owned { get; private set; }

        /// <summary>Lucioles déjà dedans.</summary>
        public int Fireflies { get; private set; }

        /// <summary>Les cinq lucioles y sont : elle éclaire.</summary>
        public bool Lit => Owned && Fireflies >= Needed;

        /// <summary>Il manque encore des lucioles.</summary>
        public bool Hunting => Owned && Fireflies < Needed;

        public bool Buy(Wallet wallet)
        {
            if (Owned || !wallet.TrySpend(Price)) return false;
            Owned = true;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Une luciole de plus ; faux sans lanterne, ou si elle est déjà pleine.</summary>
        public bool Catch()
        {
            if (!Hunting) return false;
            Fireflies++;
            Changed?.Invoke();
            return true;
        }

        public void Restore(bool owned, int fireflies)
        {
            Owned = owned;
            Fireflies = owned ? Math.Max(0, Math.Min(Needed, fireflies)) : 0;
            Changed?.Invoke();
        }
    }
}
