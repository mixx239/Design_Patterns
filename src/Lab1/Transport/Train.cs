using Itmo.ObjectOrientedProgramming.Lab1.PhysicalQuantities;
using Itmo.ObjectOrientedProgramming.Lab1.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab1.Transport;

public class Train
{
    public Mass Mass { get; }

    public Speed Speed { get; private set; }

    public Acceleration Acceleration { get; private set; }

    public Force MaxForce { get; }

    public Time Precision { get; }

    public Train(Mass mass, Speed speed, Acceleration acceleration, Force maxForce, Time precision)
    {
        Mass = mass;
        Speed = speed;
        Acceleration = acceleration;
        MaxForce = maxForce;
        Precision = precision;
    }

    public SegmentPassResult TryPass(Force force, Distance distance)
    {
        if (Math.Abs(force.Value) > Math.Abs(MaxForce.Value))
            return new SegmentPassResult.Fail();
        if (force.Equals(new Force(0)) && Speed.Equals(new Speed(0)))
            return new SegmentPassResult.Fail();

        var travelTime = new Time(0);
        var travelDistance = new Distance(0);
        Acceleration = new Acceleration(force, Mass);

        while (travelDistance < distance)
        {
            Speed = Speed + new Speed(Acceleration, Precision);
            if (Speed < new Speed(0))
                return new SegmentPassResult.Fail();

            travelDistance = travelDistance + new Distance(Speed, Precision);
            travelTime = travelTime + Precision;
        }

        return new SegmentPassResult.Success(travelTime);
    }
}