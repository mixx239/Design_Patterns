namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalQuantities;

public class Mass
{
    public double Value { get; }

    public Mass(double value)
    {
        if (value <= 0)
            throw new ArgumentException("Mass must be > 0");

        Value = value;
    }
}