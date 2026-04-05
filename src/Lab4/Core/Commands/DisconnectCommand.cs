using Itmo.ObjectOrientedProgramming.Lab4.Core.Contexts;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class DisconnectCommand : ICommand
{
    public CommandResult Execute(Context context)
    {
        context.Disconnect();
        return new CommandResult.Success();
    }
}