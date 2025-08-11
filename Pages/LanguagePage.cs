using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using MagnoliaTest.Utilities;
using System;
using System.Collections.Generic;
using static System.Net.WebRequestMethods;

namespace MagnoliaTest.Pages
{
    public class LanguagePage
    {
        private readonly IWebDriver driver;
        private WebDriverWait wait;

        public LanguagePage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        public void SwitchToGerman()
        {
            Log.Step($"Switch to German Language");
            driver.FindElement(By.CssSelector("a[href='/travel/de/']")).Click();
            wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//h1[contains(text(),'Von Hütte zu Hütte in den Schweizer Alpen')]")));
        }

        public void SwitchToEnglish()
        {
            Log.Step($"Switch to English Language"); 
            driver.FindElement(By.CssSelector("a[href='/travel/']")).Click();
            wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//button[contains(text(),'View Tour')]")));
        }

        public List<string> IsGerman()
        {
            Log.Info($"Check is it German Language"); 
            var errors = new List<string>();

            try
            {
                var buttonText = driver.FindElement(By.XPath("//button[contains(text(),'Reise ansehen')]")).Text;
                if (string.IsNullOrWhiteSpace(buttonText))
                    errors.Add("Button text is empty or missing");

                var heading1Text = driver.FindElement(By.XPath("//h1[contains(text(),'Von Hütte zu Hütte')]")).Text;
                if (string.IsNullOrWhiteSpace(heading1Text))
                    errors.Add("Heading1 text is empty or missing");

                var heading2Text = driver.FindElement(By.XPath("//h2[contains(text(),'Welcher Reisetyp bist Du?')]")).Text;
                if (string.IsNullOrWhiteSpace(heading2Text))
                    errors.Add("Heading2 text is empty or missing");
            }
            catch (NoSuchElementException ex)
            {
                Log.Error($"Missing element: {ex.Message}"); 
                errors.Add($"Missing element: {ex.Message}");
            }

            return errors;
        }

        public List<string> IsEnglish()
        {
            Log.Info($"Check is it English Language"); 
            var errors = new List<string>();

            try
            {
                var buttonText = driver.FindElement(By.XPath("//button[contains(text(),'View Tour')]")).Text;
                if (string.IsNullOrWhiteSpace(buttonText))
                    errors.Add("Button text is empty or missing");

                var heading1Text = driver.FindElement(By.XPath("//h1[contains(text(),'Hut to Hut in the Swiss Alps')]")).Text;
                if (string.IsNullOrWhiteSpace(heading1Text))
                    errors.Add("Heading1 text is empty or missing");

                var heading2Text = driver.FindElement(By.XPath("//h2[contains(text(),'Which tour type are you?')]")).Text;
                if (string.IsNullOrWhiteSpace(heading2Text))
                    errors.Add("Heading2 text is empty or missing");
            }
            catch (NoSuchElementException ex)
            {
                Log.Error($"Missing element: {ex.Message}"); 
                errors.Add($"Missing element: {ex.Message}");
            }

            return errors;
        }
    }
}