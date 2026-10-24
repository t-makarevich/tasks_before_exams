using Microsoft.Playwright.NUnit;
using Microsoft.Playwright;
using NUnit.Framework;

//namespace PlaywrightTest;
[TestFixture]
public class Tests : PageTest
{
    const string messageAfterButton = "You successfully clicked an alert";

    [SetUp]
    public async Task OpenMainPage()
    {
        await Page.GotoAsync("https://the-internet.herokuapp.com/");
    }

    [Test]
    public async Task AlertHandling()
    {
        await Page.GetByRole(AriaRole.Link, new() {Name ="JavaScript Alerts"}).ClickAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Click for JS Alert" }).ClickAsync();
        Assert.That(await Page.GetByText(messageAfterButton).IsVisibleAsync());
    }
}

/* public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void Test1()
    {
        Assert.Pass();
    }
} */
