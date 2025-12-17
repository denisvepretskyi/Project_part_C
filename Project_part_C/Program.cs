using Project_part_C;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Project_part_C
{
    internal class Program
    {
        public static void Print(string message, bool IsSucces)
        {
            if (IsSucces)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(message);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(message);
            }
            Console.ResetColor();
        }

        public static void PrintTicket(Ticket t)
        {
            Console.WriteLine("╔════════════════════════════╗");
            Console.WriteLine($"║ КВИТОК № {t.Number:D4}              ║");
            Console.WriteLine($"║ Ряд: {t.Row,-2} Місце: {t.Place,-2}          ║");
            Console.WriteLine("╚════════════════════════════╝");
        }


        static void Main(string[] args)
        {
            Goer.ticketPrinter = PrintTicket;
            Notification.Handler = Print;
            Console.OutputEncoding = UTF8Encoding.UTF8;
            Band band = null;
            Concert concert = null;
            List<Goer> goers = new List<Goer>();
            Concert.soldOut += Print;


            while (true)
            {

                Console.WriteLine("\n-------- Меню гурту, що виступає --------\n");
                Console.WriteLine("[1]  - Створити профіль гурту");
                Console.WriteLine("[2]  - Саунд-чек");
                Console.WriteLine("[3]  - Розпочати концерт");
                Console.WriteLine("[4]  - Переглянути інформацію про гурт");
                Console.WriteLine();

                Console.WriteLine("------- Меню організатора концерта -------\n");
                Console.WriteLine("[5]  - Створити концерт");
                Console.WriteLine("[6]  - Cписки тих, хто купив квиток");
                Console.WriteLine("[7]  - Переглянути інформацію про концерт");
                Console.WriteLine();

                Console.WriteLine("-------------- Меню глядача --------------\n");
                Console.WriteLine("[8]  - Створити профіль глядача");
                Console.WriteLine("[9]  - Купити квиток");
                Console.WriteLine("[10] - Повернути квиток");
                Console.WriteLine("[11] - Переглянути інформацію про глядача");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("[12] - Використати шаблон (вже ствоений профіль гурту та концерт)\n");
                Console.WriteLine("Для повернення в меню введіть '0'");
                Console.WriteLine();

                try
                {
                    Console.Write("Ваш вибір: ");
                    int choice = int.Parse(Console.ReadLine());
                    switch (choice)
                    {

                        case 1:
                            string name = GetInput("Введіть назву гурту: ");
                            string genre = GetInput("Введіть жанр гурту: ");
                            band = new Band(name, genre);
                            break;


                        case 2:
                            CheckBandIsNull(band);
                            CheckConcertIsNull(concert);
                            band.SoundCheck();
                            break;


                        case 3:
                            CheckBandIsNull(band);
                            bool play = band.PlayConcert();
                            break;


                        case 4:
                            CheckBandIsNull(band);
                            GetInfo(band);
                            break;


                        case 5:
                            CheckBandIsNull(band);
                            string bandName = GetInput("Введіть назву гурту, що буде виступати: ");
                            if (bandName != band.Name)
                            {
                                Console.WriteLine("Гурт з такою назвою не знайдено.\n");
                                break;
                            }
                            string date = GetInput("Введіть дату проведення концерту (dd.mm.yyyy): ");
                            string time = GetInput("Введіть час проведення концерту (hh:mm): ");
                            int ticketPrice = int.Parse(GetInput("Введіть ціну квитка: "));
                            int ticketQuantity = int.Parse(GetInput("Введіть кількість квитків: "));
                            concert = new Concert(band, date, time, ticketPrice, ticketQuantity);

                            break;

                        case 6:
                            CheckConcertIsNull(concert);
                            Console.WriteLine("[1] - Знайти всіх дітей");
                            Console.WriteLine("[2] - Знайти всіх дорослих");
                            Console.WriteLine("[3] - Знайти всіх пенсіонерів");
                            Console.Write("Ваш вибір: ");
                            int findChoice = int.Parse(Console.ReadLine());

                            List<Goer> findedGoers = null;
                            if (findChoice == 1)
                                findedGoers = concert.FindGoers(g => g is Child);
                            else if (findChoice == 2)
                                findedGoers = concert.FindGoers(g => g is Adult);
                            else if (findChoice == 3)
                                findedGoers = concert.FindGoers(g => g is Pensioner);
                            else
                            {
                                Console.WriteLine("Невірний вибір. Будь ласка, спробуйте ще раз.");
                                break;
                            }

                            if (findedGoers == null || findedGoers.Count == 0) Console.WriteLine("Список порожній.");
                            else
                            {
                                int i = 1;
                                Console.WriteLine("Знайдено глядачів: ");
                                foreach (var item in findedGoers)
                                {
                                    Console.WriteLine($"{i}. {item.Name}: Квиток #{item.Ticket.Number}");
                                    i++;
                                }
                            }
                            break;


                        case 7:
                            CheckConcertIsNull(concert);
                            GetInfo(concert);
                            break;


                        case 8:
                            CheckConcertIsNull(concert);
                            Console.WriteLine("[1] - Створити профіль дитини (знижка 50%)");
                            Console.WriteLine("[2] - Створити профіль дорослого");
                            Console.WriteLine("[3] - Створити профіль пенсіонера (знижка 30%)");

                            Console.Write("Ваш вибір: ");
                            int goerChoice = int.Parse(Console.ReadLine());
                            string goerName = GetInput("Введіть ім'я глядача: ");
                            int goerAge = int.Parse(GetInput("Введіть вік глядача: "));


                            try
                            {
                                switch (goerChoice)
                                {
                                    case 1:
                                        Goer childGoer = new Child(goerName, goerAge);
                                        goers.Add(childGoer);
                                        break;
                                    case 2:
                                        Goer adultGoer = new Adult(goerName, goerAge);
                                        goers.Add(adultGoer);
                                        break;
                                    case 3:
                                        Goer pensionerGoer = new Pensioner(goerName, goerAge);
                                        goers.Add(pensionerGoer);
                                        break;
                                    default:
                                        Console.WriteLine("Невірний вибір типу глядача.");
                                        break;
                                }
                                break;
                            }
                            catch (ArgumentOutOfRangeException ex)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine(ex.Message);
                                Console.ResetColor();
                                break;
                            }


                        case 9:
                            CheckConcertIsNull(concert);
                            Goer buyer = FindGoer(goers);
                            if (buyer == null) break;
                            buyer.BuyTicket(concert);
                            break;


                        case 10:
                            CheckConcertIsNull(concert);
                            Goer returner = FindGoer(goers);
                            if (returner == null) break;
                            returner.ReturnTicket(concert);
                            break;


                        case 11:
                            Goer infoGoer = FindGoer(goers);
                            if (infoGoer == null) break;
                            GetInfo(infoGoer);
                            break;

                        case 12:
                            band = new("The Beatles", "Rock");
                            concert = new(band, "12.12.2026", "12:00", 500, 100);
                            break;

                        default:
                            Console.WriteLine("Невірний вибір. Будь ласка, спробуйте ще раз.");
                            break;
                    }

                }
                catch (BackToMenuException)
                {
                    Console.Clear();
                }
                catch (FormatException)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Невірний формат!");
                    Console.ResetColor();
                }
                catch (ArgumentException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }


            }

        }

        public static void GetInfo(IInformable obj)
        {
            Console.WriteLine(obj.GetInfo());
        }

        public static void CheckBandIsNull(Band band)
        {
            if (band == null)
            {
                throw new ArgumentNullException(null, "Спочатку створіть профіль групи.\n");
            }
        }

        public static void CheckConcertIsNull(Concert concert)
        {
            if (concert == null)
            {
                throw new ArgumentNullException(null, "Спочатку створіть концерт.\n");
            }
        }

        public static string GetInput(string prompt)
        {
            Console.OutputEncoding = UTF8Encoding.UTF8;
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (input == "0")
            {
                throw new BackToMenuException();
            }
            if (input == "")
                throw new FormatException("Порожный рядок!");

            return input;
        }

        public static Goer FindGoer(List<Goer> goers)
        {
            Console.Write("Необхідно авторизуватись. Введіть ім'я: ");
            string FindName = Console.ReadLine();
            Goer FindGoer = goers.Find(g => g.Name == FindName);
            if (FindGoer == null)
            {
                Console.WriteLine("Профіль з таким ім'ям не знайдено.\n");
            }
            return FindGoer;
        }
    }
}

