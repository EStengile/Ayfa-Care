using System;
using AyfaCare.Core.Models;
using AyfaCare.Core.Validation;
using Xunit;

namespace AyfaCare.Core.Tests;

public class InputValidatorTests
{
    [Theory]
    [InlineData("thandi@example.com", true)]
    [InlineData("  thandi@example.co.za ", true)]
    [InlineData("thandi@example", false)]
    [InlineData("thandi.example.com", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValidEmail(string email, bool expected) =>
        Assert.Equal(expected, InputValidator.IsValidEmail(email));

    [Theory]
    [InlineData("0821234567", true)]
    [InlineData("082 123 4567", true)]
    [InlineData("+27821234567", true)]
    [InlineData("082-123-4567", true)]
    [InlineData("12345", false)]
    [InlineData("08212345678", false)]
    [InlineData("phone", false)]
    [InlineData(null, false)]
    public void IsValidPhone(string phone, bool expected) =>
        Assert.Equal(expected, InputValidator.IsValidPhone(phone));

    [Theory]
    [InlineData("Passw0rd", true)]
    [InlineData("password", false)]
    [InlineData("PASSWORD1", false)]
    [InlineData("Pass1", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsStrongPassword(string password, bool expected) =>
        Assert.Equal(expected, InputValidator.IsStrongPassword(password));

    [Fact]
    public void PasswordProblems_ListsEveryMissingRule()
    {
        Assert.Equal(3, InputValidator.PasswordProblems("abc").Count); // too short, no upper, no digit
    }

    [Fact]
    public void IsValidDateOfBirth_RejectsFutureAndImplausibleDates()
    {
        var today = new DateTime(2025, 5, 1);
        Assert.True(InputValidator.IsValidDateOfBirth(new DateTime(2000, 1, 1), today));
        Assert.False(InputValidator.IsValidDateOfBirth(today.AddDays(1), today));
        Assert.False(InputValidator.IsValidDateOfBirth(new DateTime(1800, 1, 1), today));
    }

    [Fact]
    public void Patient_AgeOn_AccountsForBirthdayNotYetReached()
    {
        var p = new Patient { DateOfBirth = new DateTime(2000, 6, 15) };
        Assert.Equal(24, p.AgeOn(new DateTime(2025, 6, 14)));
        Assert.Equal(25, p.AgeOn(new DateTime(2025, 6, 15)));
    }
}
