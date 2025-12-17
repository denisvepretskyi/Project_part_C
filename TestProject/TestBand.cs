using Project_part_C;

namespace TestProject
{
    [TestClass]
    public sealed class TestBand
    {
        [TestMethod]
        public void PlayConcert_Test()
        {
            // Arrange
            Band band = new("The Testers", "Rock");
            band.IsChecked = true;
            // Act
            bool concertPlayed = band.PlayConcert();
            // Assert
            Assert.IsTrue(concertPlayed);
        }


        [TestMethod]
        public void GetInfo_Band_Test()
        {
            // Arrange
            Band band = new("The Debuggers", "Jazz");
            string expectedInfo = "Інфомація про гурт:\nНазва гурту: The Debuggers\nЖанр: Jazz";
            // Act
            string info = band.GetInfo();
            // Assert
            Assert.AreEqual(expectedInfo, info);
        }
    }
}
