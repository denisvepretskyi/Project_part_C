using Project_part_C;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject
{
    [TestClass]
    public sealed class TestConcert
    {
        [TestMethod]
        public void GenerateTickets_Test()
        {
            // Arrange
            Band band = new("BandName", "Genre");
            Concert concert = new(band, "20.10.2025", "19:00", 500, 500);

            // Act

            // Assert
            Assert.AreEqual(500, concert.Tickets.Count);
        }

        [TestMethod]
        public void SaleTicket_Test()
        {
            // Arrange 
            Band band = new("BandName", "Genre");
            Concert concert = new(band, "20.10.2025", "19:00", 500, 500);
            Ticket expected_res = concert.Tickets[0];
            // Act
            Ticket soldTicket = concert.SaleTicket();
            // Assert
            Assert.IsNotNull(soldTicket);
            Assert.AreEqual(soldTicket, expected_res);
            Assert.AreEqual(499, concert.Tickets.Count);
        }

        [TestMethod]
        public void AddGoerToList_Test()
        {
            // Arrange 
            Band band = new("BandName", "Genre");
            Concert concert = new(band, "20.10.2025", "19:00", 500, 500);
            Goer goer = new Adult("John Doe", 25);
            concert.GenerateTickets(5);
            Ticket ticket = concert.SaleTicket();
            goer.Ticket = ticket;
            // Act
            bool result = concert.AddGoerToList(goer);
            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(1, concert.Goers.Count);
            Assert.AreEqual(goer, concert.Goers[0]);
        }

    }
}
