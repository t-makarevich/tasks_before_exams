using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace PracticeSoftwareTestingTask;

public class FilterSortCart : PageTest
{
    [SetUp]
    public async Task GoToWebsite()
    {
        await Page.GotoAsync("https://practicesoftwaretesting.com/");
    }

    [Test]
    public async Task SearchByBrand()
    {
        await Page.GetByRole(AriaRole.Checkbox, new() {Name = "MightyCraft Hardware"}).CheckAsync();
    }
}
