using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;

public interface ICommandTokenizer
{
    TokenizerResult Tokenize(string text);
}