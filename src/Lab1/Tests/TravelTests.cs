using Itmo.ObjectOrientedProgramming.Lab1.PhysicalQuantities;
using Itmo.ObjectOrientedProgramming.Lab1.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class TravelTests
{
    [Fact]
    public void PowerSegment_OrdinarySegment_Success_Speed_less_MaxSpeed()
    {
        // Arrange
        var train = new Train(new Mass(50000), new Speed(0), new Acceleration(0), new Force(20000), new Time(10));
        var route = new Route(
            new List<IRouteSegment>
            {
                new PowerSegment(new Distance(1000), new Force(10000)),
                new OrdinarySegment(new Distance(2000)),
            },
            new Speed(100));

        // Act
        RoutePassResult result = route.TryPass(train);

        // Assert
        Assert.IsType<RoutePassResult.Success>(result);
    }

    [Fact]
    public void PowerSegment_OrdinarySegment_Fail_Speed_greater_MaxSpeed()
    {
        // Arrange
        var train = new Train(new Mass(60000), new Speed(0), new Acceleration(0), new Force(20000), new Time(10));
        var route = new Route(
            new List<IRouteSegment>
            {
                new PowerSegment(new Distance(2000), new Force(15000)),
                new OrdinarySegment(new Distance(1000)),
            },
            new Speed(30));

        // Act
        RoutePassResult result = route.TryPass(train);

        // Assert
        Assert.IsType<RoutePassResult.Fail>(result);
    }

    [Fact]
    public void PowerSegment_OrdinarySegment_Station_Success_Speed_less_MaxSpeed()
    {
        // Arrange
        var train = new Train(new Mass(70000), new Speed(0), new Acceleration(0), new Force(20000), new Time(5));
        var route = new Route(
            new List<IRouteSegment>
            {
                new PowerSegment(new Distance(1000), new Force(10000)),
                new OrdinarySegment(new Distance(1000)),
                new Station(new Speed(30), new Time(60)),
                new OrdinarySegment(new Distance(1000)),
            },
            new Speed(50));

        // Act
        RoutePassResult result = route.TryPass(train);

        // Assert
        Assert.IsType<RoutePassResult.Success>(result);
    }

    [Fact]
    public void PowerSegment_Station_OrdinarySegment_Fail_Speed_greater_StationMaxSpeed()
    {
        // Arrange
        var train = new Train(new Mass(40000), new Speed(0), new Acceleration(0), new Force(20000), new Time(10));
        var route = new Route(
            new List<IRouteSegment>
            {
                new PowerSegment(new Distance(2000), new Force(20000)),
                new Station(new Speed(20), new Time(60)),
                new OrdinarySegment(new Distance(1000)),
            },
            new Speed(50));

        // Act
        RoutePassResult result = route.TryPass(train);

        // Assert
        Assert.IsType<RoutePassResult.Fail>(result);
    }

    [Fact]
    public void PowerSegment_Station_OrdinarySegment_Fail_Speed_greater_MaxSpeed()
    {
        // Arrange
        var train = new Train(new Mass(30000), new Speed(0), new Acceleration(0), new Force(20000), new Time(1));
        var route = new Route(
            new List<IRouteSegment>
            {
                new PowerSegment(new Distance(2000), new Force(15000)),
                new Station(new Speed(50), new Time(60)),
                new OrdinarySegment(new Distance(1000)),
            },
            new Speed(40));

        // Act
        RoutePassResult result = route.TryPass(train);

        // Assert
        Assert.IsType<RoutePassResult.Fail>(result);
    }

    [Fact]
    public void PowerSegment_SlowingPowerSegment_Success_Speed_greater_StationMaxSpeed()
    {
        // Arrange
        var train = new Train(new Mass(40000), new Speed(0), new Acceleration(0), new Force(20000), new Time(1));
        var route = new Route(
            new List<IRouteSegment>
            {
                new PowerSegment(new Distance(2000), new Force(15000)),
                new OrdinarySegment(new Distance(1000)),
                new PowerSegment(new Distance(1500), new Force(-10000)),
                new Station(new Speed(30), new Time(60)),
                new OrdinarySegment(new Distance(1000)),
                new PowerSegment(new Distance(2000), new Force(18000)),
                new OrdinarySegment(new Distance(5000)),
                new PowerSegment(new Distance(1500), new Force(-20000)),
            },
            new Speed(40));

        // Act
        RoutePassResult result = route.TryPass(train);

        // Assert
        Assert.IsType<RoutePassResult.Success>(result);
    }

    [Fact]
    public void OrdinarySegment_Fail_Speed_Speed_is_Zero()
    {
        // Arrange
        var train = new Train(new Mass(40000), new Speed(0), new Acceleration(0), new Force(20000), new Time(1));
        var route = new Route(
            new List<IRouteSegment>
            {
                new OrdinarySegment(new Distance(5000)),
            },
            new Speed(100));

        // Act
        RoutePassResult result = route.TryPass(train);

        // Assert
        Assert.IsType<RoutePassResult.Fail>(result);
    }

    [Fact]
    public void PowerSegment_SlowingPowerSegment_Fail_Speed_is_negative()
    {
        // Arrange
        var train = new Train(new Mass(239000), new Speed(0), new Acceleration(0), new Force(23900), new Time(1));
        var route = new Route(
            new List<IRouteSegment>
            {
                new PowerSegment(new Distance(1000), new Force(10000)),
                new PowerSegment(new Distance(1000), new Force(-20000)),
            },
            new Speed(100));

        // Act
        RoutePassResult result = route.TryPass(train);

        // Assert
        Assert.IsType<RoutePassResult.Fail>(result);
    }
}