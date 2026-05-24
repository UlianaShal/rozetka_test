using AlloTests.Constants;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace AlloTests.Pages;

public class SearchResultsPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public SearchResultsPage(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(Consts.ExplicitWait));
    }

    private static readonly By ProductCards = By.CssSelector(".product-card");
    private static readonly By FirstProductTitle = By.CssSelector(".product-card__title");
    private static readonly By EmptyResultsMessage = By.XPath("//*[contains(text(),'нічого не знайдено')]");

    public void WaitForResultsPage()
    {
        _wait.Until(ExpectedConditions.UrlContains("catalogsearch/result"));
    }

    public int GetProductCount()
    {
        return _driver.FindElements(ProductCards).Count;
    }

    public string GetFirstProductTitle()
    {
        return _wait.Until(ExpectedConditions.ElementIsVisible(FirstProductTitle)).Text;
    }

    public bool IsEmptyResultsDisplayed()
    {
        return _driver.FindElements(EmptyResultsMessage).Count > 0;
    }

    public string GetPageTitle() => _driver.Title;
}
