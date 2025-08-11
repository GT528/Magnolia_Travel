using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using MagnoliaTest.Utilities;
using System;
using System.Collections.Generic;

namespace MagnoliaTest.Pages
{
    public class NavigationPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;
        private readonly Actions actions;

        public NavigationPage(IWebDriver driver, int timeoutSeconds = 15)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            this.actions = new Actions(driver);
        }

        public void WaitUntilReady()
        {
            Log.Step("Waiting for page to be ready");
            var errors = new List<string>();
            var root = FindHeaderOrNav();
            wait.Until(_ =>
            {
                try
                {
                    // //*[@id="navbar"]/div/ul/li[3]/a
                    var stories = root.FindElement(By.XPath(".//*[@id=\"navbar\"]"));
                    return stories.Displayed && stories.Enabled;
                }
                catch (NoSuchElementException ex)
                {
                    Log.Error($"Missing element: {ex.Message}"); 
                    errors.Add($"Missing element: {ex.Message}");
                    return false;
                }
            });
            Log.Info("Page is ready");
        }

        public void NavigateTo(string menuText)
        {
            Log.Step($"Navigate to top link: {menuText}");
            var link = WaitTopLink(menuText);
            var old = driver.Url;
            link.Click();
            Log.Info($"Clicked top link '{menuText}', waiting for URL/title change");
            wait.Until(d => d.Url != old || TitleContains(d, menuText));
        }

        public void NavigateToSubPage(string menuText, string subMenuText)
        {
            Log.Step($"Navigate to submenu: {menuText} -> {subMenuText}");
            var errors = new List<string>();
            var top = WaitTopLink(menuText);

            // Hover
            //Log.Info("Trying to open menu via HOVER");
            //actions.MoveToElement(top).Pause(TimeSpan.FromMilliseconds(200)).Perform();
            var menu = MenuIsOpen(top, subMenuText, click: true);

            // Fallback to click
            //if (menu == null || !menu.Displayed)
            //{
            //    Log.Warn("Hover did not open menu. Falling back to CLICK");
            //    menu = MenuIsOpen(top, subMenuText, tryClickIfNeeded: true);
            //}

            if (menu == null)
                throw new NoSuchElementException($"Could not find submenu for '{menuText}' → '{subMenuText}'.");

            var sub = wait.Until(_ =>
            {
                try
                {
                    var element = menu.FindElement(By.XPath($".//a[normalize-space()='{subMenuText}']"));
                    return (element.Displayed && element.Enabled) ? element : null;
                }
                catch (NoSuchElementException ex)
                {
                    Log.Error($"Missing element: {ex.Message}"); 
                    errors.Add($"Missing element: {ex.Message}");
                    return null;
                }
            });

            var old = driver.Url;
            Log.Info($"Clicking submenu '{subMenuText}'");
            sub.Click();
            wait.Until(d => d.Url != old || TitleContains(d, subMenuText));
        }

        public bool IsOnSubPage(string expected) =>
            wait.Until(d => d.Url.Contains(expected, StringComparison.OrdinalIgnoreCase) ||
                            TitleContains(d, expected));

        private IWebElement WaitTopLink(string linkText)
        {
            var errors = new List<string>();
            var root = FindHeaderOrNav();
            var xpath =
                $".//a[translate(normalize-space(.),'abcdefghijklmnopqrstuvwxyz','ABCDEFGHIJKLMNOPQRSTUVWXYZ')='{linkText.ToUpper()}']";
            return wait.Until(_ =>
            {
                try
                {
                    var el = root.FindElement(By.XPath(xpath));
                    return (el.Displayed && el.Enabled) ? el : null;
                }
                catch (NoSuchElementException ex)
                {
                    Log.Error($"Missing element: {ex.Message}"); 
                    errors.Add($"Missing element: {ex.Message}");
                    return null;
                }
            });
        }

        private IWebElement FindHeaderOrNav()
        {
            foreach (var selector in new[]
            {
                By.CssSelector("header"),
                By.CssSelector("nav"),
                By.CssSelector("[role='navigation']"),
                By.CssSelector(".navbar, #navbar")
            })
            {
                var elements = driver.FindElements(selector);
                if (elements.Count > 0) return elements[0];
            }
            return driver.FindElement(By.TagName("body"));
        }

        private static bool TitleContains(IWebDriver d, string text) =>
            (d.Title ?? "").IndexOf(text ?? "", StringComparison.OrdinalIgnoreCase) >= 0;

        private IWebElement MenuIsOpen(IWebElement top, string subMenuText, bool click)
        {
            IWebElement menu = null;

            var ariaControls = top.GetAttribute("aria-controls");
            if (!string.IsNullOrWhiteSpace(ariaControls))
            {
                try { menu = driver.FindElement(By.Id(ariaControls)); Log.Info($"Using aria-controls='{ariaControls}'"); } catch { }
            }

            if (menu == null)
            {
                var container = Closest(top, ".dropdown, .menu, .menu-item, li");
                if (container != null)
                {
                    menu = SafeFind(container,
                        By.CssSelector("ul, .dropdown-menu, [role='menu'], [data-testid='submenu']"));
                    Log.Info("Menu via closest container");
                }
            }

            if (menu == null)
            {
                menu = SafeFind(top, By.XPath("following-sibling::*[self::ul or contains(@class,'dropdown-menu') or @role='menu']"));
                if (menu != null) Log.Info("Menu via following-sibling");
            }

            if (menu == null)
            {
                var root = FindHeaderOrNav();
                menu = SafeFind(root, By.XPath(".//*[self::ul or contains(@class,'dropdown-menu') or @role='menu']"));
                if (menu != null) Log.Warn("Menu via global fallback under header/nav");
            }

            bool isOpen() =>
                (top.GetAttribute("aria-expanded") ?? "") == "true" ||
                (menu != null && menu.Displayed);

            if (click && !isOpen())
            {
                Log.Info("Clicking top link to open menu");
                top.Click();
                menu = wait.Until(_ =>
                {
                    try
                    {
                        return (menu != null && menu.Displayed)
                            ? menu
                            : MenuIsOpen(top, subMenuText, click: false);
                    }
                    catch { return null; }
                });
            }

            return menu;
        }

        private IWebElement Closest(IWebElement element, string cssSelector)
        {
            try
            {
                var js = (IJavaScriptExecutor)driver;
                return (IWebElement)js.ExecuteScript("return arguments[0].closest(arguments[1]);", element, cssSelector);
            }
            catch { return null; }
        }

        private IWebElement SafeFind(ISearchContext context, By element)
        {
            try { return context.FindElement(element); }
            catch { return null; }
        }
    }
}
