using AccessModifiersInCsharp;

namespace AnotherAssembly
{
    public class ExternalManager : Employee
    {
        public override string GetEmployeeDetails()
        {
            // error CS0103: private protected members stay inside their own assembly
            //EmployeeId = 3;
            //Name = "David";
            //Salary = 80000;

            return $"ExternalManager Details: {base.GetEmployeeDetails()}";
        }
    }
}
