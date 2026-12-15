using System.Diagnostics;
using Eva.Backend.Application.DTOs;
using Eva.Backend.Application.Enumerators;
using Eva.Backend.Application.Responses;
using Eva.Backend.Application.Services;
using Eva.Backend.Domain.Entities;

EvaState evaState = EvaMachine.GetState();
Result<RequestParsedDTO> result = null;

string request = string.Empty;

Console.WriteLine("Eva | Starting in debug mode");
Console.WriteLine("Warning -> Starting application in debug mode, shows to you a bunch of messages. Use it if only necessary");

Tree tree = Tree.Create("C:\\Projetos\\DiskEva");

tree.PrintTree();

// while(evaState != EvaState.ENDING_APPLICATION)
// {
//     evaState = EvaMachine.GetState();
//     Console.WriteLine(">>> ");

//     Console.WriteLine($"Eva Machine | Current State: {evaState.ToString()}");

//     switch(evaState)
//     {
//         case EvaState.READING_REQUEST:
//             request = Console.ReadLine()!;
//             EvaMachine.ChangeState(EvaState.PARSING_REQUEST);
//             break;

//         case EvaState.PARSING_REQUEST:
//             result = EvaParser.Parse(request);
//             if (result.Type == ResultType.FAILED)
//             {
//                 Console.WriteLine(result.Message);
//                 EvaMachine.ChangeState(EvaState.ENDING_APPLICATION);
//                 break;
//             }

//             EvaMachine.ChangeState(EvaState.EXECUTING_COMMAND);
//             break;

//         case EvaState.EXECUTING_COMMAND:
//             if (result != null)
//             {
//                 EvaInterpreter.Execute(result.ResultObject.Command, result.ResultObject.Argument);
//             }

//             break;
//     };
// }
