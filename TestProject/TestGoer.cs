using Project_part_C;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace TestProject
{
    [TestClass]
    public sealed class TestGoer
    {
        [TestMethod]
        public void Adult_BuyTicket_Test()
        {
            // Arrange
            Goer goer = new Adult("Alice", 30);
            Band band = new("The Testers", "Rock");
            Concert concert = new(band, "15.08.2024", "20:00", 100, 500);
            // Act
            goer.BuyTicket(concert);
            // Assert
            Assert.IsTrue(goer.IsBuyer);
            Assert.AreEqual(499, concert.Tickets.Count);
        }

        [TestMethod]
        public void Adult_ReturnTicket_Test()
        {
            // Arrange
            Goer goer = new Adult("Bob", 28);
            Band band = new("The Debuggers", "Jazz");
            Concert concert = new(band, "22.09.2024", "21:00", 150, 500);
            goer.BuyTicket(concert);
            // Act
            goer.ReturnTicket(concert);
            // Assert
            Assert.IsFalse(goer.IsBuyer);
            Assert.AreEqual(500, concert.Tickets.Count);
            Assert.IsNull(goer.Ticket);
        }

        [TestMethod]
        public void Adult_GetInfo_Test()
        {
            // Arrange
            Goer goer = new Adult("Charlie", 35);
            string expectedInfo = "\nІнформація про глядача:\nІм'я: Charlie\nВік: 35\nCharlie ще не купив(ла) квиток.";
            // Act
            string info = goer.GetInfo();
            // Assert
            Assert.AreEqual(expectedInfo, info);
        }
    }
}
