namespace Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;

public record struct Health
{
    public int Value { get; private set; }

    public Health(int value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Health cannot be negative");
        }

        Value = value;
    }

    public static Health operator -(Health left, Health right)
    {
        left.Value -= right.Value;
        return left;
    }

    public static Health operator +(Health left, Health right)
    {
        left.Value += right.Value;
        return left;
    }

    public static bool operator >(Health left, Health right) => left.Value > right.Value;

    public static bool operator <(Health left, Health right) => left.Value < right.Value;
}