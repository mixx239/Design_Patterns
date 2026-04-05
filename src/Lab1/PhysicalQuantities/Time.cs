namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalQuantities;

public class Time
{
    public double Seconds { get; }

    public Time(double seconds)
    {
        if (seconds < 0)
            throw new ArgumentException("Time must be >= 0");

        Seconds = seconds;
    }

    public static Time operator +(Time lhs, Time rhs) => new Time(lhs.Seconds + rhs.Seconds);
}