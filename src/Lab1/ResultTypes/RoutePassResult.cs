using Itmo.ObjectOrientedProgramming.Lab1.PhysicalQuantities;

namespace Itmo.ObjectOrientedProgramming.Lab1.ResultTypes;

public abstract record RoutePassResult
{
    private RoutePassResult() { }

    public sealed record Success(Time TravelTime) : RoutePassResult;

    public sealed record Fail : RoutePassResult;
}