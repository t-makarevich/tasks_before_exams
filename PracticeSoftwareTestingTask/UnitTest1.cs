using System.Globalization;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using Microsoft.VisualBasic;
using NUnit.Framework.Internal;

namespace PracticeSoftwareTestingTask;
/// <summary>
/// 
/// Goals of task: 
/// - open website, 
/// - filter items by Brand "MightyCraft Hardware",
/// - sort by price from lowest to highest
/// - open the first sorted item
/// - add the item to cart
/// - open cart
/// - increase the quantity of the item to 3
/// 
/// </summary>
public class FilterSortCart : PageTest
{
    [SetUp]
    public async Task GoToWebsite()
    {
        await Page.GotoAsync("https://practicesoftwaretesting.com/");
        
    }

    [Test]
    public async Task FilterSortAddToCartTest()
    {
        await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

        await Expect(Page.GetByRole(AriaRole.Checkbox, new() {Name = "MightyCraft Hardware"})).ToBeVisibleAsync();
        await Page.GetByRole(AriaRole.Checkbox, new() {Name = "MightyCraft Hardware"}).CheckAsync();
        
        await Page.GetByRole(AriaRole.Combobox, new() {Name = "sort"}).SelectOptionAsync("Price (Low - High)");

        await Expect(Page.Locator("[data-test = 'sorting_completed']")).ToBeVisibleAsync(); //I think finally I found the correct waiting \0/

        var sortedItems = Page.Locator("[data-test='product-price']");
        int sortedItemsCount = await sortedItems.CountAsync();

        List<decimal> itemPrices = new List<decimal>();
        for (int i = 0; i < sortedItemsCount; i++)
        {
            string textPrice = (await sortedItems.Nth(i).TextContentAsync()).Trim('$');
            decimal price = decimal.Parse(textPrice, CultureInfo.InvariantCulture);

            itemPrices.Add(price);
        }

        Assert.That(itemPrices, Is.Ordered.Ascending);

        await sortedItems.First.ClickAsync();
        await Expect(Page.GetByLabel("unit-price")).ToContainTextAsync(itemPrices[0].ToString(CultureInfo.InvariantCulture));

        await Page.GetByRole(AriaRole.Button, new() {Name = "Add to cart"}).ClickAsync();
        await Expect(Page.GetByText("Product added to shopping cart.")).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() {Name = "Cart"})).ToContainTextAsync("1");

        await Page.GetByRole(AriaRole.Link, new() {Name = "Cart"}).ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Button, new() {Name = "Proceed to checkout"})).ToBeVisibleAsync();
        
        decimal oneItemPrice = decimal.Parse((await Page.Locator("[data-test='product-price']").TextContentAsync()).Trim('$'), CultureInfo.InvariantCulture);
        var totalPrice = 3 * oneItemPrice;
        await Page.GetByRole(AriaRole.Spinbutton, new() {Name = "Quantity for"}).FillAsync("3");
        await Expect(Page.Locator("[data-test='line-price']")).ToContainTextAsync(totalPrice.ToString(CultureInfo.InvariantCulture));
    }
}
