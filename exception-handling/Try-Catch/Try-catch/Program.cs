using Try_Catch;

var setup = new TryCatchSampleSetup();

setup.MultipleCatchSetup();

setup.FinallySetup(10);
setup.FinallySetup(0);

setup.NestedCatchSetup(10);
setup.NestedCatchSetup(0);

setup.GeneralCatchSetup(0);
setup.GeneralCatchSetup(10);

setup.GeneralCatchSetupWithDefaultExceptionParameter(0);
setup.GeneralCatchSetupWithDefaultExceptionParameter(10);

foreach (var input in new[] { "42", "twelve", "99999999999" })
{
    try
    {
        Console.WriteLine(setup.ParseCounter(input));
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
    }
}

foreach (var index in new[] { 1, -1, 5 })
{
    try
    {
        Console.WriteLine(setup.ExceptionFilterSetup(["code", "maze"], index));
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
    }
}
