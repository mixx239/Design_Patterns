using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class InMemoryArchiver : IArchiver
{
    private readonly List<Message> messages = new List<Message>();

    public void Save(Message message)
    {
        messages.Add(message);
    }

    public IReadOnlyList<Message> Messages => messages;
}