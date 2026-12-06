namespace SwitchVsIfElsePerformanceTests.Examples;

public static class ControlFlowExamples
{
    public static string DescribeWithIfElse(int variable)
    {
        if (variable == 1)
        {
            return "First case";
        }
        else if (variable == 2)
        {
            return "Second case";
        }
        else
        {
            return "Default case";
        }
    }

    public static string DescribeWithSwitch(int variable)
    {
        switch (variable)
        {
            case 1:
                return "First case";
            case 2:
                return "Second case";
            default:
                return "Default case";
        }
    }

    public static string DescribeWithSwitchExpression(int variable) => variable switch
    {
        1 => "First case",
        2 => "Second case",
        _ => "Default case",
    };
}
