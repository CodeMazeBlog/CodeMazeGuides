using AccessModifiersInCsharp;
using AnotherAssembly;

namespace Tests
{
    public class Test
    {
        [Fact]
        public void GivenPublicMemberThenAllAccessibleFromOutside()
        {
            var calculator = new Calculator();
            calculator.Value = 100;

            var expected = 101;
            var actual = calculator.IncrementValue(calculator.Value);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void GivenClassWithPrivateMemberThenOnlyPublicAccessibleFromOutside()
        {
            var bankAccount = new BankAccount();
            bankAccount.Deposit(1000);
            bankAccount.Withdraw(600);

            var expected = 400;
            var actual = bankAccount.GetBalance();

            Assert.Equal(expected, actual);

        }

        [Fact]
        public void GivenClassWithProtectedMemberThenOnlyPublicAccessibleFromOutside()
        {
            var shape = new TestShape(20, 60);

            var expected = 1200;
            var actual = shape.GetArea();

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void GivenProtectedInternalMemberThenAccessibleInDerivedClassFromAnotherAssembly()
        {
            var logger = new DerivedLogger();

            var actual = logger.LogMessageFromDerivedClass("This is a message");

            Assert.StartsWith("Derived Log: Logged at ", actual);
            Assert.EndsWith(", Message: This is a message", actual);
        }

        [Fact]
        public void GivenPrivateProtectedMembersThenAccessibleInDerivedClassFromSameAssembly()
        {
            var manager = new Manager();

            var expected = "Manager Details: Employee ID: 1, Name: Jacob, Salary: 90000";
            var actual = manager.GetEmployeeDetails();

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void GivenPrivateProtectedMembersThenDerivedClassFromAnotherAssemblyCannotSetThem()
        {
            var manager = new ExternalManager();

            var expected = "ExternalManager Details: Employee ID: 0, Name: , Salary: 0";
            var actual = manager.GetEmployeeDetails();

            Assert.Equal(expected, actual);
        }
    }
}