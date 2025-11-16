﻿using ELearningUI.AutomationTest.Pages;
using ELearningUI.AutomationTests.Fixtures;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Extensions.Ordering;
namespace ELearningUI.AutomationTest.Auth;

[Collection("Visitor Tests")]
public class RegisterTests 
{
    private readonly IWebDriver _driver;
    private readonly string username;
    private readonly string password;
    public RegisterTests(BaseUserFixture fixture)
    {
        _driver = fixture.Driver;
        username = fixture.username;
        password = fixture.password;

    }

    [Fact, Order(1)]
    public void Register_WithValidCredentials_ShouldSeeRegisterSuccessfulMessage()
    {
        var registerPage = new RegisterPage(_driver);
        registerPage.Navigate();

        ////Arrange credentials
        string email = username + "@example.com";
        //Action
        registerPage.FillForm(username, password, password, email);
        registerPage.SubmitForm();

        //Wait for the success toast to appear
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
        var toast = wait.Until(driver =>
            driver.FindElement(By.CssSelector(".toast.toast-success .toast-message")));

        //Assert the message content
        Assert.Contains("Created account successfully", toast.Text);
        //Assert URL
        string expectedURL = "Auth/Login";
        Assert.Contains(expectedURL, _driver.Url);
    }

    [Fact]
    public void Register_WithExistedUsername_UsernameExistedErrorMessage()
    {
        var registerPage = new RegisterPage(_driver);
        registerPage.Navigate();

        ////Arrange credentials
        string email = username + "123@example.com";
        //Action
        registerPage.FillForm(username, password, password, email);
        registerPage.SubmitForm();

        //Wait for the success toast to appear
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
        var toast = wait.Until(driver =>
            driver.FindElement(By.CssSelector(".toast.toast-error .toast-message")));

        //Assert the message content
        string errorMessage = $"Failed to create user: Username '{username}' is already taken.";
        Assert.Contains(errorMessage, toast.Text);
        //Assert URL
        string expectedURL = "Auth/Register";
        Assert.Contains(expectedURL, _driver.Url);
    }

    [Fact]
    public void Register_WithExistedEmail_EmailExistedErrorMessage()
    {
        var registerPage = new RegisterPage(_driver);
        registerPage.Navigate();

        ////Arrange credentials
        string email = username + "@example.com";
        //Action
        registerPage.FillForm(username + "123123", password, password, email);
        registerPage.SubmitForm();

        //Wait for the success toast to appear
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
        var toast = wait.Until(driver =>
            driver.FindElement(By.CssSelector(".toast.toast-error .toast-message")));

        //Assert the message content
        string errorMessage = $"Failed to create user: Email '{email}' is already taken.";
        Assert.Contains(errorMessage, toast.Text);
        //Assert URL
        string expectedURL = "Auth/Register";
        Assert.Contains(expectedURL, _driver.Url);
    }

    [Fact]
    public void Register_WithExistedUsernameAndEmail_UserExistedErrorMessage()
    {
        var registerPage = new RegisterPage(_driver);
        registerPage.Navigate();

        string email = username + "@example.com";
        //Action
        registerPage.FillForm(username, password, password, email);
        registerPage.SubmitForm();

        //Wait for the success toast to appear
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
        var toast = wait.Until(driver =>
            driver.FindElement(By.CssSelector(".toast.toast-error .toast-message")));

        //Assert the message content
        string errorMessage = $"Failed to create user: Username '{username}' is already taken.; Email '{email}' is already taken.";
        Assert.Contains(errorMessage, toast.Text);
        //Assert URL
        string expectedURL = "Auth/Register";
        Assert.Contains(expectedURL, _driver.Url);
    }
}