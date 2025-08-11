using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using MagnoliaTest.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MagnoliaTest.Pages
{
    public class SearchPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public SearchPage(IWebDriver driver, int timeoutSeconds = 15)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        }

        private IWebElement SearchInput => driver.FindElement(By.Id("nav-search"));

        public void Search(string term)
        {
            Log.Step($"Search for '{term}'");
            var errors = new List<string>();
            SearchInput.Clear();
            SearchInput.SendKeys(term + Keys.Enter);

            wait.Until(_ =>
            {
                try
                {
                    var hasHeader = driver.FindElements(By.XPath("//h3[.//em and contains(.,'pages found')]")).Count > 0;
                    var hasList = driver.FindElements(By.CssSelector("div.list-group > a.list-group-item")).Count > 0;
                    return hasHeader || hasList;
                }
                catch (NoSuchElementException ex)
                {
                    Log.Error($"Missing element: {ex.Message}");
                    errors.Add($"Missing element: {ex.Message}");
                    return false;
                }
            });
        }

        public int ResultCount()
        {
            Log.Info("Counting search results");
            var errors = new List<string>();
            try
            {
                var em = driver.FindElement(By.XPath("//h3[contains(.,'pages found')]//em"));
                if (int.TryParse(em.Text.Trim(), out var n))
                {
                    Log.Info($"Count from header <em>: {n}");
                    return n;
                }
            }
            catch (NoSuchElementException ex)
            {
                Log.Error($"Missing element: {ex.Message}"); 
                errors.Add($"Missing element: {ex.Message}");
            }

            var items = driver.FindElements(By.CssSelector("div.list-group > a.list-group-item"));
            if (items.Count > 0)
            {
                Log.Info($"Count from list-group items: {items.Count}");
                return items.Count;
            }

            var any = driver.FindElements(By.CssSelector("div.list-group a"));
            Log.Warn($"No header or direct list-group items matched. Fallback count: {any.Count}");
            return any.Count;
        }

        public string OpenFirstResult()
        {
            Log.Step("Open first search result");
            var first = wait.Until(_ =>
            {
                var l = driver.FindElements(By.CssSelector("div.list-group > a.list-group-item"));
                return l.Count > 0 ? l[0] : null;
            });

            var old = driver.Url;
            var link = first.GetAttribute("href");
            first.Click();
            wait.Until(d => d.Url != old);

            var page = link?.Split('?')[0]
                            .TrimEnd('/')
                            .Split('/')[^1]
                            .Split('.')[0];
            Log.Info($"Selected page: {page.ToUpper()}");

            return link;
        }
    }
}