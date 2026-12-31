using ExceptionHandlingInCSharp;
using ExceptionHandlingInCSharp.Exceptions;

AppDomain.CurrentDomain.UnhandledException += GlobalExceptionHandler.HandleException;

foreach (var id in new[] { 1, 0, 1000, 100 })
{
    var result = SampleRunner.GetUserById(id);
    Console.WriteLine($"{id}: {(result.IsSuccessful ? "Success" : result.ErrorMessage)}");
}
