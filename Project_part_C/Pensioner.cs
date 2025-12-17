using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_C
{
    public class Pensioner : Goer
    {
        public Pensioner(string name, int age) : base(name, age)
        {
        }

        private int age;

        public override int Age
        {
            get { return age; }
            set
            {
                if (value < 65)
                {
                    throw new ArgumentOutOfRangeException(null, "Пенсіонер має бути віком від 65 років.");
                }
                age = value;
            }
        }

        public override void BuyTicket(Concert concert)
        {
            base.BuyTicket(concert);
            if(Ticket != null)
                concert.Income += (decimal)(concert.TicketPrice * 0.7);
        }

        public override void ReturnTicket(Concert concert)
        {
            base.ReturnTicket(concert);
            if (!IsBuyer)
                concert.Income -= (decimal)(concert.TicketPrice * 0.7);
        }
    }
}
