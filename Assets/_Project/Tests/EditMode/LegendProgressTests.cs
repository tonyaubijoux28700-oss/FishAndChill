using FishAndChill.Collection;
using FishAndChill.Fishing;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public sealed class LegendProgressTests
    {
        [Test]
        public void FoundFragments_GoInHand_UntilAllAreFound()
        {
            var progress = new LegendProgress();
            int changes = 0;
            progress.Changed += () => changes++;

            Assert.That(progress.AddFragment("ulua", 3), Is.EqualTo(1));
            Assert.That(progress.AddFragment("ulua", 3), Is.EqualTo(2));
            Assert.That(progress.AddFragment("ulua", 3), Is.EqualTo(3));
            Assert.That(progress.AddFragment("ulua", 3), Is.EqualTo(-1), "pas de quatrième fragment");
            Assert.That(progress.InHand("ulua"), Is.EqualTo(3));
            Assert.That(progress.State("ulua"), Is.EqualTo(LegendState.Collecting), "rien n'est posé");
            Assert.That(progress.CanFindMore("ulua", 3), Is.False);
            Assert.That(changes, Is.EqualTo(3));
        }

        [Test]
        public void LastAssembled_FollowsTheLatestCompletedArtifact()
        {
            var progress = new LegendProgress();
            Assert.That(progress.LastAssembled, Is.Null);

            progress.AddFragment("tuna", 1);
            progress.PlaceFragment("tuna", 1);
            Assert.That(progress.LastAssembled, Is.EqualTo("tuna"));

            progress.AddFragment("ulua", 2);
            progress.PlaceFragment("ulua", 2);
            Assert.That(progress.LastAssembled, Is.EqualTo("tuna"), "ulua n'est pas encore complet");
            progress.AddFragment("ulua", 2);
            progress.PlaceFragment("ulua", 2);
            Assert.That(progress.LastAssembled, Is.EqualTo("ulua"));

            progress.Reset("ulua");
            Assert.That(progress.LastAssembled, Is.Null);
            progress.RestoreLastAssembled("tuna");
            Assert.That(progress.LastAssembled, Is.EqualTo("tuna"));
        }

        [Test]
        public void LetSwim_OnlyBeatenLegends_OneAtATime()
        {
            var progress = new LegendProgress();
            progress.Restore("tuna", 4, 4, LegendState.Beaten);
            progress.Restore("ulua", 4, 4, LegendState.Beaten);
            progress.Restore("kraken", 4, 4, LegendState.Summoned);
            Assert.That(progress.LetSwim("kraken"), Is.False);
            Assert.That(progress.Swimming, Is.Null);
            Assert.That(progress.LetSwim("tuna"), Is.True);
            Assert.That(progress.LetSwim("tuna"), Is.False, "déjà dans le bassin");
            Assert.That(progress.LetSwim("ulua"), Is.True);
            Assert.That(progress.Swimming, Is.EqualTo("ulua"));
            progress.Reset("ulua");
            Assert.That(progress.Swimming, Is.Null);
        }

        [Test]
        public void Placing_GoesInOrder_AndTheLastCompletesTheArtifact()
        {
            var progress = new LegendProgress();
            Assert.That(progress.PlaceFragment("ulua", 2), Is.EqualTo(-1), "rien en poche");

            progress.AddFragment("ulua", 2);
            Assert.That(progress.PlaceFragment("ulua", 2), Is.EqualTo(0));
            Assert.That(progress.PlaceFragment("ulua", 2), Is.EqualTo(-1), "le deuxième n'est pas encore pêché");
            Assert.That(progress.State("ulua"), Is.EqualTo(LegendState.Collecting));

            progress.AddFragment("ulua", 2);
            Assert.That(progress.PlaceFragment("ulua", 2), Is.EqualTo(1));
            Assert.That(progress.State("ulua"), Is.EqualTo(LegendState.Complete));
            Assert.That(progress.InHand("ulua"), Is.EqualTo(0));
        }

        [Test]
        public void Summon_OnlyOnceComplete_ThenBeat()
        {
            var progress = new LegendProgress();
            Assert.That(progress.Summon("ulua"), Is.False);
            Assert.That(progress.Beat("ulua"), Is.False);

            progress.AddFragment("ulua", 1);
            Assert.That(progress.Summon("ulua"), Is.False, "trouvé mais pas posé");
            progress.PlaceFragment("ulua", 1);
            Assert.That(progress.Summon("ulua"), Is.True);
            Assert.That(progress.State("ulua"), Is.EqualTo(LegendState.Summoned));
            Assert.That(progress.Beat("ulua"), Is.True);
            Assert.That(progress.State("ulua"), Is.EqualTo(LegendState.Beaten));
        }

        [Test]
        public void Legends_AreIndependent_AndRestorable()
        {
            var progress = new LegendProgress();
            progress.AddFragment("ulua", 4);
            progress.Restore("brochet", 2, 5, LegendState.Collecting);

            Assert.That(progress.Fragments("ulua"), Is.EqualTo(1));
            Assert.That(progress.Fragments("brochet"), Is.EqualTo(2));
            Assert.That(progress.Placed("brochet"), Is.EqualTo(2), "jamais plus de posés que de pêchés");
            Assert.That(progress.Fragments("inconnu"), Is.EqualTo(0));
            Assert.That(progress.State("inconnu"), Is.EqualTo(LegendState.Collecting));
        }

        [Test]
        public void Drop_IsRare_AndStopsWhenAllAreFound()
        {
            Assert.That(FragmentRules.ChanceFor(-1f), Is.EqualTo(0f));

            var random = new System.Random(3);
            int drops = 0;
            for (int i = 0; i < 10000; i++)
            {
                if (FragmentRules.ShouldDrop(random, 0.03f, true)) drops++;
            }

            Assert.That(drops, Is.InRange(220, 380));
            Assert.That(FragmentRules.ShouldDrop(new System.Random(1), 1f, false), Is.False);
        }
    }
}
