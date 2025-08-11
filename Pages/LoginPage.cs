using MagnoliaTest.Utilities;
using OpenQA.Selenium;
using MagnoliaTest.Utilities;
using System.Collections.Generic;
using System.Linq;

namespace MagnoliaTest.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly string loginUrl = TestData.GetString("Url.LoginUrl");


        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private IWebElement UsernameInput => driver.FindElement(By.Id("username"));
        private IWebElement PasswordInput => driver.FindElement(By.Id("password"));
        private IWebElement LoginButton => driver.FindElement(By.XPath("//button[text()='Login']"));

        public void Login(string username, string password)
        {
            Log.Step($"Go to login page: {loginUrl}");
            driver.Navigate().GoToUrl(loginUrl);
            Log.Info($"Typing credentials");
            UsernameInput.SendKeys(username);
            PasswordInput.SendKeys(password);
            Log.Step("Button click to Login");
            LoginButton.Click();
        }

        public bool IsLoginButtonVisible()
        {
            try { return LoginButton.Displayed && LoginButton.Enabled; }
            catch { return false; }
        }

        public bool TryGetError(out string text)
        {
            var errors = new List<string>();

            try
            {
                var bubble = driver.FindElement(By.Id("validation-bubble"));
                if (bubble.Displayed)
                {
                    text = bubble.Text.Trim();
                    return true;
                }
            }
            catch (NoSuchElementException ex)
            {
                Log.Error($"Missing element: {ex.Message}"); 
                errors.Add($"Missing element: {ex.Message}");
            }

            foreach (var selector in new[]
            {
                By.CssSelector(".alert-danger, .alert-error, .alert"),
                By.XPath("//*[contains(@class,'alert') and (contains(.,'Invalid') or contains(.,'wrong') or contains(.,'error') or contains(.,'failed'))]"),
            })
            {
                var element = driver.FindElements(selector).FirstOrDefault(e => e.Displayed);
                if (element != null)
                {
                    text = element.Text.Trim();
                    return !string.IsNullOrWhiteSpace(text);
                }
            }

            text = null;
            return false;
        }
    }
}