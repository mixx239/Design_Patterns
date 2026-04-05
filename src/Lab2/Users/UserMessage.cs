using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Users;

public class UserMessage
{
    public Message Message { get; }

    public bool IsRead { get; private set; }

    public MarkAsReadResult MarkAsRead()
    {
        if (IsRead)
        {
            return new MarkAsReadResult.Fail();
        }

        IsRead = true;
        return new MarkAsReadResult.Success();
    }

    public UserMessage(Message message)
    {
        Message = message;
        IsRead = false;
    }
}