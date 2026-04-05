using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class FilterRecipient : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly Importance _minImportance;

    public FilterRecipient(IRecipient recipient, Importance minImportance)
    {
        _recipient = recipient;
        _minImportance = minImportance;
    }

    public void Receive(Message message)
    {
        if (message.Importance >= _minImportance)
        {
            _recipient.Receive(message);
        }
    }
}