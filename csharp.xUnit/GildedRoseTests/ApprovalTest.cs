using GildedRose.Domain.Entities;
using GildedRoseKata;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Moq;

using VerifyXunit;

using Xunit;
using Gildedrose.Application.Interfaces;

namespace GildedRoseTests;

public class ApprovalTest
{
    Mock<IUpdateInventoryService> mockHandler = new Mock<IUpdateInventoryService>();

    [Fact]
    public Task Foo()
    {
        Item[] items = { new Item { Name = "foo", SellIn = 0, Quality = 0 } };
        mockHandler.Setup(h => h.UpdateInventoryAsync()).Callback(() =>
        {
            items[0].SellIn = -1;
            items[0].Quality = 0;
        });
        //GildedRose app = new GildedRose(items);
        //app.UpdateQuality();
        
        return Verifier.Verify(items);
    }
    
    [Fact]
    public Task ThirtyDays()
    {
        var fakeoutput = new StringBuilder();
        Console.SetOut(new StringWriter(fakeoutput));
        Console.SetIn(new StringReader($"a{Environment.NewLine}"));

        Program.Main(new string[] { "30" });
        var output = fakeoutput.ToString();

        return Verifier.Verify(output);
    }
}