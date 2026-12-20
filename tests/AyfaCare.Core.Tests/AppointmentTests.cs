using System;
using AyfaCare.Core.Models;
using Xunit;

namespace AyfaCare.Core.Tests;

public class AppointmentTests
{
    [Fact]
    public void NewAppointment_IsPending()
    {
        Assert.Equal(AppointmentStatus.Pending, new Appointment().Status);
    }

    [Fact]
    public void Accept_MovesPendingToAccepted()
    {
        var a = new Appointment();
        a.Accept();
        Assert.Equal(AppointmentStatus.Accepted, a.Status);
    }

    [Fact]
    public void Decline_MovesPendingToDeclined()
    {
        var a = new Appointment();
        a.Decline();
        Assert.Equal(AppointmentStatus.Declined, a.Status);
        Assert.False(a.IsOpen);
    }

    [Fact]
    public void Accept_Throws_WhenAlreadyDeclined()
    {
        var a = new Appointment(AppointmentStatus.Declined);
        Assert.Throws<InvalidOperationException>(() => a.Accept());
    }

    [Fact]
    public void Cancel_IsAllowedForAcceptedAppointment()
    {
        var a = new Appointment(AppointmentStatus.Accepted);
        a.Cancel();
        Assert.Equal(AppointmentStatus.Cancelled, a.Status);
    }

    [Fact]
    public void Cancel_Throws_WhenAlreadyCancelled()
    {
        var a = new Appointment(AppointmentStatus.Cancelled);
        Assert.Throws<InvalidOperationException>(() => a.Cancel());
    }
}
