using Itmo.ObjectOrientedProgramming.Lab1.PhysicalQuantities;
using Itmo.ObjectOrientedProgramming.Lab1.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class Route
{
    public IReadOnlyList<IRouteSegment> Segments { get; }

    public Speed FinalMaxSpeed { get; }

    public Route(IReadOnlyList<IRouteSegment> segments, Speed finalMaxSpeed)
    {
        Segments = segments;
        FinalMaxSpeed = finalMaxSpeed;
    }

    public RoutePassResult TryPass(Train train)
    {
        var totalTravelTime = new Time(0);

        foreach (IRouteSegment segment in Segments)
        {
            SegmentPassResult result = segment.TryPass(train);
            switch (result)
            {
                case SegmentPassResult.Success(var travelTime):
                    totalTravelTime = totalTravelTime + travelTime;
                    break;
                default:
                    return new RoutePassResult.Fail();
            }
        }

        if (train.Speed > FinalMaxSpeed)
            return new RoutePassResult.Fail();

        return new RoutePassResult.Success(totalTravelTime);
    }
}