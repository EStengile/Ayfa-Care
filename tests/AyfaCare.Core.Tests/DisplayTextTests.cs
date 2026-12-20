using System;
using AyfaCare.Core.Formatting;
using Xunit;

namespace AyfaCare.Core.Tests;

public class DisplayTextTests
{
    [Theory]
    [InlineData("Lerato Khumalo", "LK")]
    [InlineData("pieter van wyk", "PW")]
    [InlineData("Sipho", "S")]
    [InlineData("  Ayesha   Patel ", "AP")]
    [InlineData("", "?")]
    [InlineData(null, "?")]
    public void Initials(string name, string expected) => Assert.Equal(expected, DisplayText.Initials(name));

    [Theory]
    [InlineData(7, "Good morning")]
    [InlineData(12, "Good afternoon")]
    [InlineData(16, "Good afternoon")]
    [InlineData(17, "Good evening")]
    public void Greeting_DependsOnHour(int hour, string expected) =>
        Assert.Equal(expected, DisplayText.Greeting(new DateTime(2026, 12, 21, hour, 0, 0)));

    [Fact]
    public void FirstName_ReturnsFirstWord() => Assert.Equal("Lerato", DisplayText.FirstName(" Lerato Khumalo"));

    [Fact]
    public void AvatarColour_IsStableAndInRange()
    {
        int colour = DisplayText.AvatarColour("Naledi Mokoena");
        Assert.InRange(colour, 1, 5);
        Assert.Equal(colour, DisplayText.AvatarColour("Naledi Mokoena"));
    }
}

public class RelativeDateTimeTests
{
    private static readonly DateTime Now = new DateTime(2026, 12, 21, 10, 0, 0);

    [Theory]
    [InlineData("2026-12-21 14:27", "Today at 14:27")]
    [InlineData("2026-12-20 16:05", "Yesterday at 16:05")]
    [InlineData("2026-12-22 09:00", "Tomorrow at 09:00")]
    [InlineData("2026-12-18 09:14", "18 Dec 2026 at 09:14")]
    public void RelativeDateTime_UsesFriendlyWords(string when, string expected) =>
        Assert.Equal(expected, DisplayText.RelativeDateTime(DateTime.Parse(when, System.Globalization.CultureInfo.InvariantCulture), Now));

    [Theory]
    [InlineData("Naledi Mokoena", "Mokoena")]
    [InlineData("Pieter van Wyk", "van Wyk")]
    [InlineData("Anna van der Merwe", "van der Merwe")]
    [InlineData("Sipho", "Sipho")]
    [InlineData("", "")]
    public void LastName(string name, string expected) => Assert.Equal(expected, DisplayText.LastName(name));
}
