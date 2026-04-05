using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileCopy;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileDelete;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileMove;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileRename;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.FileCommands.FileShow;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.SystemCommands.Connect;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.SystemCommands.Disconnect;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.TreeComands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.TreeComands.TreeGoto;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.Commands.TreeComands.TreeList;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandParserFactories;

public class CommandParserFactory : ICommandParserFactory
{
    public ICommandParserLink Create()
    {
        var fileShowFlagParsers = new List<IFlagParser> { new FileShowModeFlagParser(new FileShowModeFlagValueParserLink()) };
        var fileShowFlagsLink = new FlagsParserLink(fileShowFlagParsers);

        var treeListFlagParsers = new List<IFlagParser> { new TreeListDepthFlagParser() };
        var treeListFlagsLink = new FlagsParserLink(treeListFlagParsers);

        var connectFlagParsers = new List<IFlagParser> { new ConnectModeFlagParser(new ConnectModeFlagValueParserLink()) };
        var connectFlagsLink = new FlagsParserLink(connectFlagParsers);

        ICommandParserLink fileChain =
            new FileShowCommandLink(new FileShowPathParameterLink().AddNext(fileShowFlagsLink))
                .AddNext(new FileDeleteCommandLink(new FileDeletePathParameterLink()))
                .AddNext(new FileRenameCommandLink(
                    new FileRenamePathParameterLink().AddNext(new FileRenameNameParameterLink())))
                .AddNext(new FileCopyCommandLink(
                    new FileCopySourcePathParameterLink().AddNext(new FileCopyDestinationPathParameterLink())))
                .AddNext(new FileMoveCommandLink(
                    new FileMoveSourcePathParameterLink().AddNext(new FileMoveDestinationPathParameterLink())))
                .AddNext(new UnknownTokenLink());

        ICommandParserLink treeChain =
            new TreeListCommandLink(treeListFlagsLink)
                .AddNext(new TreeGotoCommandLink(new TreeGotoPathParameterLink()))
                .AddNext(new UnknownTokenLink());

        return new ConnectCommandLink(new ConnectAddressParameterLink().AddNext(connectFlagsLink))
            .AddNext(new DisconnectCommandLink())
            .AddNext(new FileCommandsLink(fileChain))
            .AddNext(new TreeCommandsLink(treeChain))
            .AddNext(new UnknownTokenLink());
    }
}