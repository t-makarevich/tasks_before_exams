namespace AI_test_NUnit;

public class LoginService
{
    public bool Login(string? username, string? password)
    {
        switch (username)
        {
            case "admin":
                if (password == "admin123") return true;
                else return false;
            case "user":
                if (password == "user123") return true;
                else return false;
            case "bestBoy":
                if (password == "woofwoof") return true;
                else return false;
            case "OneHero":
                if (password == "NeverDies") return true;
                else return false;
            default:
                return false;
        }
    }
}