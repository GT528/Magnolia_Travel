// Drivers/WebDriverFactory.cs
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Edge;
using System;

namespace MagnoliaTest.Drivers
{
    public enum BrowserType { Chrome, Firefox, Edge }

    public static class WebDriverFactory
    {
        public static IWebDriver Create(BrowserType browser, bool headless = false)
        {
            // Selenium Manager (Selenium 4.6+) auto-downloads drivers for you.
            switch (browser)
            {
                case BrowserType.Firefox:
                    {
                        var opts = new FirefoxOptions();
                        // Private mode
                        opts.SetPreference("browser.privatebrowsing.autostart", true);
                        if (headless) opts.AddArgument("-headless");
                        return new FirefoxDriver(opts);
                    }

                default: // Chrome
                    {
                        var opts = new ChromeOptions();
                        opts.AddArgument("start-maximized");
                        opts.AddArgument("--incognito");
                        opts.AddArgument("--disable-infobars");
                        opts.AddUserProfilePreference("credentials_enable_service", false);
                        opts.AddUserProfilePreference("profile.password_manager_enabled", false);
                        opts.AddArgument("--disable-save-password-bubble");
                        if (headless) opts.AddArgument("--headless=new");
                        return new ChromeDriver(opts);
                    }
            }
        }
    }
}
