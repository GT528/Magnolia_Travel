using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using MagnoliaTest.Drivers;
using MagnoliaTest.Utilities;
using MagnoliaTest.Pages;
using System;
using MagnoliaTest.Utilities;

namespace MagnoliaTest.Tests
{
    public class BaseTest
    {
        protected IWebDriver driver;
        protected virtual bool RequiresLogin => true;

        // To run tests in Firefox browser
        // dotnet test .\MagnoliaTest.csproj --settings .\tests.runsettings
        [SetUp]
        public void SetUp()
        {
            var browserName = TestContext.Parameters.Get(
                                  "browser",
                                  Environment.GetEnvironmentVariable("BROWSER") ?? "chrome"
                              );

            var testName = TestContext.CurrentContext.Test.FullName; // includes class + method
            
            Log.BeginTest(testName, browserName);
            Log.Info($"Starting {TestContext.CurrentContext.Test.Name}");

            var headless = bool.TryParse(
                               TestContext.Parameters.Get("headless",
                                   Environment.GetEnvironmentVariable("HEADLESS") ?? "false"),
                               out var h) && h;

            // Parse to enum, fallback to Chrome
            var ok = Enum.TryParse<BrowserType>(browserName, ignoreCase: true, out var browser);
            if (!ok) browser = BrowserType.Chrome;

            Log.Info($"Starting WebDriver: {browser} (headless={headless})");
            driver = WebDriverFactory.Create(browser, headless);

            if (RequiresLogin) EnsureLoggedIn();
        }

        protected void EnsureLoggedIn()
        {
            var loginUrl = TestData.GetString("Url.LoginUrl");
            Log.Step($"Precondition initiated");
            driver.Navigate().GoToUrl(loginUrl);

            bool loginFormVisible = driver.FindElements(By.Id("username")).Count > 0;
            if (loginFormVisible)
            {
                var loginPage = new LoginPage(driver);
                loginPage.Login(TestData.Login.ValidUsername.ToString(), TestData.Login.ValidPassword.ToString());
                AlertHelper.CloseAlertIfPresent(driver, out _);
            }

            // Close cookie banner globally so it doesn't block clicks
            CookieHelper.CloseCookieBannerIfPresent(driver, 5);

            new NavigationPage(driver).WaitUntilReady();
        }

        [TearDown]
        public void TearDown()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status.ToString();
            Log.Info($"Finished {TestContext.CurrentContext.Test.Name} with status {status}");

            try { driver.Quit(); } catch { }

            Log.EndTest(status);
            Log.Info($"Log file saved: {Log.CurrentLogFile}");
        }
    }
}
