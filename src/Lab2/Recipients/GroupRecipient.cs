using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class GroupRecipient : IRecipient
{
    private readonly List<IRecipient> recipients = new List<IRecipient>();

    public void AddRecipient(IRecipient recipient)
    {
        recipients.Add(recipient);
    }

    public void RemoveRecipient(IRecipient recipient)
    {
        recipients.Remove(recipient);
    }

    public void Receive(Message message)
    {
        foreach (IRecipient recipient in recipients)
        {
            recipient.Receive(message);
        }
    }
}