try
{
    throw new NotImplementedException();
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex.Message);

    return 1;
}
