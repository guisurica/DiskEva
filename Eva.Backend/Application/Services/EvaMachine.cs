using Eva.Backend.Application.Enumerators;

namespace Eva.Backend.Application.Services;

public static class EvaMachine
{
    public static EvaState CurrentState { get; private set; }

    static EvaMachine()
    {
        CurrentState = EvaState.READING_REQUEST;
    }

    public static EvaState GetState() => CurrentState;

    public static void ChangeState(EvaState newState)
    {
        Console.WriteLine($"Eva Machine | Changing state to: {newState.ToString()}");
        CurrentState = newState;
    } 
}