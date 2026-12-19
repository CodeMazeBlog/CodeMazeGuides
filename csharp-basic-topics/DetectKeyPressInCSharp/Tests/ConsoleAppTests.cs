using DetectKeyPressInCSharp;
using Moq;
using NUnit.Framework;

namespace Tests
{ 
    [TestFixture]
    public class ConsoleAppTests
    {
        private Mock<IConsoleService> _mockConsoleService;
        private ConsoleApp _app;

        [SetUp]
        public void Setup()
        {
            _mockConsoleService = new Mock<IConsoleService>();
            _app = new ConsoleApp(_mockConsoleService.Object);
        }

        [Test]
        public void WhenConsoleReadkey_ThenPrintCorrectMessage()
        {
            _mockConsoleService.SetupSequence(m => m.ReadKey(false))
                .Returns(new ConsoleKeyInfo('A', ConsoleKey.A, false, false, false))
                .Returns(new ConsoleKeyInfo('B', ConsoleKey.B, false, false, false));

            _app.ReadKeyUse();

            _mockConsoleService.Verify(m => m.WriteLine("Press any key to continue..."), Times.Exactly(2));
            _mockConsoleService.Verify(m => m.WriteLine("\nYou pressed: A"), Times.Once());
            _mockConsoleService.Verify(m => m.WriteLine("\nYou pressed: B"), Times.Once());
            _mockConsoleService.Verify(m => m.WriteLine("Process stopped"), Times.Once());
        }

        [Test]
        public void WhenXIsPressed_ThenApplicationShouldStop()
        {
            _mockConsoleService.SetupSequence(m => m.KeyAvailable)
                .Returns(false)
                .Returns(true);
            _mockConsoleService.Setup(m => m.ReadKey(true))
                .Returns(new ConsoleKeyInfo('X', ConsoleKey.X, false, false, false));

            _app.KeyAvailableUse();

            _mockConsoleService.Verify(m => m.WriteLine("Press 'x' to stop!"), Times.AtLeastOnce());
            _mockConsoleService.Verify(m => m.WriteLine("Process stopped"), Times.Once());
        }

        [TestCase('s', ConsoleKey.S, false, false, false, "S")]
        [TestCase('S', ConsoleKey.S, true, false, false, "Shift+S")]
        [TestCase('\u0013', ConsoleKey.S, false, false, true, "Control+S")]
        [TestCase('\0', ConsoleKey.RightArrow, true, true, true, "Alt+Shift+Control+RightArrow")]
        public void WhenKeyHasModifiers_ThenDescribeKeyListsThem(
            char keyChar, ConsoleKey key, bool shift, bool alt, bool control, string expected)
        {
            var keyInfo = new ConsoleKeyInfo(keyChar, key, shift, alt, control);

            Assert.That(ConsoleApp.DescribeKey(keyInfo), Is.EqualTo(expected));
        }

        [Test]
        public void WhenEscIsPressed_ThenModifierLoopStops()
        {
            _mockConsoleService.SetupSequence(m => m.ReadKey(true))
                .Returns(new ConsoleKeyInfo('S', ConsoleKey.S, true, false, false))
                .Returns(new ConsoleKeyInfo('\u001b', ConsoleKey.Escape, false, false, false));

            _app.ModifierKeysUse();

            _mockConsoleService.Verify(m => m.WriteLine("You pressed: Shift+S"), Times.Once());
            _mockConsoleService.Verify(m => m.WriteLine("You pressed: Escape"), Times.Once());
            _mockConsoleService.Verify(m => m.ReadKey(true), Times.Exactly(2));
        }

        [Test]
        public void WhenInputIsRedirected_ThenPressAnyKeyDoesNotReadKey()
        {
            _mockConsoleService.Setup(m => m.IsInputRedirected).Returns(true);

            _app.PressAnyKeyToContinue();

            _mockConsoleService.Verify(m => m.ReadKey(It.IsAny<bool>()), Times.Never());
        }

        [Test]
        public void WhenInputIsNotRedirected_ThenPressAnyKeyWaitsForOneKey()
        {
            _mockConsoleService.Setup(m => m.IsInputRedirected).Returns(false);
            _mockConsoleService.Setup(m => m.ReadKey(true))
                .Returns(new ConsoleKeyInfo(' ', ConsoleKey.Spacebar, false, false, false));

            _app.PressAnyKeyToContinue();

            _mockConsoleService.Verify(m => m.WriteLine("Press any key to continue..."), Times.Once());
            _mockConsoleService.Verify(m => m.ReadKey(true), Times.Once());
        }
    }
}
