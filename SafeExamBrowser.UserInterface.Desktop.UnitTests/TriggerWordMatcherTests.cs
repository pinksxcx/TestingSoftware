using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SafeExamBrowser.UserInterface.Desktop.Utilities;

namespace SafeExamBrowser.UserInterface.Desktop.UnitTests
{
    [TestClass]
    public class TriggerWordMatcherTests
    {
        [TestMethod]
        public void UsesSavedWordImmediately()
        {
            var matcher = new TriggerWordMatcher("custom");

            Assert.AreEqual(0, Type(matcher, "devtools"));
            Assert.AreEqual(1, Type(matcher, "custom"));
        }

        [TestMethod]
        public void MatchesMixedCaseAfterUnrelatedLetters()
        {
            var matcher = new TriggerWordMatcher("  CuStOm  ");

            Assert.AreEqual(1, Type(matcher, "unrelatedCUSTOM"));
        }

        [TestMethod]
        public void RepeatedWordsToggleOncePerWord()
        {
            var matcher = new TriggerWordMatcher("letter");

            Assert.AreEqual(3, Type(matcher, "letterletterletter"));
        }

        [TestMethod]
        public void HeldKeyDoesNotCompleteDoubleLetter()
        {
            var matcher = new TriggerWordMatcher("letter");

            Type(matcher, "let");
            Assert.IsFalse(matcher.ProcessKey('T', true));
            Assert.AreEqual(0, Type(matcher, "er"));
            Assert.AreEqual(1, Type(matcher, "letter"));
        }

        [TestMethod]
        public void InterruptedWordDoesNotMatch()
        {
            var matcher = new TriggerWordMatcher("custom");

            Type(matcher, "cus");
            matcher.ProcessKey(32);

            Assert.AreEqual(0, Type(matcher, "tom"));
            Assert.AreEqual(1, Type(matcher, "custom"));
        }

        [TestMethod]
        public void ModifierKeysDoNotBreakWord()
        {
            var matcher = new TriggerWordMatcher("custom");

            Type(matcher, "cus");
            Assert.IsFalse(matcher.ProcessKey(160));

            Assert.AreEqual(1, Type(matcher, "tom"));
        }

        [TestMethod]
        public void UpdatingWordClearsPartialInput()
        {
            var matcher = new TriggerWordMatcher("custom");

            Type(matcher, "cus");
            matcher.UpdateTrigger("customer");

            Assert.AreEqual(0, Type(matcher, "tomer"));
            Assert.AreEqual(1, Type(matcher, "customer"));
        }

        [TestMethod]
        public void BackspaceCorrectsPartialWord()
        {
            var matcher = new TriggerWordMatcher("custom");

            Type(matcher, "cux");
            matcher.ProcessKey(8);

            Assert.AreEqual(1, Type(matcher, "stom"));
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("not-a-word")]
        public void InvalidSavedWordUsesDefault(string word)
        {
            var matcher = new TriggerWordMatcher(word);

            Assert.AreEqual(1, Type(matcher, "devtools"));
        }

        private static int Type(TriggerWordMatcher matcher, string text)
        {
            return text.Count(c => matcher.ProcessKey(char.ToUpperInvariant(c)));
        }
    }
}
