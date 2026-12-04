using Reqnroll;
namespace GherkinTest.StepDefinitions;

[Binding]
public class LoginStepDefinitions
{   
    Login login = new Login();
    private bool _loginResult;
    //private string _username;
    //private string _password;
    
    [Given("username is {string}")]
    public void GivenUsernameIs(string username)
    {
        login.EnterUsername(username);
        //_username = username;
    }
    
    [Given("password is {string}")]
    public void GivenPasswordIs(string password)
    {
        login.EnterPassword(password);
        //_password = password;
    }
    
    [When("credentials are entered")]
    public void WhenCredentialsAreEntered()
    {
        /* login.EnterUsername(_username);
        login.EnterPassword(_password); */
        _loginResult = login.CheckCredentials();
    }

    [Then("login is {string}")]
    public void ThenLoginIsSuccessful(string successful)
    {
        string credentialsMatch = _loginResult.ToString().ToLower();
        Assert.That(credentialsMatch, Is.EqualTo(successful.ToLower()));
    }
}