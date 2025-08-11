using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using MagnoliaTest.Pages;
using MagnoliaTest.Utilities;
using MagnoliaTest.Utilities;

namespace MagnoliaTest.Tests
{
    [TestFixture, Order(1), NonParallelizable]
    public class LoginTest : BaseTest
    {
        protected override bool RequiresLogin => false;

        [Test]
        public void ValidLoginTest()
        {
            var loginPage = new LoginPage(driver);
            loginPage.Login(TestData.GetString("Login.ValidUsername"), TestData.GetString("Login.ValidPassword"));
            AlertHelper.CloseAlertIfPresent(driver, out _);

            Assert.That(driver.Title.Contains("Travel Home"), "Login failed.");
        }

        //[Test]
        //public void InvalidLoginTest()
        //{
        //    var loginPage = new LoginPage(driver);
        //    loginPage.Login(TestData.Login.InvalidUsername.ToString(), TestData.Login.InvalidPassword.ToString());
        //    AlertHelper.CloseAlertIfPresent(driver, out _);

        //    Assert.That(msg, Is.Not.Null.And.Not.Empty);
        //}
    }
}
