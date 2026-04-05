using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Contexts;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ConnectionStates;

public class ConnectedState : IConnectionState
{
    public CommandResult InvokeCommand(ICommand command, Context context)
    {
        if (command is ConnectCommand)
        {
            return new CommandResult.Failure("System already connected");
        }

        return command.Execute(context);
    }
}