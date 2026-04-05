using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab2.Topics;

public class Topic
{
    public string Name { get; }

    private readonly List<IRecipient> recipients = new List<IRecipient>();

    public Topic(string name)
    {
        Name = name;
    }

    public void AddRecipient(IRecipient recipient)
    {
        recipients.Add(recipient);
    }

    public void RemoveRecipient(IRecipient recipient)
    {
        recipients.Remove(recipient);
    }

    public void SendMessage(Message message)
    {
        foreach (IRecipient recipient in recipients)
        {
            recipient.Receive(message);
        }
    }
}