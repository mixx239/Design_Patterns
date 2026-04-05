namespace Itmo.ObjectOrientedProgramming.Lab3.BaseParameters;

public record struct Damage
{
    public int Value { get; private set; }

    public Damage(int value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Damage cannot be negative");
        }

        Value = value;
    }

    public static Damage operator +(Damage left, Damage right)
    {
        left.Value += right.Value;
        return left;
    }

    public static bool operator >(Damage left, Damage right) => left.Value > right.Value;

    public static bool operator <(Damage left, Damage right) => left.Value < right.Value;
}