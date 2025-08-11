using NUnit.Framework;
using OpenQA.Selenium;
using MagnoliaTest.Pages;
using MagnoliaTest.Utilities;
using System;

namespace MagnoliaTest.Tests
{
    [TestFixture, Order(2), NonParallelizable]
    public class HomePageTest : BaseTest
    {
        [Test]
        public void HomePage()
        {
            var homePage = new HomePage(driver);

            homePage.GoToHomePage();
            Assert.That(homePage.IsLoaded(), "Home page did not load successfully.");
        }
    }
}