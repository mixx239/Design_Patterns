namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalQuantities;

public class Force
{
    public double Value { get; }

    public Force(double value)
    {
        Value = value;
    }

    public static bool operator >(Force lhs, Force rhs) => lhs.Value > rhs.Value;

    public static bool operator <(Force lhs, Force rhs) => lhs.Value < rhs.Value;

    public bool Equals(Force other) => Value == other.Value;
}