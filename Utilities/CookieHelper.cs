using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace MagnoliaTest.Utilities
{
    public static class CookieHelper
    {
        /// <summary>
        /// Dismisses common cookie-consent banners (Osano cookieconsent, generic banners).
        /// Returns true if something was dismissed/hidden.
        /// </summary>
        public static bool CloseCookieBannerIfPresent(IWebDriver driver, int timeoutSeconds = 5)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));

            try
            {
                Log.Info("Disabeling Cookie Banner");
                var banner = FindAny(driver, new By[]
                {
                    By.CssSelector(".cc-window"),
                    By.CssSelector("#cookieconsent, [id^='cookieconsent']"),
                    By.CssSelector(".cookie-consent, .cookie-banner, #cookie-banner, .cookies")
                });

                if (banner == null || !banner.Displayed) return false;

                var accept = FindAny(banner, new By[]
                {
                    By.CssSelector(".cc-allow, .cc-dismiss, .cc-btn"),
                    By.XPath(".//button[normalize-space()='Accept' or normalize-space()='I agree' or contains(.,'Got it') or normalize-space()='OK']"),
                    By.XPath(".//a[normalize-space()='Accept' or normalize-space()='I agree' or contains(.,'Got it') or normalize-space()='OK']")
                });

                if (accept != null)
                {
                    try { accept.Click(); }
                    catch { ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", accept); }

                    try
                    {
                        wait.Until(ExpectedConditions.InvisibilityOfElementLocated(
                            By.CssSelector(".cc-window, #cookieconsent, [id^='cookieconsent'], .cookie-consent, .cookie-banner, #cookie-banner")));
                    }
                    catch { }

                    return true;
                }

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].style.display='none';", banner);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static IWebElement FindAny(ISearchContext ctx, By[] bys)
        {
            foreach (var by in bys)
            {
                var list = ctx.FindElements(by);
                if (list.Count > 0) return list[0];
            }
            return null;
        }
    }
}
