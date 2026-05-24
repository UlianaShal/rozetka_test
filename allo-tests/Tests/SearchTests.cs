using AlloTests.Pages;
using AlloTests.Support;
using OpenQA.Selenium;

namespace AlloTests.Tests;

[TestFixture]
public class SearchTests
{
    private IWebDriver _driver = null!;
    private MainPage _mainPage = null!;
    private SearchResultsPage _searchResultsPage = null!;

    [SetUp]
    public void SetUp()
    {
        _driver = WebDriverFactory.Create();
        _mainPage = new MainPage(_driver);
        _searchResultsPage = new SearchResultsPage(_driver);
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
        _driver.Dispose();
    }

    [Test]
    public void ShowsProductResults()
    {
        _mainPage.Search("iphone");
        _searchResultsPage.WaitForResultsPage();

        Assert.That(_searchResultsPage.GetProductCount(), Is.GreaterThan(0));
        Assert.That(_searchResultsPage.GetFirstProductTitle(), Does.Contain("iPhone").IgnoreCase);
    }

    [Test]
    public void SearchViaEnterKey()
    {
        string query = "ноутбук";

        _mainPage.TypeIntoSearchField(query);
        _mainPage.SubmitSearchWithEnter();
        _searchResultsPage.WaitForResultsPage();

        Assert.That(_searchResultsPage.GetProductCount(), Is.GreaterThan(0));
    }

    [Test]
    public void EmptySearchResults()
    {
        string query = "xyznonexistentquery12345";

        _mainPage.Search(query);
        _searchResultsPage.WaitForResultsPage();

        Assert.That(_searchResultsPage.GetProductCount(), Is.EqualTo(0));
        Assert.That(_searchResultsPage.IsEmptyResultsDisplayed(), Is.True);
        Assert.That(_searchResultsPage.GetPageTitle(), Does.Contain(query));
    }

    [Test]
    public void ClearSearchField()
    {
        string query = "samsung";

        _mainPage.TypeIntoSearchField(query);
        Assert.That(_mainPage.GetSearchFieldText(), Is.EqualTo(query));

        _mainPage.ClickClearSearchButton();
        Assert.That(_mainPage.GetSearchFieldText(), Is.Empty);
    }
}
