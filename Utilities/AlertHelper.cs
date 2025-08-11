using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace MagnoliaTest.Utilities
{
    public static class AlertHelper
    {
        public static bool CloseAlertIfPresent(IWebDriver driver, out string alertText)
        {
            Log.Info("Dismiss alert popup.");
            try
            {
                IAlert alert = driver.SwitchTo().Alert();
                alertText = alert.Text;
                alert.Dismiss();
                alert.Accept();
                return true;
            }
            catch (NoAlertPresentException)
            {
                try
                {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
                    var closeBtn = wait.Until(ExpectedConditions.ElementToBeClickable(
                        By.CssSelector(".modal-close, .btn-close, .popup-close")
                    ));
                    closeBtn.Click();
                    alertText = "HTML modal closed";
                    return true;
                }
                catch (WebDriverTimeoutException)
                {
                    alertText = null;
                    return false;
                }
            }
        }
    }
}
