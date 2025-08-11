using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using MagnoliaTest.Pages;
using MagnoliaTest.Utilities;
using System;

namespace MagnoliaTest.Tests
{
    [TestFixture, Order(4), NonParallelizable]
    public class NavigationTest : BaseTest
    {
        [TestCase("DESTINATIONS", "Europe", "europe")]
        [TestCase("TOURS", "Active", "active")]
        [TestCase("STORIES", "", "stories")] // Navigation without dropdown
        public void NavigateMenu(
            string navigation, string subpage, string selectedPage)
        {
            var nav = new NavigationPage(driver);

            if (string.IsNullOrWhiteSpace(subpage))
            {
                nav.NavigateTo(navigation);
            }
            else
            {
                nav.NavigateToSubPage(navigation, subpage);
            }

            Assert.That(nav.IsOnSubPage(selectedPage),
                $"Navigation to '{navigation}' -> '{subpage}' did not reach expected page.");
        }
    }
}