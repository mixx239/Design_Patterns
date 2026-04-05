namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalQuantities;

public class Speed
{
    public double Value { get; }

    public Speed(double value)
    {
        Value = value;
    }

    public Speed(Acceleration acceleration, Time time)
    {
        Value = acceleration.Value * time.Seconds;
    }

    public static Speed operator +(Speed lhs, Speed rhs) => new Speed(lhs.Value + rhs.Value);

    public static bool operator >(Speed lhs, Speed rhs) => lhs.Value > rhs.Value;

    public static bool operator <(Speed lhs, Speed rhs) => lhs.Value < rhs.Value;

    public bool Equals(Speed other) => Value == other.Value;
}