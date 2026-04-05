namespace Itmo.ObjectOrientedProgramming.Lab2.Messages;

public class Message
{
    public string Title { get; }

    public string Body { get; }

    public Importance Importance { get; }

    public Message(string title, string body, Importance importance)
    {
        Title = title;
        Body = body;
        Importance = importance;
    }
}