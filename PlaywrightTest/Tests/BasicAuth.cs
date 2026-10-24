using Microsoft.Playwright.NUnit;
using Microsoft.Playwright;

[TestFixture]
public class BasicAuth : PageTest
{
    const string successMessage = "Congratulations!";
    public override BrowserNewContextOptions ContextOptions() //how to remember that whaaaaaaaaat T.T
    {
        return new BrowserNewContextOptions()
        {
            HttpCredentials = new HttpCredentials
            {
                Username = "admin",
                Password = "admin"
            }
        };
}

    [SetUp]
    public async Task Setup()
    {
        await Page.GotoAsync("https://the-internet.herokuapp.com/");
    }

    [Test]
    public async Task BasicAuthSuccess()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Basic Auth" }).ClickAsync();
        Assert.That(await Page.GetByText(successMessage).IsVisibleAsync());
    }
}