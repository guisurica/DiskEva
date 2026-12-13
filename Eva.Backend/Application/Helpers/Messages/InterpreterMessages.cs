namespace Eva.Backend.Application.Helpers.Messages;

internal static class InterpreterMessages
{
    internal static string ErrorWhileCreatingFolder => $"{ErrorWhileStringPiece} creating folder. Folder already exists: Try another path";
    internal static string InvalidArgument => $"{ArgumentIsInvalidStringPiece} Try pass a valid path as an argument. i.e: {FolderPathExample}";


    private static string FolderPathExample => "C\\some\\valid\\path";
    private static string ArgumentIsInvalidStringPiece = "Argument is invalid.";
    private static string ErrorWhileStringPiece = "Error while";

}