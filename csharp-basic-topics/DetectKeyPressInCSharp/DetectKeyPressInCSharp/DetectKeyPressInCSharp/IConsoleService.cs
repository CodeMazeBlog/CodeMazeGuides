namespace DetectKeyPressInCSharp
{
    public interface IConsoleService
    {
        void WriteLine(string message);
        ConsoleKeyInfo ReadKey(bool intercept = false);
        bool KeyAvailable { get; }
        bool IsInputRedirected { get; }
        void Clear();
    }

}
