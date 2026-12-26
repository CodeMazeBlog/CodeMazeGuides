using DifferentTypesOfCommentsInCSharp;

// Gravity 9.81 meters per second squared
const double GRAVITY = 9.81;

// TODO: Instead of a constant, ask the user for the time
var time = 5; // time of falling is 5 seconds

/*
  To calculate the speed at which the object will hit the floor,
  we have to use the simple formula:
  speed = gravity * time of falling
*/
var speed = GRAVITY * time;
Console.WriteLine($"Speed after {time} seconds is {speed:F2} m/s");

for (int number = 0; number <= 15; number++)
{
    var result = SingleLineComments.Factorial(number);
    Console.WriteLine($"Factorial of {number,3} is {result,14}");
}

CommentingPractices.PrintMessagesWithBadComments();
CommentingPractices.PrintMessagesWithoutComments();
Console.WriteLine($"Rounded amount is {CommentingPractices.RoundInvoiceAmount()}");
