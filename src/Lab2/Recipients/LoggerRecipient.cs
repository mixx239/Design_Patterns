using Itmo.ObjectOrientedProgramming.Lab2.Loggers;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class LoggerRecipient : IRecipient
{
    private readonly ILogger _logger;
    private readonly IRecipient _recipient;

    public LoggerRecipient(ILogger logger, IRecipient recipient)
    {
        _logger = logger;
        _recipient = recipient;
    }

    public void Receive(Message message)
    {
        _logger.Log(message.Title);
        _recipient.Receive(message);
    }
}