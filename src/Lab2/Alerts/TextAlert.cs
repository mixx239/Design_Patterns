namespace Itmo.ObjectOrientedProgramming.Lab2.Alerts;

public class TextAlert : IAlert
{
    public void Notify()
    {
        Console.WriteLine("Alert!");
    }
}