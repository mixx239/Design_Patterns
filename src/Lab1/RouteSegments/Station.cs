using Itmo.ObjectOrientedProgramming.Lab1.PhysicalQuantities;
using Itmo.ObjectOrientedProgramming.Lab1.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class Station : IRouteSegment
{
    public Speed MaxSpeed { get; }

    public Time StopTime { get; }

    public Station(Speed maxSpeed, Time stopTime)
    {
        MaxSpeed = maxSpeed;
        StopTime = stopTime;
    }

    public SegmentPassResult TryPass(Train train)
    {
        if (train.Speed > MaxSpeed)
            return new SegmentPassResult.Fail();
        return new SegmentPassResult.Success(StopTime);
    }
}