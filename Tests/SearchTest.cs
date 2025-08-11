using NUnit.Framework;
using OpenQA.Selenium;
using MagnoliaTest.Pages;
using MagnoliaTest.Utilities;
using System;
using MagnoliaTest.Utilities;

namespace MagnoliaTest.Tests
{
    [TestFixture, Order(5), NonParallelizable]
    public class SearchTest : BaseTest
    {
        [Test]
        public void SearchField()
        {
            var search = new SearchPage(driver);
            search.Search(TestData.GetString("Search.SearchWord"));

            var count = search.ResultCount();
            Log.Info($"Search results: {count}");
            Assert.That(count, Is.GreaterThanOrEqualTo((int)TestData.Search.ExpectedHits),
                $"Expected at least {TestData.Search.ExpectedHits} search results for '{TestData.Search.SearchWord.ToString()}'");

            var before = new Uri(driver.Url);
            var clickedHref = search.OpenFirstResult();

            var after = new Uri(driver.Url);

            Assert.That(after.AbsolutePath, Is.Not.EqualTo("/travel/meta/search-results.html"),
                "Should not still be on the search-results page.");

            if (!string.IsNullOrEmpty(clickedHref))
            {
                var expected = clickedHref.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                    ? new Uri(clickedHref)
                    : new Uri(new Uri(before.GetLeftPart(UriPartial.Authority)), clickedHref);

                Assert.That(after.AbsolutePath, Is.EqualTo(expected.AbsolutePath),
                    $"Landed on unexpected page. Expected path '{expected.AbsolutePath}', got '{after.AbsolutePath}'.");
                Log.Info("New page displayed");
            }

            Assert.That(after.AbsolutePath, Is.Not.EqualTo(before.AbsolutePath),
                "URL path did not change after opening the result.");
        }
    }
}