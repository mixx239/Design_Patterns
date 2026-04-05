namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalQuantities;

public class Distance
{
    public double Value { get; }

    public Distance(double value)
    {
        if (Value < 0)
            throw new ArgumentException("Distance  must be >= 0");

        Value = value;
    }

    public Distance(Speed speed, Time time)
    {
        if (speed.Value < 0)
            throw new ArgumentException("Distance  must be >= 0");

        Value = speed.Value * time.Seconds;
    }

    public static Distance operator +(Distance lhs, Distance rhs) => new Distance(lhs.Value + rhs.Value);

    public static bool operator >(Distance lhs, Distance rhs) => lhs.Value > rhs.Value;

    public static bool operator <(Distance lhs, Distance rhs) => lhs.Value < rhs.Value;
}