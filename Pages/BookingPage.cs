using MagnoliaTest.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace MagnoliaTest.Pages
{
    public class BookingPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public BookingPage(IWebDriver driver, int timeoutSeconds = 15)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        }

        private void SetNumber(By selector, string value)
        {
            var element = wait.Until(d => d.FindElement(selector));
            element.Clear();
            element.SendKeys(value);
        }

        private void Check(By selector)
        {
            var element = wait.Until(d => d.FindElement(selector));
            if (!element.Selected) element.Click();
        }

        private void SelectByValue(By selector, string value)
        {
            var element = wait.Until(d => d.FindElement(selector));
            new SelectElement(element).SelectByValue(value);
        }

        private void ClickNext()
        {
            Log.Step("Click 'Next step' button");
            var button = wait.Until(d => d.FindElement(By.CssSelector("input[type='submit'][value='Next step']")));
            var old = driver.Url;
            button.Click();
            wait.Until(d => d.Url != old || d.FindElements(By.CssSelector(".text.error, .alert, .notification-error")).Count > 0);
        }

        public void Step1_PassangersAndUpgrades(string adults, string youth, bool upgradePickup, bool upgradeCo2, bool upgradeSupport, string mealYesNoValue)
        {
            Log.Step("Booking Step 1: adults/youth + upgrades + meal select");
            SetNumber(By.Id("adults"), adults);
            SetNumber(By.Id("youth"), youth);

            if (upgradePickup) Check(By.Id("upgrades_0"));
            if (upgradeCo2) Check(By.Id("upgrades_1"));
            if (upgradeSupport) Check(By.Id("upgrades_2"));

            SelectByValue(By.Id("meal"), mealYesNoValue); // "yes" or "no"
            ClickNext();
        }

        public void Step2_MealOptionsAndNotes(bool vegetarian, string notes)
        {
            Log.Step("Booking Step 2: meal options + notes");
            if (vegetarian)
            {
                var veg = wait.Until(d => d.FindElement(By.Id("mealOptions_4"))); // vegetarian radio
                if (!veg.Selected) veg.Click();
            }

            var note = wait.Until(d => d.FindElement(By.Id("additionalMealNotes")));
            note.Clear();
            note.SendKeys(notes);

            ClickNext();
        }

        public void Step3_FillCustomer(
            string title, string first, string last, string email, string phone,
            string city, string postal, string country, string province)
        {
            Log.Step("Booking Step 3: customer details");

            void Type(By selector, string value)
            {
                var element = wait.Until(d => d.FindElement(selector));
                element.Clear();
                element.SendKeys(value);
            }

            Type(By.Id("title"), title);
            Type(By.Id("firstName"), first);
            Type(By.Id("lastName"), last);
            Type(By.Id("email"), email);
            Type(By.Id("phone"), phone);
            Type(By.Id("city"), city);
            Type(By.Id("postalOrZip"), postal);
            Type(By.Id("country"), country);
            Type(By.Id("province"), province);

            ClickNext();
        }

        public void SummaryCheck(params string[] snippets)
        {
            Log.Step("Verify summary contains entered data");
            var fieldset = wait.Until(d => d.FindElement(By.CssSelector("#book > fieldset")));
            var text = fieldset.Text;
            foreach (var part in snippets)
            {
                Assert.That(text, Does.Contain(part), $"Summary is missing '{part}'");
            }
        }

        public void SendConfirmation()
        {
            Log.Step("Confirm booking");
            var errors = new List<string>();
            var button = wait.Until(d => d.FindElement(By.CssSelector("input[type='submit'][value='Confirm Booking']")));
            button.Click();

            wait.Until(d =>
            {
                try
                {
                    var err = d.FindElement(By.CssSelector(".text.error li"));
                    if (err.Displayed) return true;
                }
                catch (NoSuchElementException ex)
                {
                    Log.Error($"Missing element: {ex.Message}"); 
                    errors.Add($"Missing element: {ex.Message}");
                }

                return true;
            });

            var errs = driver.FindElements(By.CssSelector(".text.error li"));
            if (errs.Count > 0 && errs[0].Displayed)
            {
                var msg = errs[0].Text.Trim();
                if (msg.Contains("error", StringComparison.OrdinalIgnoreCase))
                {
                    Log.Error($"{msg}");
                    Assert.Fail("Unexpected booking error occurred: " + msg);
                }
            }
        }
    }
}
