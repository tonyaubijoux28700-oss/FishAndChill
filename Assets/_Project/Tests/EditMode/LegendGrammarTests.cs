using FishAndChill.Collection;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class LegendGrammarTests
    {
        [TestCase("La Guêpe de mer", "ferrée", "Elle", "la Guêpe de mer")]
        [TestCase("Le Naufrageur", "ferré", "Il", "le Naufrageur")]
        [TestCase("Long Vuong", "ferré", "Il", "Long Vuong")]
        public void Titles_AgreeWithTheirArticle(string title, string hooked, string he, string inside)
        {
            Assert.AreEqual(hooked, LegendGrammar.Agree(title, "ferré"));
            Assert.AreEqual(he, LegendGrammar.He(title));
            Assert.AreEqual(inside, LegendGrammar.Inside(title));
        }
    }
}
