using System.IO;
using System.Linq;
using System.Text;
using FishAndChill.Collection;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class PrehistoryTests
    {
        private const string Header = "# note\nId;Nom;Scientifique;Zone;Periode;Age;TailleMin;TailleMax;Morceaux;Genre;Gout;Milieu;Allure;Description\n";

        [Test]
        public void Table_ReadsTwentySpecies_TwoPerZone()
        {
            PrehistoricTable.Result table = PrehistoricTable.Parse(File.ReadAllText("Assets/_Project/Data/Prehistoire.csv", Encoding.UTF8));
            Assert.IsEmpty(table.Errors);
            Assert.AreEqual(29, table.Rows.Count);
            Assert.AreEqual(table.Rows.Count, table.Rows.Select(r => r.Id).Distinct().Count());
            Assert.IsTrue(table.Rows.GroupBy(r => r.Zone).All(g => g.Count() >= 2 && g.Count() <= UI.PrehistoryPage.PerZone));
            Assert.IsTrue(table.Rows.Any(r => r.Id == FossilHunt.FirstFossil && r.Zone == FossilHunt.FirstZone && r.Pieces == 1));
            Assert.IsFalse(table.Rows.Any(r => r.Description.Contains("œ")));
        }

        [Test]
        public void Table_ReportsBadLines_AndKeepsTheOthers()
        {
            PrehistoricTable.Result table = PrehistoricTable.Parse(Header
                + "a;A;A a;IleMahana;cretace;75;500;800;3;m;gros;mer;nage;Bon\n"
                + "b;B;B b;IleMahana;Hier;75;500;800;3;m;gros;mer;nage;Époque inconnue\n"
                + "c;C;C c;IleMahana;Crétacé;75;gros;800;3;m;Taille illisible\n"
                + "d;D;D d;IleMahana;Crétacé;75;900;800;3;f;Tailles inversées\n");
            Assert.AreEqual(1, table.Rows.Count);
            Assert.AreEqual(3, table.Errors.Count);
            Assert.AreEqual(GeologicTime.IndexOf("Crétacé"), GeologicTime.IndexOf(table.Rows[0].Period));
        }

        [Test]
        public void SizeText_InCentimetersThenMeters()
        {
            Assert.AreEqual("5 à 10 cm", PrehistoricTable.SizeText(5f, 10f));
            Assert.AreEqual("0,7 à 1,5 m", PrehistoricTable.SizeText(70f, 150f));
            Assert.AreEqual("5 à 8 m", PrehistoricTable.SizeText(500f, 800f));
        }

        [Test]
        public void Pieces_ThenRevival_OnlyOnceComplete()
        {
            var hunt = new FossilHunt();
            Assert.IsTrue(hunt.AddPiece("bete", 2, 3, 1));
            Assert.IsFalse(hunt.AddPiece("bete", 2, 3, 0));
            Assert.IsFalse(hunt.AddPiece("bete", 4, 3, 0));
            Assert.AreEqual(1, hunt.FoundPieces("bete", 3));
            Assert.IsTrue(hunt.HasPiece("bete", 2, 3));
            Assert.IsFalse(hunt.Revive("bete", 3));
            hunt.AddPiece("bete", 1, 3, 0);
            hunt.AddPiece("bete", 3, 3, 0);
            Assert.IsTrue(hunt.Revive("bete", 3));
            Assert.IsFalse(hunt.Revive("bete", 3));
            Assert.IsTrue(hunt.IsRevived("bete"));
        }

        [Test]
        public void FirstFossil_CountsAsItsOnlyPiece()
        {
            var hunt = new FossilHunt();
            hunt.Restore((int)FossilStep.Cleaned, 1, 2, new[] { FossilHunt.FirstFossil }, new[] { 0 });
            Assert.AreEqual(1, hunt.FoundPieces(FossilHunt.FirstFossil, 1));
            Assert.IsFalse(hunt.IsRevived(FossilHunt.FirstFossil));
        }

        [Test]
        public void Restore_BringsBackPiecesAndRevived()
        {
            var hunt = new FossilHunt();
            hunt.AddPiece("bete", 1, 2, 4);
            hunt.AddPiece("bete", 2, 2, 0);
            hunt.Revive("bete", 2);
            var loaded = new FossilHunt();
            loaded.Restore((int)hunt.Step, hunt.HammerDay, hunt.RockDay, hunt.Cleaned.Keys.ToList(), hunt.Cleaned.Values.ToList(), hunt.Revived);
            Assert.AreEqual(2, loaded.FoundPieces("bete", 2));
            Assert.IsTrue(loaded.IsRevived("bete"));
        }
    }
}
