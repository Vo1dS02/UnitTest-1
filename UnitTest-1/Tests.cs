using System;
using Xunit;

namespace ChessExample.Tests;

public class CheckerBoardPositionTests
{
    [Theory]
    [InlineData(1, 1, 'A', "A1")]
    [InlineData(8, 8, 'H', "H8")]
    [InlineData(4, 5, 'D', "D5")]
    public void Constructor_ValidCoordinates_CreatesCorrectInstance(byte x, byte y, char expectedLetter, string expectedString)
    {
        var position = new CheckerBoardPosition(x, y);
        
        Assert.Equal(x, position.X);
        Assert.Equal(y, position.Y);
        Assert.Equal(expectedLetter, position.XLetter);
        Assert.Equal(expectedString, position.ToString());
    }

    [Theory]
    [InlineData(0, 1, "x")]
    [InlineData(9, 1, "x")]
    [InlineData(1, 0, "y")]
    [InlineData(1, 9, "y")]
    public void Constructor_InvalidCoordinates_ThrowsArgumentOutOfRangeException(byte x, byte y, string expectedParamName)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new CheckerBoardPosition(x, y));
        Assert.Equal(expectedParamName, exception.ParamName);
    }

    [Theory]
    [InlineData("A1", 1, 1)]
    [InlineData("H8", 8, 8)]
    [InlineData("D4", 4, 4)]
    public void Parse_ValidString_ReturnsCorrectPosition(string input, byte expectedX, byte expectedY)
    {
        var position = CheckerBoardPosition.Parse(input, null);
        
        Assert.Equal(expectedX, position.X);
        Assert.Equal(expectedY, position.Y);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("A")]
    [InlineData("9")]
    [InlineData("A0")]
    [InlineData("I1")]
    [InlineData("a1")]
    [InlineData("A11")]
    public void Parse_InvalidString_ThrowsFormatException(string input)
    {
        Assert.Throws<FormatException>(() => CheckerBoardPosition.Parse(input!, null));
    }

    [Theory]
    [InlineData("A1", true)]
    [InlineData("H8", true)]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("I1", false)]
    [InlineData("A9", false)]
    public void TryParse_VariousInputs_ReturnsExpectedResult(string input, bool expectedSuccess)
    {
        var success = CheckerBoardPosition.TryParse(input, null, out var result);
        
        Assert.Equal(expectedSuccess, success);
        if (expectedSuccess)
            Assert.NotNull(result);
        else
            Assert.Null(result);
    }

    [Fact]
    public void TryParse_ValidInput_ReturnsCorrectPosition()
    {
        var success = CheckerBoardPosition.TryParse("E5", null, out var result);
        
        Assert.True(success);
        Assert.Equal(5, result!.X);
        Assert.Equal(5, result.Y);
        Assert.Equal('E', result.XLetter);
    }

    [Fact]
    public void RoundTrip_ParseToString_CreatesSamePosition()
    {
        var original = new CheckerBoardPosition(3, 7);
        var roundTripped = CheckerBoardPosition.Parse(original.ToString(), null);
        
        Assert.Equal(original.X, roundTripped.X);
        Assert.Equal(original.Y, roundTripped.Y);
    }

    [Fact]
    public void Properties_AreReadOnly()
    {
        var type = typeof(CheckerBoardPosition);
        
        Assert.False(type.GetProperty("X")!.CanWrite);
        Assert.False(type.GetProperty("Y")!.CanWrite);
        Assert.False(type.GetProperty("XLetter")!.CanWrite);
    }
}