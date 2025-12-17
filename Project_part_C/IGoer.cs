using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_C
{
    internal interface IGoer
    {
        public void BuyTicket(Concert concert);
        public void ReturnTicket(Concert concert);
    }
}
