using System;
using System.Linq;
using AyfaCare.Core.Models;
using Xunit;

namespace AyfaCare.Core.Tests;

public class DoctorTests
{
    private static readonly DateTime Day = new DateTime(2025, 5, 12);

    [Fact]
    public void AddSlot_RejectsOverlappingSlot()
    {
        var doctor = new Doctor { Id = 7, FullName = "Naledi Mokoena" };
        doctor.AddSlot(new TimeSlot(Day, TimeSpan.FromHours(9), TimeSpan.FromHours(10)));

        Assert.Throws<InvalidOperationException>(() =>
            doctor.AddSlot(new TimeSlot(Day, new TimeSpan(9, 30, 0), new TimeSpan(10, 30, 0))));
    }

    [Fact]
    public void AddSlot_AssignsDoctorId()
    {
        var doctor = new Doctor { Id = 7 };
        var slot = new TimeSlot(Day, TimeSpan.FromHours(9), TimeSpan.FromHours(10));
        doctor.AddSlot(slot);
        Assert.Equal(7, slot.DoctorId);
    }

    [Fact]
    public void AvailableSlotsOn_ReturnsOnlyOpenSlotsForThatDay_InOrder()
    {
        var doctor = new Doctor { Id = 1 };
        var late = new TimeSlot(Day, TimeSpan.FromHours(14), TimeSpan.FromHours(15));
        var early = new TimeSlot(Day, TimeSpan.FromHours(8), TimeSpan.FromHours(9));
        var booked = new TimeSlot(Day, TimeSpan.FromHours(10), TimeSpan.FromHours(11));
        var otherDay = new TimeSlot(Day.AddDays(1), TimeSpan.FromHours(8), TimeSpan.FromHours(9));
        doctor.AddSlot(late);
        doctor.AddSlot(early);
        doctor.AddSlot(booked);
        doctor.AddSlot(otherDay);
        booked.TryBook();

        var result = doctor.AvailableSlotsOn(Day).ToList();

        Assert.Equal(new[] { early, late }, result);
    }

    [Fact]
    public void DisplayName_AddsTitle()
    {
        Assert.Equal("Dr. Sipho Dlamini", new Doctor { FullName = "Sipho Dlamini" }.DisplayName);
    }
}
