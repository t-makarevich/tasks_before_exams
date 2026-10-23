namespace AI_test_NUnit;

public class LoginPage
{
    private readonly LoginService _loginService = new LoginService();
    private string? _username;
    private string? _password;

    public void EnterUsername(string username)
    {
        _username = username;
    }
    public void EnterPassword(string password)
    {
        _password = password;
    }
    public bool ClickLoginButton()
    {
        return _loginService.Login(_username, _password);
    }
}
