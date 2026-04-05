namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalQuantities;

public class Acceleration
{
    public double Value { get; }

    public Acceleration(double value)
    {
        Value = value;
    }

    public Acceleration(Force force, Mass mass)
    {
        Value = force.Value / mass.Value;
    }
}