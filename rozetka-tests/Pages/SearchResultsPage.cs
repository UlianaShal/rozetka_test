using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
class SearchResultsPage
    {
        protected ChromeDriver _driver;
        private WebDriverWait _wait;

        public SearchResultsPage(IWebDriver driver)
        {
            this._driver = (ChromeDriver)driver;
            this._wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        private By firstProductTitle = By.CssSelector(".tile-title");
        private By buyButton = By.CssSelector("button.buy-button");
        private By cartBadge = By.CssSelector(".badge");
        private By brandFilterCheckbox(string brand) => By.XPath($"//a[contains(@class, 'checkbox-filter-link') and contains(@title, '{brand}')]");

        public IWebElement GetFirstProductTitle()
        {
            return _wait.Until(ExpectedConditions.ElementIsVisible(firstProductTitle));
        }

        public void ClickBuyButton()
        {
            _driver.FindElement(buyButton).Click();
        }

        public IWebElement GetCartBadge()
        {
            return _wait.Until(ExpectedConditions.ElementIsVisible(cartBadge));
        }

        public void ApplyBrandFilter(string brand)
        {
            _driver.FindElement(brandFilterCheckbox(brand)).Click();
        }
    }