using Microsoft.Playwright;

//namespace PlaywrightTest;
var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
{
    Headless = false
});

var page = await browser.NewPageAsync();
await page.GotoAsync("https://playwright.dev");

Console.WriteLine("Browser launched successfully!");
await browser.CloseAsync();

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
