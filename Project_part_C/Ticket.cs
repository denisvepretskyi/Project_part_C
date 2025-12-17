using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_C
{
    public delegate void TicketPrinter(Ticket ticket);

    public class Ticket : IComparable<Ticket> 
    {
        public int Number {  get; set; }
        public int Row { get; set; }
        public int Place {  get; set; }
        public Ticket(int row, int place, int number)
        {
            Row = row;
            Place = place;
            Number = number;
        }

        public int CompareTo(Ticket? other)
        {
            if (other == null) return 1;
            return this.Number.CompareTo(other.Number);
        }
    }
}

    
