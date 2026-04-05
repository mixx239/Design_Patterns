using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandParserFactories;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class ParserTests
{
    [Fact]
    public void DisconnectCommand_Success()
    {
        // Arrange
        string commandText = "disconnect";
        var tokenizer = new CommandTokenizer();
        ICommandParserLink parser = new CommandParserFactory().Create();

        // Act
        TokenizerResult tokenizerResult = tokenizer.Tokenize(commandText);

        // Assert
        Assert.IsType<TokenizerResult.Success>(tokenizerResult);

        // Act
        ParseResult parseResult = parser.Parse(((TokenizerResult.Success)tokenizerResult).Iterator);

        // Assert
        Assert.IsType<ParseResult.Success>(parseResult);
        Assert.IsType<DisconnectCommand>(((ParseResult.Success)parseResult).Builder.Build());
    }

    [Fact]
    public void FalseCommand_Success()
    {
        // Arrange
        string commandText = "hihihaha";
        var tokenizer = new CommandTokenizer();
        ICommandParserLink parser = new CommandParserFactory().Create();

        // Act
        TokenizerResult tokenizerResult = tokenizer.Tokenize(commandText);

        // Assert
        Assert.IsType<TokenizerResult.Success>(tokenizerResult);

        // Act
        ParseResult parseResult = parser.Parse(((TokenizerResult.Success)tokenizerResult).Iterator);

        // Assert
        Assert.IsType<ParseResult.Failure>(parseResult);
    }

    [Fact]
    public void ShowFileWithArgsAndFlags_Success()
    {
        // Arrange
        string commandText = "file show file.txt -m console";
        var tokenizer = new CommandTokenizer();
        ICommandParserLink parser = new CommandParserFactory().Create();

        // Act
        TokenizerResult tokenizerResult = tokenizer.Tokenize(commandText);

        // Assert
        Assert.IsType<TokenizerResult.Success>(tokenizerResult);

        // Act
        ParseResult parseResult = parser.Parse(((TokenizerResult.Success)tokenizerResult).Iterator);

        // Assert
        Assert.IsType<ParseResult.Success>(parseResult);
        Assert.IsType<FileShowCommand>(((ParseResult.Success)parseResult).Builder.Build());
    }

    [Fact]
    public void FileMoveWithoutDestPath_Success()
    {
        // Arrange
        string commandText = "file move file.txt";
        var tokenizer = new CommandTokenizer();
        ICommandParserLink parser = new CommandParserFactory().Create();

        // Act
        TokenizerResult tokenizerResult = tokenizer.Tokenize(commandText);

        // Assert
        Assert.IsType<TokenizerResult.Success>(tokenizerResult);

        // Act
        ParseResult parseResult = parser.Parse(((TokenizerResult.Success)tokenizerResult).Iterator);

        // Assert
        Assert.IsType<ParseResult.Failure>(parseResult);
    }

    [Fact]
    public void FileDelete_Success_FileNameWithWhitespace()
    {
        // Arrange
        string commandText = "file delete \"file name.txt\"";
        var tokenizer = new CommandTokenizer();
        ICommandParserLink parser = new CommandParserFactory().Create();

        // Act
        TokenizerResult tokenizerResult = tokenizer.Tokenize(commandText);

        // Assert
        Assert.IsType<TokenizerResult.Success>(tokenizerResult);

        // Act
        ParseResult parseResult = parser.Parse(((TokenizerResult.Success)tokenizerResult).Iterator);

        // Assert
        Assert.IsType<ParseResult.Success>(parseResult);
        Assert.IsType<FileDeleteCommand>(((ParseResult.Success)parseResult).Builder.Build());
    }
}