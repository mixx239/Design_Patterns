using Itmo.ObjectOrientedProgramming.Lab1.PhysicalQuantities;
using Itmo.ObjectOrientedProgramming.Lab1.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class OrdinarySegment : IRouteSegment
{
    private readonly Force zeroForce = new Force(0);

    public Distance Length { get; }

    public OrdinarySegment(Distance length)
    {
        Length = length;
    }

    public SegmentPassResult TryPass(Train train) => train.TryPass(zeroForce, Length);
}