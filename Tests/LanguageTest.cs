using NUnit.Framework;
using OpenQA.Selenium;
using MagnoliaTest.Pages;
using MagnoliaTest.Utilities;
using System;

namespace MagnoliaTest.Tests
{
    [TestFixture, Order(3), NonParallelizable]
    public class LanguageTest : BaseTest
    {
        [Test]
        public void VerifyLanguageSwitching()
        {
            var langPage = new LanguagePage(driver);

            langPage.SwitchToGerman();
            var germanCheck = langPage.IsGerman();
            Assert.That(germanCheck.Count == 0,
                "Page did not switch to German. Issues: " + string.Join(", ", germanCheck));

            langPage.SwitchToEnglish();
            var englishCheck = langPage.IsEnglish();
            Assert.That(englishCheck.Count == 0,
                "Page did not switch to English. Issues: " + string.Join(", ", englishCheck));
        }
    }
}