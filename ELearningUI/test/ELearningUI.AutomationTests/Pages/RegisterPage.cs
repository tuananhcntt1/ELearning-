using OpenQA.Selenium;

namespace ELearningUI.AutomationTest.Pages;

public class RegisterPage
{
    private readonly IWebDriver _driver;
    private readonly string _url;

    public RegisterPage(IWebDriver driver)
    {
        _driver = driver;
        _url = AutomationTests.Utils.LocalHostUrlProvider.GetApplicationUrl() + "/Auth/Register";
    }

    //Elements
    private IWebElement UsernameInputField => _driver.FindElement(By.Id("Username"));
    private IWebElement PasswordInputField => _driver.FindElement(By.Id("Password"));
    private IWebElement EmailInputField => _driver.FindElement(By.Id("Email"));
    private IWebElement ConfirmPasswordInputField =>
            _driver.FindElement(By.Id("ConfirmPassword"));
    ////*[@id="ConfirmPassword"]
    private IWebElement RegisterButton =>
        _driver.FindElement(By.XPath("/html/body/div[3]/main/div/div/div/div[2]/div/form/div[5]/div/div[1]/button"));

    //Page actions 
    public void Navigate() => _driver.Navigate().GoToUrl(_url);

    public void FillForm(string? username, string? password,string? confirmPassword, string? email)
    {
        UsernameInputField.SendKeys(username == null ? "" : username);
        EmailInputField.SendKeys(email == null ? "" : email);
        PasswordInputField.SendKeys(password == null ? "" : password);
        ConfirmPasswordInputField.SendKeys(confirmPassword== null ? "" : confirmPassword);
    }

    public void SubmitForm() => RegisterButton.Click();

}
