using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace RozetkaTests
{
    [TestFixture]
    public class RozetkaWebTests
    {
        private IWebDriver _driver;
        private const string BaseUrl = "https://rozetka.com.ua/ua/";

        private MainPage _mainPage;
        private SearchResultsPage _searchResultsPage;

        [SetUp]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            _mainPage = new MainPage(_driver);
            _searchResultsPage = new SearchResultsPage(_driver);
        }

        [TearDown]
        public void Teardown()
        {
            _driver.Quit();
            _driver.Dispose();
        }

        [Test]
        public void SearchProduct_ShouldReturnRelevantResults()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            _mainPage.TypeIntoSearchField("iPhone 15");
            _mainPage.ClickSearchButton();

            var firstProductTitle = _searchResultsPage.GetFirstProductTitle();
            
            Assert.That(firstProductTitle.Text.ToLower(), Does.Contain("iphone 15"));
        }

        [Test]
        public void AddProductToCart_ShouldUpdateCartCounter()
        {
            _driver.Navigate().GoToUrl(BaseUrl);

            _mainPage.TypeIntoSearchField("Samsung");
            _mainPage.ClickSearchButton();

            // Click the buy button of the first product
            _searchResultsPage.ClickBuyButton();

            // Wait for cart badge to appear/update
            var cartBadge = _searchResultsPage.GetCartBadge();
            
            Assert.That(cartBadge.Text, Is.EqualTo("1"), "Cart should contain 1 item.");
        }

        [Test]
        public void FilterByBrand_ShouldDisplayCorrectProducts()
        {
            // Navigate to a category (e.g., Laptops)
            _driver.Navigate().GoToUrl(BaseUrl + "notebooks/c80004/");

            // Select "ASUS" filter
            _searchResultsPage.ApplyBrandFilter("ASUS");

            // Verify that the first result contains "ASUS"
            var firstProduct = _searchResultsPage.GetFirstProductTitle();
            
            Assert.That(firstProduct.Text, Does.Contain("ASUS"));
        }

        [Test]
        public void OpenCatalog()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            _mainPage.OpenCatalog();

            IList<string> expectedCategories = new[] { "Ноутбуки та комп’ютери", 
                                                "Смартфони, ТВ і електроніка", 
                                                "Товари для геймерів",
                                                "Побутова техніка",
                                                "Товари для дому",
                                                "Авто і мото",
                                                "Сантехніка та ремонт",
                                                "Дача, сад і город",
                                                "Спорт і захоплення",
                                                "Одяг, взуття та прикраси",
                                                "Краса і здоров’я",
                                                "Дитячі товари",
                                                "Зоотовари",
                                                "Офіс, школа, книги",
                                                "Алкогольні напої та продукти",
                                                "Побутова хімія",
                                                "Енергонезалежність",
                                                "Подарунки та сувеніри",
                                                "Всі акції"};

            var catalogItems = _mainPage.GetCatalogMenuItems();
            Assert.That(catalogItems, Is.SameAs(expectedCategories));
        }
    }
}