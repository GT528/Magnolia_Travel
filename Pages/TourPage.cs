using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using MagnoliaTest.Utilities;
using System;
using System.Collections.Generic;

namespace MagnoliaTest.Pages
{
    public class TourPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public TourPage(IWebDriver driver, int timeoutSeconds = 15)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        }

        public void OpenTour(string tourName)
        {
            Log.Step($"Open tour card for '{tourName}' and click 'View Tour' button");
            var errors = new List<string>();
            var card = wait.Until(_ =>
            {
                try
                {
                    var h3 = driver.FindElement(By.XPath($"//h3[normalize-space()='{tourName}']"));
                    var container = (IWebElement)((IJavaScriptExecutor)driver)
                        .ExecuteScript("return arguments[0].closest('.card, .tour, .product, ' + 'div')", h3);
                    return container ?? h3.FindElement(By.XPath("./.."));
                }
                catch (NoSuchElementException ex)
                {
                    Log.Error($"Missing element: {ex.Message}"); 
                    errors.Add($"Missing element: {ex.Message}");
                    return null;
                }
            });

            IWebElement viewButton = null;
            foreach (var locator in new[]
            {
                By.XPath(".//*[self::a or self::div][contains(@class,'btn') and contains(@class,'btn-primary') and normalize-space()='View Tour']"),
                By.XPath(".//a[contains(@class,'btn') and contains(@class,'btn-primary')]"),
                By.XPath(".//div[contains(@class,'btn') and contains(@class,'btn-primary')]"),
            })
            {
                var select = card.FindElements(locator);
                if (select.Count > 0) { viewButton = select[0]; break; }
            }

            if (viewButton == null)
                throw new NoSuchElementException("View Tour button not found for the selected card.");

            var linkChilds = viewButton.FindElements(By.XPath(".//a"));
            if (linkChilds.Count > 0) viewButton = linkChilds[0];

            var old = driver.Url;
            ClickWithRetry(viewButton);
            wait.Until(d => d.Url != old);
        }

        public void BookTour()
        {
            Log.Step("Click 'Book Tour' button");

            CookieHelper.CloseCookieBannerIfPresent(driver, 5);

            IWebElement bookBtn = null;
            foreach (var locator in new[]
            {
                By.CssSelector("input.book-button[type='submit'][value='Book Tour']"),
                By.XPath("//input[@type='submit' and contains(@class,'book-button')]"),
            })
            {
                var select = driver.FindElements(locator);
                if (select.Count > 0) { bookBtn = select[0]; break; }
            }
            if (bookBtn == null) throw new NoSuchElementException("'Book Tour' submit button not found.");

            var old = driver.Url;
            ClickWithRetry(bookBtn);
            wait.Until(d => d.Url != old);
        }

        private string GetPropertyValue(string labelLower)
        {
            var errors = new List<string>();
            var prop = wait.Until(_ =>
            {
                try
                {
                    var label = driver.FindElement(By.XPath(
                        $"//div[contains(@class,'product-property')]//div[contains(@class,'property-label')][normalize-space(translate(.,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz'))='{labelLower}']"));
                    var select = label.FindElement(By.XPath("./following-sibling::div[contains(@class,'property-value')][1]"));
                    return select.Text.Trim();
                }
                catch (NoSuchElementException ex)
                {
                    Log.Error($"Missing element: {ex.Message}");
                    errors.Add($"Missing element: {ex.Message}");
                    return null;
                }
            });
            if (prop == null) throw new NoSuchElementException($"Product property '{labelLower}' not found.");
            return prop;
        }

        public void VerifyTourProperties(string expectedStartCity, string expectedDuration, string expectedTourOperator)
        {
            Log.Step("Verify tour properties (start city, duration, tour operator)");
            var startCity = GetPropertyValue("start city");
            var duration = GetPropertyValue("duration");
            var tourOperator = GetPropertyValue("tour operator");

            Log.Info($"Start city: {startCity}");
            Log.Info($"Duration: {duration}");
            Log.Info($"Tour Operator: {tourOperator}");

            Assert.That(startCity, Is.EqualTo(expectedStartCity).IgnoreCase, "Start city mismatch.");
            Assert.That(duration, Is.EqualTo(expectedDuration).IgnoreCase, "Duration mismatch.");
            Assert.That(tourOperator, Is.EqualTo(expectedTourOperator).IgnoreCase, "Operator mismatch.");
        }

        private void ScrollIntoViewCenter(IWebElement element)
        {
            ((IJavaScriptExecutor)driver).ExecuteScript(
                "arguments[0].scrollIntoView({block:'center', inline:'center'});", element);
        }

        private void WaitOverlaysToDisappear(int timeoutSec = 5)
        {
            var overlaySelectors = new[]
            {
                ".modal-backdrop.show", ".modal-backdrop",
                ".spinner", ".loading", ".blockUI", ".blocking-overlay",
                ".fade.show"
            };

            var localWait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSec));
            localWait.Until(drive =>
            {
                foreach (var select in overlaySelectors)
                {
                    var list = drive.FindElements(By.CssSelector(select));
                    foreach (var l in list)
                        if (l.Displayed) return false;
                }
                return true;
            });
        }

        private void ClickWithRetry(IWebElement element)
        {
            Exception last = null;
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    ScrollIntoViewCenter(element);
                    WaitOverlaysToDisappear();
                    SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(element)(driver);

                    new OpenQA.Selenium.Interactions.Actions(driver)
                        .MoveToElement(element).Pause(TimeSpan.FromMilliseconds(80)).Click().Perform();
                    return;
                }
                catch (ElementClickInterceptedException ex)
                {
                    last = ex;
                    Log.Warn($"Click intercepted (attempt {attempt}). Retrying…");
                    System.Threading.Thread.Sleep(150);
                }
                catch (WebDriverException ex)
                {
                    last = ex;
                    Log.Warn($"Click failed (attempt {attempt}): {ex.Message}");
                    System.Threading.Thread.Sleep(150);
                }
            }

            Log.Warn("Falling back to JavaScript click");
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
        }
    }
}
