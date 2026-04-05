using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Users;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class UserRecipient : IRecipient
{
    public User User { get; }

    public UserRecipient(User user)
    {
        User = user;
    }

    public void Receive(Message message)
    {
        User.AddNewMessage(message);
    }
}