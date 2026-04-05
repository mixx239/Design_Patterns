using Itmo.ObjectOrientedProgramming.Lab2.Alerts;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class AlertRecipient : IRecipient
{
    private readonly IRecipient _recipient;

    private readonly IAlert _alert;

    private readonly string[] _suspiciousWords;

    public AlertRecipient(IRecipient recipient, IAlert alert, IEnumerable<string> suspiciousWords)
    {
        _recipient = recipient;
        _alert = alert;
        _suspiciousWords = suspiciousWords.ToArray();
    }

    public void Receive(Message message)
    {
        string text = message.Title + " " + message.Body;

        foreach (string word in _suspiciousWords)
        {
            if (text.Contains(word, StringComparison.OrdinalIgnoreCase))
            {
                _alert.Notify();
                _recipient.Receive(message);
                return;
            }
        }

        _recipient.Receive(message);
    }
}