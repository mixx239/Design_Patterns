namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser.CommandTokenizers;

public class TokenIterator
{
    private readonly IReadOnlyList<string> _tokens;
    private int _index;

    public TokenIterator(IReadOnlyList<string> tokens)
    {
        _tokens = tokens;
    }

    public bool MoveNext()
    {
        _index++;
        return _index < _tokens.Count;
    }

    public string Current()
    {
        if (_index < _tokens.Count)
        {
            return _tokens[_index];
        }

        throw new IndexOutOfRangeException("Token index out of range");
    }

    public bool IsCurrentEqual(string token)
    {
        if (_index < _tokens.Count)
        {
            return string.Equals(token, _tokens[_index], StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    public bool IsEnd()
    {
        return _index >= _tokens.Count;
    }
}