using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Contexts;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ConnectionStates;

public class DisconnectedState : IConnectionState
{
    public CommandResult InvokeCommand(ICommand command, Context context)
    {
        if (command is ConnectCommand)
        {
            return command.Execute(context);
        }

        return new CommandResult.Failure("Not connected");
    }
}