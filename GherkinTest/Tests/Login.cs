namespace GherkinTest;

public class Login
{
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
    public bool CheckCredentials()
    {
        switch (_username)
        {
            case "admin":
                if (_password == "admin123") return true;
                else return false;
            case "user":
                if (_password == "user123") return true;
                else return false;
            default:
                return false;
        } 
    }
}