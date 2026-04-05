using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.ResultTypes;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;

public class CommandTokenizer : ICommandTokenizer
{
    public TokenizerResult Tokenize(string text)
    {
        var tokens = new List<string>();

        var builder = new StringBuilder();

        bool inQuotes = false;

        foreach (char c in text)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (!inQuotes && c == ' ')
            {
                if (builder.Length > 0)
                {
                    tokens.Add(builder.ToString());
                    builder.Clear();
                }
            }
            else
            {
                builder.Append(c);
            }
        }

        if (inQuotes)
        {
            return new TokenizerResult.Failure("Unclosed quote");
        }

        if (builder.Length > 0)
        {
            tokens.Add(builder.ToString());
        }

        if (tokens.Count == 0)
        {
            return new TokenizerResult.Failure("Empty command");
        }

        return new TokenizerResult.Success(new TokenIterator(tokens));
    }
}