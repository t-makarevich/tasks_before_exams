using System.Globalization;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using Microsoft.VisualBasic;
using NUnit.Framework.Internal;

namespace PracticeSoftwareTestingTask;

public class FilterSortCart : PageTest
{
    [SetUp]
    public async Task GoToWebsite()
    {
        await Page.GotoAsync("https://practicesoftwaretesting.com/");
        await Page.GetByRole(AriaRole.Link, new() {Name = "Practice Software Testing - Toolshop"}).IsVisibleAsync();
    }

    [Test]
    public async Task FilterSortAddToCartTest()
    {
        //Since page is dynamic, the option is not always there
        var MightyCraftSorting = await Page.GetByRole(AriaRole.Checkbox, new() {Name = "MightyCraft Hardware"}).IsVisibleAsync();
        if (MightyCraftSorting)
        {
            await Page.GetByRole(AriaRole.Checkbox, new() {Name = "MightyCraft Hardware"}).CheckAsync();
        } else
        {
            Console.WriteLine("MighyCraft Hardware tools are unavailable");
        }

        await Page.GetByRole(AriaRole.Combobox, new() {Name = "sort"}).SelectOptionAsync("Price (Low - High)");

        await Page.WaitForResponseAsync("https://api.practicesoftwaretesting.com/products"); //attempt to improve the waiting, but I can't be sure yet if it works like I expect it to...
        var sortedItems = Page.Locator("[data-test='product-price']");
        int sortedItemsCount = await sortedItems.CountAsync();
        //Console.WriteLine(sortedItemsCount); //check if I used the correct locator

        List<decimal> itemPrices = new List<decimal>();
        for (int i = 0; i < sortedItemsCount; i++)
        {
            string textPrice = (await sortedItems.Nth(i).TextContentAsync()).Trim('$');
            decimal price = decimal.Parse(textPrice, CultureInfo.InvariantCulture);

            itemPrices.Add(price);
        }

        //for debugging purposes
        /* foreach (var price in itemPrices)
        {
            Console.WriteLine(price);
        }  */

        Assert.That(itemPrices, Is.Ordered.Ascending);
        /* for (int j = 0; j < itemPrices.Count; j++)
        {
            if (j != itemPrices.Count - 1)
            {
                if (itemPrices[j] > itemPrices[j+1])
                {
                    Assert.Fail("Items are not sorted correctly.");
                }
            }
        } */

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
