using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Users;

public class User
{
    public string Name { get; }

    private readonly List<UserMessage> incomingMessages = new List<UserMessage>();

    public User(string name)
    {
        Name = name;
    }

    public void AddNewMessage(Message message)
    {
        incomingMessages.Add(new UserMessage(message));
    }

    public MarkAsReadResult MarkAsRead(Message message)
    {
        UserMessage? userMessage = incomingMessages.Find(v => ReferenceEquals(v.Message, message));
        if (userMessage is null)
        {
            return new MarkAsReadResult.Fail();
        }

        return userMessage.MarkAsRead();
    }

    public IReadOnlyList<UserMessage> IncomingMessages =>
        incomingMessages;
}