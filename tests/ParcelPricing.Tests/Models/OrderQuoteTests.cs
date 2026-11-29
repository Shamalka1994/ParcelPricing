using ParcelPricing.Models;

namespace ParcelPricing.Tests.Models;

public class OrderQuoteTests
{
    [Fact]
    public void GivenNullItems_WhenCreatingOrderQuote_ThenThrowsArgumentNullException()
    {
        IReadOnlyList<ParcelLineItem> items = null!;

        var act = () => new OrderQuote(items, []);

        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public void GivenNullItems_WhenCopyingOrderQuoteWith_ThenThrowsArgumentNullException()
    {
        var quote = new OrderQuote([], []);

        var act = () => quote with { Items = null! };

        Assert.Throws<ArgumentNullException>(act);
    }
}
