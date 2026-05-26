using System;
using System.Collections.Generic;

namespace ConsoleApp2
{
    class Account
    {
        public string Name { get; set; }
        public string NIC { get; set; }
        public string PhoneNumber { get; set; }
        public int AccountNumber { get; set; }
        public double Balance { get; set; }

        public List<string> Transactions { get; set; }
            = new List<string>();
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Account> accounts = new List<Account>();
            Random rnd = new Random();

            Console.WriteLine("================================");
            Console.WriteLine("        BANK OF CEYLON");
            Console.WriteLine("================================");
            Console.WriteLine("Welcome To BOC");
            Console.WriteLine("================================");


            Console.Write("Enter Username : ");
            string username = Console.ReadLine();

            Console.Write("Enter Password : ");
            string password = Console.ReadLine();

            Console.Clear();

            Console.WriteLine($"Welcome {username}!");

            bool running = true;

            while (running)
            {
                Console.WriteLine("====== SIMPLE BANKING APP ======");
                Console.WriteLine("1. Account Creation");
                Console.WriteLine("2. View Account");
                Console.WriteLine("3. Check Balance");
                Console.WriteLine("4. Deposit");
                Console.WriteLine("5. Withdraw");
                Console.WriteLine("6. Transfer");
                Console.WriteLine("7. Transaction History");
                Console.WriteLine("0. Exit");
                Console.WriteLine("================================");

                Console.Write("Enter Your Choice : ");

                int choice;

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid Input!");
                    continue;
                }

                Console.Clear();

                switch (choice)
                {
                    case 1:

                        Console.WriteLine("------ CREATE ACCOUNT ------");

                        Console.Write("Enter Name : ");
                        string name = Console.ReadLine();

                        Console.Write("Enter NIC : ");
                        string nic = Console.ReadLine();

                        Console.Write("Enter Phone Number : ");
                        string phone = Console.ReadLine();

                        int accNo = rnd.Next(100000, 999999);

                        Account newAcc = new Account()
                        {
                            Name = name,
                            NIC = nic,
                            PhoneNumber = phone,
                            AccountNumber = accNo,
                            Balance = 0
                        };

                        newAcc.Transactions.Add("Account Created");

                        accounts.Add(newAcc);

                        Console.WriteLine("ACCOUNT CREATED SUCCESSFULLY!");
                        Console.WriteLine("Account Number : " + accNo);

                        break;

                    case 2:

                        Console.Write("Enter Account Number : ");

                        int viewNo;

                        if (int.TryParse(Console.ReadLine(), out viewNo))
                        {
                            Account acc = accounts.Find(a => a.AccountNumber == viewNo);

                            if (acc != null)
                            {
                                Console.WriteLine("===== ACCOUNT DETAILS =====");
                                Console.WriteLine("Name : " + acc.Name);
                                Console.WriteLine("NIC : " + acc.NIC);
                                Console.WriteLine("Phone : " + acc.PhoneNumber);
                                Console.WriteLine("Balance : Rs." + acc.Balance);
                            }
                            else
                            {
                                Console.WriteLine("Account Not Found!");
                            }
                        }

                        break;

                    case 3:

                        Console.Write("Enter Account Number : ");

                        int balNo;

                        if (int.TryParse(Console.ReadLine(), out balNo))
                        {
                            Account acc = accounts.Find(a => a.AccountNumber == balNo);

                            if (acc != null)
                            {
                                Console.WriteLine("Current Balance : Rs." + acc.Balance);
                            }
                            else
                            {
                                Console.WriteLine("Account Not Found!");
                            }
                        }

                        break;

                    case 4:

                        Console.Write("Enter Account Number : ");

                        int depNo;

                        if (int.TryParse(Console.ReadLine(), out depNo))
                        {
                            Account acc = accounts.Find(a => a.AccountNumber == depNo);

                            if (acc != null)
                            {
                                Console.Write("Enter Deposit Amount : ");

                                double amount;

                                if (double.TryParse(Console.ReadLine(), out amount))
                                {
                                    acc.Balance += amount;

                                    acc.Transactions.Add($"Deposited Rs.{amount}");

                                    Console.WriteLine("Deposit Successful!");
                                    Console.WriteLine("New Balance : Rs." + acc.Balance);
                                }
                            }
                            else
                            {
                                Console.WriteLine("Account Not Found!");
                            }
                        }

                        break;

                    case 5:

                        Console.Write("Enter Account Number : ");

                        int withNo;

                        if (int.TryParse(Console.ReadLine(), out withNo))
                        {
                            Account acc = accounts.Find(a => a.AccountNumber == withNo);

                            if (acc != null)
                            {
                                Console.Write("Enter Withdraw Amount : ");

                                double amount;

                                if (double.TryParse(Console.ReadLine(), out amount))
                                {
                                    if (amount <= acc.Balance)
                                    {
                                        acc.Balance -= amount;
                                       

                                        acc.Transactions.Add($"Withdrawn Rs.{amount}");

                                        Console.WriteLine("Withdraw Successful!");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Insufficient Balance!");
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Account Not Found!");
                            }
                        }

                        break;

                    case 6:

                        Console.Write("Enter Sender Account No : ");
                        int senderNo;

                        if (int.TryParse(Console.ReadLine(), out senderNo))
                        {
                            Account sender = accounts.Find(a => a.AccountNumber == senderNo);

                            if (sender != null)
                            {
                                Console.Write("Enter Receiver Account No : ");
                                int receiverNo;

                                if (int.TryParse(Console.ReadLine(), out receiverNo))
                                {
                                    Account receiver = accounts.Find(a => a.AccountNumber == receiverNo);

                                    if (receiver != null)
                                    {
                                        Console.Write("Enter Amount : ");

                                        double amount;

                                        if (double.TryParse(Console.ReadLine(), out amount))
                                        {
                                            if (amount <= sender.Balance)
                                            {
                                                sender.Balance -= amount;
                                                receiver.Balance += amount;

                                                sender.Transactions.Add($"Transferred Rs.{amount} to {receiverNo}");

                                                receiver.Transactions.Add($"Received Rs.{amount} from {senderNo}");

                                                Console.WriteLine("Transfer Successful!");
                                            }
                                            else
                                            {
                                                Console.WriteLine("Insufficient Balance!");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Receiver Account Not Found!");
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Sender Account Not Found!");
                            }
                        }

                        break;
                    case 7:

                        Console.Write("Enter Account Number : ");

                        int hisNo;

                        if (int.TryParse(Console.ReadLine(), out hisNo))
                        {
                            Account acc = accounts.Find(a => a.AccountNumber == hisNo);

                            if (acc != null)
                            {
                                Console.WriteLine("===== TRANSACTION HISTORY =====");

                                if (acc.Transactions.Count == 0)
                                {
                                    Console.WriteLine("No Transactions!");
                                }
                                else
                                {
                                    foreach (string t in acc.Transactions)
                                    {
                                        Console.WriteLine(t);
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Account Not Found!");
                            }
                        }

                        break;

                    case 0:

                        Console.WriteLine("Thank You For Using BANK OF CEYLON!");
                        running = false;

                        break;

                    default:

                        Console.WriteLine("Invalid Choice!");

                        break;
                }

                Console.WriteLine("Press Any Key To Continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
