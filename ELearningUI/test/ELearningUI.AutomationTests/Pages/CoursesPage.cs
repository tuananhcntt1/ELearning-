using ELearningUI.AutomationTests.Fixtures;
using ELearningUI.AutomationTests.Utils;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningUI.AutomationTests.Pages;

public class CoursesPage
{
    private readonly IWebDriver _driver;
    private readonly string _url;
    public CoursesPage(BaseUserFixture fixture) 
    {
        _driver = fixture.Driver;
        _url = LocalHostUrlProvider.GetApplicationUrl() + "/Courses";
    }

    //Elements
    private IWebElement searchBar => _driver.FindElement(By.XPath("//*[@id=\"searchForm\"]/input[1]"));
    private IWebElement submitSearch => _driver.FindElement(By.Id("searchSubmitButton"));
}
