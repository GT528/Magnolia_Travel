using MagnoliaTest.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using MagnoliaTest.Utilities;
using System;

namespace MagnoliaTest.Pages
{
    public class HomePage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;
        private readonly string homeUrl = TestData.GetString("Url.LoginUrl");

        public HomePage(IWebDriver driver, int timeoutSeconds = 10)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        }

        public void GoToHomePage()
        {
            Log.Step($"Go to Home: {homeUrl}");
            driver.Navigate().GoToUrl(homeUrl);

            wait.Until(d => (d.Title ?? "")
                .IndexOf("Travel Home", StringComparison.OrdinalIgnoreCase) >= 0);

            // Key element is visible (header/nav)
            wait.Until(d =>
            {
                var els = d.FindElements(By.CssSelector("header, nav, .navbar, #navbar"));
                return els.Count > 0 && els[0].Displayed;
            });

            Log.Info($"Home Page displayed: {driver.Title}");
        }

        public bool IsLoaded()
        {
            try
            {
                return (driver.Title ?? "")
                    .IndexOf("Travel Home", StringComparison.OrdinalIgnoreCase) >= 0;
            }
            catch { return false; }
        }
    }
}
