using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Linq;
class MainPage
    {
        protected ChromeDriver _driver;

        public MainPage(IWebDriver driver)
        {
            this._driver = (ChromeDriver)driver;
        }

        private By searchInputElement = By.CssSelector("input.search-input");
        private By searchButtonElement = By.CssSelector("button.search-submit");
        private By catalogButton = By.XPath("//button[@data-testid='fat_menu_btn']");
        private By catalogMenuItems = By.XPath("//a[@data-testid='fat_menu_category_link']");

        public void TypeIntoSearchField(string query)
        {
            var searchInput = _driver.FindElement(searchInputElement);
            searchInput.Clear();
            searchInput.SendKeys(query);
        }

        public void ClickSearchButton()
        {
            _driver.FindElement(searchButtonElement).Click();
        }

        public void OpenCatalog()
        {
            _driver.FindElement(catalogButton).Click();
        }

        public IList<string> GetCatalogMenuItems()
        {
            return _driver.FindElements(catalogMenuItems).Select(e => e.Text).ToList();
        }
    }