namespace Itmo.ObjectOrientedProgramming.Lab2.Alerts;

public class BeepAlert : IAlert
{
    public void Notify()
    {
        Console.Beep();
    }
}