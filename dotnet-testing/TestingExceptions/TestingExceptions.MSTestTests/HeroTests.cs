namespace TestingExceptions.MSTestTests
{
    [TestClass]
    public class HeroTests
    {
        [TestMethod]
        public void GivenSufficientExperience_WhenLevelUpIsInvoked_ThenLeveIsIncreased()
        {
            // Arrange
            var hero = new Hero(1500);

            // Act
            hero.LevelUp();

            // Assert
            Assert.AreEqual(1, hero.Level);
            Assert.AreEqual(500, hero.Experience);
        }

        [TestMethod]
        public void GivenInsufficientExperience_WhenLevelUpIsInvoked_ThenExceptionIsThrown()
        {
            // Arrange
            var hero = new Hero(500);

            // Act
            Action act = () => hero.LevelUp();

            // Assert
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(act);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => hero.LevelUp());
        }

        [TestMethod]
        public void GivenInsufficientExperience_WhenLevelUpIsInvoked_ThenBaseExceptionTypeIsAccepted()
        {
            // Arrange
            var hero = new Hero(500);

            // Act
            Action act = () => hero.LevelUp();

            // Assert
            Assert.Throws<ArgumentException>(act);
        }

        [TestMethod]
        public async Task GivenInsufficientExperience_WhenLevelUpAsyncIsInvoked_ThenExceptionIsThrown()
        {
            // Arrange
            var hero = new Hero(500);

            // Act
            Func<Task> act = hero.LevelUpAsync;

            // Assert
            await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(act);
            await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => hero.LevelUpAsync());
        }

        [TestMethod]
        public void GivenInsufficientExperience_WhenLevelUpIsInvoked_ThenExceptionIsThrownWithCorrectMessage()
        {
            // Arrange
            var hero = new Hero(500);

            // Act
            var exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => hero.LevelUp());

            // Assert
            Assert.IsNotNull(exception);
            Assert.AreEqual("Not enough Experience to level up! (Parameter 'Experience')", exception.Message);
        }

        [TestMethod]
        public async Task GivenInsufficientExperience_WhenLevelUpAsyncIsInvoked_ThenExceptionIsThrownWithCorrectMessage()
        {
            // Arrange
            var hero = new Hero(500);

            // Act
            var exception = await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => hero.LevelUpAsync());

            // Assert
            Assert.IsNotNull(exception);
            Assert.AreEqual("Not enough Experience to level up asynchronously! (Parameter 'Experience')", exception.Message);
        }
    }
}