using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_C
{
    public abstract class Goer : IInformable, IGoer
    {
        public static TicketPrinter ticketPrinter;
        public string Name { get; set; }
        public abstract int  Age { get; set; }
        public Ticket Ticket { get; set; }

        public bool IsBuyer { get; set; }

        public Goer(string name, int age)
        {
            Name = name;
            Age = age;
            Notification.Push($"Профіль глядача успішно створено.", true);
        }
        
        public virtual void BuyTicket(Concert concert)
        {
            if (Ticket != null)
            {
                IsBuyer = false;
                Notification.Push($"{Name} вже має квиток.", false);
                return;
            }
            Ticket = concert.SaleTicket();
            if (Ticket == null)
            {
                IsBuyer = false;
                Notification.Push($"Скоріш за все всі квитки вже розпродано.", false);
                return;
            }
            IsBuyer = true;
            concert.AddGoerToList(this);
            Notification.Push($"{Name} успішно купив квиток.", true);
            ticketPrinter?.Invoke(Ticket);
        }

        public virtual void ReturnTicket(Concert concert)
        {
            if (Ticket == null)
            {
                IsBuyer = true;
                Notification.Push($" {Name} і так на має квитка.", false);
                return;
            }
            concert.Tickets.Add(Ticket);
            Ticket = null;
            IsBuyer = false;
            concert.Goers.Remove(this);
            Notification.Push($"{Name} успішно повернув квиток.", true);
            return;
        }

        public string GetInfo()
        {
            string res = "\nІнформація про глядача:\n";
            res += $"Ім'я: {Name}\n";
            res += $"Вік: {Age}\n";
            if (Ticket == null)
                res += $"{Name} ще не купив(ла) квиток.";
            else
            {
                res += $"Номер квитка: {Ticket.Number}\n";
                res += $"Місце: {Ticket.Row} ряд, {Ticket.Place} місце";
            }
            return res;
        }        
    }
}
