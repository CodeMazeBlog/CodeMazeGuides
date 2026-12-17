namespace DetectKeyPressInCSharp
{
    public class ConsoleApp
    {
        private readonly IConsoleService _consoleService;

        public ConsoleApp(IConsoleService consoleService)
        {
            _consoleService = consoleService;
        }

        public void ReadKeyUse()
        {
            for (int i = 0; i < 2; i++)
            {
                _consoleService.WriteLine("Press any key to continue...");
                var keyInfo = _consoleService.ReadKey();
                _consoleService.WriteLine("\nYou pressed: " + keyInfo.Key);
            }
            _consoleService.WriteLine("Process stopped");
            _consoleService.ReadKey();
        }

        public void KeyAvailableUse()
        {
            do
            {   
                _consoleService.WriteLine("Press 'x' to stop!");
                Thread.Sleep(10);
                _consoleService.Clear();
            } while (!(_consoleService.KeyAvailable && _consoleService.ReadKey(true).Key == ConsoleKey.X));
            _consoleService.WriteLine("Process stopped");
        }

        public void ModifierKeysUse()
        {
            _consoleService.WriteLine("Press any key combination, or Esc to stop");

            ConsoleKeyInfo keyInfo;
            do
            {
                keyInfo = _consoleService.ReadKey(true);
                _consoleService.WriteLine("You pressed: " + DescribeKey(keyInfo));
            } while (keyInfo.Key != ConsoleKey.Escape);
        }

        public static string DescribeKey(ConsoleKeyInfo keyInfo)
        {
            if (keyInfo.Modifiers == ConsoleModifiers.None)
            {
                return keyInfo.Key.ToString();
            }

            var modifiers = keyInfo.Modifiers.ToString().Replace(", ", "+");

            return $"{modifiers}+{keyInfo.Key}";
        }

        public void PressAnyKeyToContinue()
        {
            if (_consoleService.IsInputRedirected)
            {
                return;
            }

            _consoleService.WriteLine("Press any key to continue...");
            _consoleService.ReadKey(true);
        }
    }
}
