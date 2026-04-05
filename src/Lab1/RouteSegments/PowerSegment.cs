using Itmo.ObjectOrientedProgramming.Lab1.PhysicalQuantities;
using Itmo.ObjectOrientedProgramming.Lab1.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class PowerSegment : IRouteSegment
{
    public Distance Length { get; }

    public Force Force { get; }

    public PowerSegment(Distance length, Force force)
    {
        Length = length;
        Force = force;
    }

    public SegmentPassResult TryPass(Train train) => train.TryPass(Force, Length);
}