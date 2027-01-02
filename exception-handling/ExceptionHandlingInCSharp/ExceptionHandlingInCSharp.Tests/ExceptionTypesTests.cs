using ExceptionHandlingInCSharp.Exceptions;
using ExceptionHandlingInCSharp.Services;

namespace ExceptionHandlingInCSharp.Tests;

public class ExceptionTypesTests
{
    [TestCase(0)]
    [TestCase(1000)]
    public void GivenAnIdOutsideTheRange_WhenGettingById_ShouldThrowInvalidUserIdException(int id)
    {
        var exception = Assert.Throws<InvalidUserIdException>(() => new UserService().GetById(id));

        Assert.That(exception!.Message, Is.EqualTo($"User Id {id} is not between 1 and 999."));
    }

    [Test]
    public void GivenAMissingUser_WhenGettingById_ShouldThrowInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => new UserService().GetById(100));
    }

    [Test]
    public void GivenAMissingUser_WhenFindingById_ShouldReturnNull()
    {
        Assert.That(new UserService().FindById(100), Is.Null);
    }

    [Test]
    public void GivenAnInnerException_WhenCreatingTheCustomException_ShouldKeepIt()
    {
        var inner = new FormatException("Not a number.");

        var exception = new InvalidUserIdException("Bad user Id.", inner);

        Assert.That(exception.InnerException, Is.SameAs(inner));
    }

    [Test]
    public void GivenAnException_WhenTheGlobalHandlerRuns_ShouldWriteItsMessage()
    {
        var originalOutput = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);

        try
        {
            var args = new UnhandledExceptionEventArgs(new InvalidOperationException("Test failure"), true);
            GlobalExceptionHandler.HandleException(this, args);
        }
        finally
        {
            Console.SetOut(originalOutput);
        }

        Assert.That(writer.ToString(),
            Does.Contain("Global Exception Handler caught an exception: Test failure"));
    }
}
