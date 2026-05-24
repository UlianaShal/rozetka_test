using AlloTests.Constants;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace AlloTests.Support;

public static class WebDriverFactory
{
    public static IWebDriver Create()
    {
        var driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(Consts.ImplicitWait);
        driver.Navigate().GoToUrl(Consts.BaseUrl);
        return driver;
    }
}
