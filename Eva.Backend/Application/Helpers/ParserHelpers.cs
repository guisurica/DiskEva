namespace Eva.Backend.Application.Helpers;

public static class ParserHelper
{
    public static string RawCommandDelete => "delete";
    public static string RawCommandCreate => "create";
    public static string RawCommandUndo => "undo";
    public static string RawCommandStash => "stash";
    public static string RawCommandCommit => "commit";
    
    public static List<string> AllowedCommands => new()
    {
        "delete",
        "create",
        "undo",
        "stash",
        "commit"
    };

    public static char SyntaxSplitter => ';';

    public static List<char> InvalidChars = new()
    {
        '|',
        '>',
        '<',
        '\\',
        '/',
        '&',
        '(',
        ')',
        '-',
        '_',
        '+',
        '=',
        '@',
        '#',
        '!',
        '*',
        '%',
        ':',
        '.',
        ',',
        '?'
    };

    
}