using System;
using AyfaCare.Core.Models;
using Xunit;

namespace AyfaCare.Core.Tests;

public class TimeSlotTests
{
    private static readonly DateTime Day = new DateTime(2025, 5, 12);

    private static TimeSlot Slot(int startHour, int endHour, DateTime? day = null) =>
        new TimeSlot(day ?? Day, TimeSpan.FromHours(startHour), TimeSpan.FromHours(endHour));

    [Fact]
    public void Constructor_Rejects_EndBeforeStart()
    {
        Assert.Throws<ArgumentException>(() => Slot(10, 9));
    }

    [Fact]
    public void Constructor_Rejects_ZeroLengthSlot()
    {
        Assert.Throws<ArgumentException>(() => Slot(10, 10));
    }

    [Theory]
    [InlineData(9, 10, 9, 10, true)]   // identical
    [InlineData(9, 11, 10, 12, true)]  // partial overlap
    [InlineData(9, 12, 10, 11, true)]  // containment
    [InlineData(9, 10, 10, 11, false)] // back to back is fine
    [InlineData(9, 10, 11, 12, false)] // gap
    public void Overlaps_DetectsIntersectingTimes(int s1, int e1, int s2, int e2, bool expected)
    {
        Assert.Equal(expected, Slot(s1, e1).Overlaps(Slot(s2, e2)));
        Assert.Equal(expected, Slot(s2, e2).Overlaps(Slot(s1, e1)));
    }

    [Fact]
    public void Overlaps_IsFalse_OnDifferentDays()
    {
        Assert.False(Slot(9, 10).Overlaps(Slot(9, 10, Day.AddDays(1))));
    }

    [Fact]
    public void TryBook_SucceedsOnce_ThenFails()
    {
        var slot = Slot(9, 10);
        Assert.True(slot.TryBook());
        Assert.Equal(SlotStatus.Booked, slot.Status);
        Assert.False(slot.TryBook());
    }

    [Fact]
    public void Release_MakesBookedSlotAvailableAgain()
    {
        var slot = Slot(9, 10);
        slot.TryBook();
        slot.Release();
        Assert.True(slot.IsAvailable);
    }

    [Fact]
    public void Release_DoesNotReopenUnavailableSlot()
    {
        var slot = new TimeSlot(Day, TimeSpan.FromHours(9), TimeSpan.FromHours(10), SlotStatus.Unavailable);
        slot.Release();
        Assert.Equal(SlotStatus.Unavailable, slot.Status);
    }

    [Fact]
    public void ToString_IsReadable()
    {
        Assert.Equal("2025-05-12 09:00-10:30",
            new TimeSlot(Day, new TimeSpan(9, 0, 0), new TimeSpan(10, 30, 0)).ToString());
    }
}
