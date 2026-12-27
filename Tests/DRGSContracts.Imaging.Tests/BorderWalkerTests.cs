using DRGSContracts.Imaging;
using ImageMagick;
using ImageMagick.Colors;

namespace Imaging.Tests;

public class BorderWalkerTests
{
    private const int WalkStartX = 1187;
    private const int WalkStartY = 236;
    private static readonly IMagickColor<byte> BorderColor = new ColorRGB(209, 124, 36).ToMagickColor();
    private static readonly Percentage WalkTolerance = new(5);

    [Test]
    [Arguments("01", 719)]
    [Arguments("02", 719)]
    [Arguments("03", 671)]
    [Arguments("04", 879)]
    [Arguments("05", 703)]
    [Arguments("06", 703)]
    [Arguments("07", 703)]
    [Arguments("08", 791)]
    [Arguments("09", 751)]
    [Arguments("10", 863)]
    public async Task Test_FindBottomEdge_Normal(string resourceName, int expectedY)
    {
        await using var stream = GetResourceStream(resourceName);

        await Assert.That(stream).IsNotNull().Because($"Expected embedded resource '{resourceName}' not found.");
        
        using var img = new MagickImage(stream);
        
        int actualY = BorderWalker.FindBottomEdge(img, WalkStartX, WalkStartY, BorderColor, WalkTolerance);
        await Assert.That(actualY).IsEqualTo(expectedY);
    }

    [Test]
    public async Task Test_FindBottomEdge_OutOfBounds()
    {
        await using var stream = GetResourceStream("oob");
        
        await Assert.That(stream).IsNotNull().Because($"Expected embedded resource 'oob' not found.");
        
        using var img = new MagickImage(stream); 
        
        Assert.Throws<IndexOutOfRangeException>(() => { BorderWalker.FindBottomEdge(img, WalkStartX, WalkStartY, BorderColor, WalkTolerance); });
    }

    [Test]
    public async Task Test_FindBottomEdge_InvalidStartingColor()
    {
        await using var stream = GetResourceStream("invalid_start");
    
        await Assert.That(stream).IsNotNull().Because($"Expected embedded resource 'invalid_start' not found.");

        using var img = new MagickImage(stream);
        Assert.Throws<InvalidOperationException>(() => { BorderWalker.FindBottomEdge(img, WalkStartX, WalkStartY, BorderColor, WalkTolerance); });
    }

    [Test]
    public Task Test_FindBottomEdge_NullImage()
    {
        Assert.Throws<ArgumentNullException>(() => { _ = BorderWalker.FindBottomEdge(null, WalkStartX, WalkStartY, BorderColor, WalkTolerance); });
        return Task.CompletedTask;
    }

    [Test]
    [Arguments(-1, 0)]
    [Arguments(15, 0)]
    [Arguments(0, -1)]
    [Arguments(0, 15)]
    public Task Test_FindBottomEdge_ArgumentOutOfRange(int startX, int startY)
    {
        var img = new MagickImage(MagickColors.Black, 10, 10);
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = BorderWalker.FindBottomEdge(img, startX, startY, BorderColor, WalkTolerance); });
        return Task.CompletedTask;
    }
    
    [Test]
    public Task Test_GetColorForPixel_NullPixelColor()
    {
        var nullPixelMock = Mock.Of<IPixel<byte>>();
        nullPixelMock.ToColor().Returns((IMagickColor<byte>?)null);
        
        var pixelsMock = Mock.Of<IPixelCollection<byte>>();
        pixelsMock.GetPixel(Any<int>(), Any<int>()).Returns(nullPixelMock.Object);
        
        Assert.Throws<InvalidOperationException>(() => BorderWalker.GetColorForPixel(pixelsMock.Object, 0, 0));
        return Task.CompletedTask;
    }

    [Test]
    public Task Test_GetColorForPixel_NullPixel()
    {
        var pixelsMock = Mock.Of<IPixelCollection<byte>>();
        pixelsMock.GetPixel(Any<int>(), Any<int>()).Returns((IPixel<byte>)null);
        
        Assert.Throws<InvalidOperationException>(() => BorderWalker.GetColorForPixel(pixelsMock.Object, 0, 0));
        return Task.CompletedTask;
    }

    private static Stream GetResourceStream(string imageName) => Base.GetResourceStream("BorderWalk", imageName);

}