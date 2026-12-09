using DetectKeyPressInCSharp;

ConsoleApp consoleApp = new(new ConsoleService());
consoleApp.ReadKeyUse();
consoleApp.KeyAvailableUse();
consoleApp.ModifierKeysUse();
consoleApp.PressAnyKeyToContinue();