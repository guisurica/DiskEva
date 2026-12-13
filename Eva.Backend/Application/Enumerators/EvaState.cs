namespace Eva.Backend.Application.Enumerators;

public enum EvaState
{
    READING_REQUEST = 1,
    PARSING_REQUEST = 2,
    EXECUTING_COMMAND = 3,
    ENDING_APPLICATION = 4,
    STASHING_TASKS
}