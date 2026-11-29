namespace Content.Shared._DV.Janitor.Constants;

public static class JanitorRequestConstants
{
    public enum Command
    {
        Request,
        Dismiss,
        Toggle,
        Light,
        Query
    };

    // Department field for various commands
    public const string Department = "department";

    // State field used by light command
    public const string State = "state";

    // Reponse field used by query command
    public const string Response = "response";

    // Payload field used by query command
    public const string Payload = "payload";
}
