using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Contexts;
using Itmo.ObjectOrientedProgramming.Lab4.Core.PathNormalizers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Visitor;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Formatting;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.IO;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandParserFactories;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class Program
{
    public static void Main()
    {
        var input = new ConsoleInput();
        var output = new ConsoleOutput();
        var tokenizer = new CommandTokenizer();
        TreeFormattingSymbols treeFormattingSymbols = new TreeFormattingSymbolsDirector().Direct().Build();
        ICommandParserLink parser = new CommandParserFactory().Create();
        var pathNormalizer = new PathNormalizer();
        var context = new Context(output, treeFormattingSymbols, pathNormalizer);

        while (true)
        {
            output.WriteLine(">");

            TokenizerResult tokenizerResult = tokenizer.Tokenize(input.ReadLine());
            if (tokenizerResult is TokenizerResult.Failure tokenizerFailure)
            {
                output.WriteLine(tokenizerFailure.Error);
                continue;
            }

            TokenIterator iterator = ((TokenizerResult.Success)tokenizerResult).Iterator;
            ParseResult parseResult = parser.Parse(iterator);

            if (parseResult is ParseResult.Failure parseFailure)
            {
                output.WriteLine(parseFailure.Error);
                continue;
            }

            ICommandBuilder commandBuilder = ((ParseResult.Success)parseResult).Builder;
            ICommand command = commandBuilder.Build();

            CommandResult commandResult = context.InvokeCommand(command);

            if (commandResult is CommandResult.Failure commandFailure)
            {
                output.WriteLine(commandFailure.Error);
            }
        }
    }
}