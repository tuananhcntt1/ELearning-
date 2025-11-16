using ELearningUI.AutomationTests.Utils;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningUI.AutomationTests.Pages;

public class LoginPage
{
    private readonly IWebDriver _driver;
    private readonly string _url;

    public LoginPage(IWebDriver driver)
    {
        _driver = driver;
        _url = LocalHostUrlProvider.GetApplicationUrl() + "/Auth/Login";
    }

    //Elements 
    private IWebElement UsernameInputField => _driver.FindElement(By.Id("UserName"));
    private IWebElement PasswordInputField => _driver.FindElement(By.Id("Password"));
    private IWebElement ForgotButton => _driver.FindElement(By.XPath("//*[@id=\"login-form\"]/div[3]/div/div/a"));
    private IWebElement SignInButton => _driver.FindElement(By.Id("login-button"));
    private IWebElement SignUpButton => _driver.FindElement(By.XPath("//*[@id=\"login-form\"]/div[4]/div/div[3]/a"));
    
    //Actions
    public void Navigate() => _driver.Navigate().GoToUrl(_url);
    public void Login(string? username, string? password)
    {
        UsernameInputField.SendKeys(username == null ? "" : username);
        PasswordInputField.SendKeys(password == null ? "" : password);
        LoginButtonClick();
    }
    public void LoginButtonClick() => SignInButton.Click();
    public void Register() => SignUpButton.Click();
    public void ForgotPassword() => ForgotButton.Click();
    public void Logout()
    {
        var dash = _driver.FindElement(By.XPath("/html/body/div[2]/div[2]/div/nav/div/div/div/div"));
        dash.Click();
        var LogoutBtn = _driver.FindElement(By.XPath("/html/body/div[2]/div[2]/div/nav/div/div/div/div/label/section/div/form/button"));
        LogoutBtn.Click();
    }

}
