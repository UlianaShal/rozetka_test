using OpenQA.Selenium;

namespace AlloTests.Pages;

public class MainPage
{
    private readonly IWebDriver _driver;

    public MainPage(IWebDriver driver)
    {
        _driver = driver;
    }

    private static readonly By SearchInput = By.CssSelector("input.search-form__input");
    private static readonly By SearchButton = By.CssSelector("button.search-form__submit-button");
    private static readonly By ClearSearchButton = By.CssSelector("button.search-form__clear-button");

    public void TypeIntoSearchField(string query)
    {
        var searchInput = _driver.FindElement(SearchInput);
        searchInput.Clear();
        searchInput.SendKeys(query);
    }

    public void ClickSearchButton()
    {
        _driver.FindElement(SearchButton).Click();
    }

    public void SubmitSearchWithEnter()
    {
        _driver.FindElement(SearchInput).SendKeys(Keys.Enter);
    }

    public void ClickClearSearchButton()
    {
        _driver.FindElement(ClearSearchButton).Click();
    }

    public string GetSearchFieldText()
    {
        return _driver.FindElement(SearchInput).GetAttribute("value");
    }

    public void Search(string query)
    {
        TypeIntoSearchField(query);
        ClickSearchButton();
    }
}
