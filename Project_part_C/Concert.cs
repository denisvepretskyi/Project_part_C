using Project_part_C;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

public delegate void SoldOut(string message, bool IsLast);

namespace Project_part_C
{
    public class Concert : IConcert, IInformable
    {    
        private DateOnly _date;
        private TimeOnly _time;
        public static event SoldOut soldOut;
        public DateOnly Date
        { 
            get
            {
                return _date;
            }
            set
            {
                _date = value;
            }
        }

        public TimeOnly Time
        {
            get
            {
                return _time;
            }
            set
            {
                _time = value;
            }
        }

        public int TicketPrice { get; set; }
        public int TicketQuantity { get; set; }
        public List<Ticket> Tickets { get; private set; }
        public List<Goer> Goers { get; private set; }
        public decimal Income { get; set; }
        public Band Band { get; set; }

        public Concert(Band band, string date, string time, int ticketPrice, int ticketQuantity)
        {
            if(!DateOnly.TryParse(date, out _date))
                throw new ArgumentException("Невірний формат дати.");

            if(!TimeOnly.TryParse(time, out _time))
                throw new ArgumentException("Невірний формат часу.");

            TicketPrice = ticketPrice;
            TicketQuantity = ticketQuantity;
            Band = band;
            Goers = new List<Goer>();
            Notification.Push("Концерт успішно створено.", true);
            GenerateTickets(TicketQuantity);
            
        }

        public void GenerateTickets(int ticketQuantity)
        {
            Tickets = new List<Ticket>();
            if (TicketQuantity <= 20)
            {
                for (int i = 1; i <= TicketQuantity; i++)
                {
                    Ticket ticket = new(1, i, i);
                    Tickets.Add(ticket);
                }
            }
            else
            {
                int rows = TicketQuantity / 20;
                int counter = 1;
                for (int i = 1; i <= rows; i++)
                {
                    for (int j = 1; j <= 20; j++)
                    {
                        Ticket ticket = new(i, j, counter);
                        Tickets.Add(ticket);
                        counter++;
                    }
                }
            }
            Notification.Push($"Cтворено {ticketQuantity} квитків.", true);
        }

        public Ticket SaleTicket()
        {
            Ticket saleTicket = null;
            if (Tickets.Count != 0)
            {
                saleTicket = Tickets[0];
                Tickets.RemoveAt(0);
                if (Tickets.Count == 0)
                {
                    soldOut?.Invoke("Увага: продано останній квиток", true);
                }
            }            
            return saleTicket;
        }

        public bool AddGoerToList(Goer goer)
        {
            if (goer.Ticket == null)
                return false;
            Goers.Add(goer);
            return true;
        }

        public string GetInfo()
        {
            string res = $"Назва гурту: {Band.Name}\n";
            res += $"Дата проведення: {Date}\n";
            res += $"Час проведення: {Time}\n";
            res += $"Ціна квитка: {TicketPrice}\n";
            res += $"Продано квитків: {Goers.Count}\n";
            res += $"Залишилось квитків: {TicketQuantity - Goers.Count}\n";
            res += $"Загальний дохід: {Income}\n";
            return res;
        }

        public List<Goer> FindGoers(Predicate<Goer> condition)
        {
            List<Goer> found = new List<Goer>();
            foreach (var goer in Goers)
            {
                if (condition(goer))
                {
                    found.Add(goer);
                }
            }
            return found;
        }
    }
}
