using AI_test_NUnit;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using NUnit.Framework.Internal;

public class LoginTests
{
    private LoginPage _loginPage; //can be more generalized by creating a class Page? and then assigning loginPage to the object
    [SetUp] 
    public void Initialization()
    {
       _loginPage = new LoginPage();
    }

    [TestCase("admin", "admin123", ExpectedResult = true)] //[TestCase("tesxt", "text", true)]
    [TestCase("user", "user123", ExpectedResult = true)]
    [TestCase("", "user123", ExpectedResult = false)]
    [TestCase("user", "", ExpectedResult = false)]
    public bool CheckPassword(string username, string password) //
    {
        _loginPage.EnterUsername(username);
        _loginPage.EnterPassword(password);
        //Console.WriteLine($"{username} + {password}"); //double check what is going on here
        return _loginPage.ClickLoginButton();
    }

    //same tests but with TestCaseSource
    private static IEnumerable<TestCaseData> TestCases()
    {
        yield return new TestCaseData("bestBoy", "woofwoof", true).SetName("Best Boy account");
        yield return new TestCaseData("OneHero", "NeverDies", true).SetName("Hero account");
        yield return new TestCaseData("bestBoy", "meowmeow", false).SetCategory("Negative check");
        yield return new TestCaseData("OneHero", "neverdies", false).SetCategory("Negative check");
    }
    
    [TestCaseSource(nameof(TestCases))]
    public void CheckMorePasswords(string username, string password, bool expected)
    {
        _loginPage.EnterUsername(username);
        _loginPage.EnterPassword(password);

        Assert.That(_loginPage.ClickLoginButton(), Is.EqualTo(expected));
    }


    [TearDown]
    public void TearDown()
    {
        _loginPage = null; //attempt to clear stuff. Not sure if it would work in this test case
        GC.Collect();
    }
}