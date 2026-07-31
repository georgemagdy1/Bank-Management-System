using Bank_Management_System.Data;
using Bank_Management_System.Models;
using Bank_Management_System.Services;

namespace Bank_Management_System
{
    class Program
    {
        static void Main(string[] args)
        {
            using (BankDbContext context = new BankDbContext())
            {
                BankService service = new BankService(context);

                bool running = true;
                while (running)
                {
                    PrintMenu();
                    int choice = InputHelper.ReadMenuChoice("  Enter choice: ", 0, 5);
                    Console.WriteLine();

                    switch (choice)
                    {
                        case 1:
                            AddCustomerFlow(service);
                            break;
                        case 2:
                            OpenAccountFlow(service);
                            break;
                        case 3:
                            UpdateAccountStatusFlow(service);
                            break;
                        case 4:
                            RemoveAccountFlow(service);
                            break;
                        case 5:
                            ListCustomersFlow(service);
                            break;
                        case 0:
                            running = false;
                            break;
                    }

                    if (running)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Press any key to return to the menu...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
            }

            Console.WriteLine("Connection closed. Goodbye!");
        }

        static void PrintMenu()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("     National Bank - Management");
            Console.WriteLine("==========================================");
            Console.WriteLine("  1) Add a new Customer");
            Console.WriteLine("  2) Open a new Account for a Customer");
            Console.WriteLine("  3) Update Account Status (Active / Closed)");
            Console.WriteLine("  4) Remove an Account from a Customer");
            Console.WriteLine("  5) List all Customers (with accounts)");
            Console.WriteLine("  0) Exit");
            Console.WriteLine("------------------------------------------");
        }

        static void AddCustomerFlow(BankService service)
        {
            Console.WriteLine("--- Add New Customer ---");

            string fullName = InputHelper.ReadNonEmptyString("Full Name         : ");
            string nationalId = InputHelper.ReadNonEmptyString("National ID       : ");
            DateTime dob = InputHelper.ReadDate("Date of Birth (yyyy-MM-dd) : ");
            string email = InputHelper.ReadNonEmptyString("Email             : ");
            string phone = InputHelper.ReadNonEmptyString("Phone             : ");
            string address = InputHelper.ReadNonEmptyString("Address           : ");

            Console.WriteLine("Customer Type:");
            Console.WriteLine("    1) Individual");
            Console.WriteLine("    2) Business");
            int typeChoice = InputHelper.ReadMenuChoice("  Choice: ", 1, 2);
            CustomerType type = typeChoice == 1 ? CustomerType.Individual : CustomerType.Business;

            Customer customer = service.AddCustomer(fullName, nationalId, dob, email, phone, address, type);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Customer created successfully. CustomerId = " + customer.Id);
            Console.ResetColor();
        }

        static void OpenAccountFlow(BankService service)
        {
            Console.WriteLine("--- Open New Account ---");

            string accountNumber = InputHelper.ReadNonEmptyString("Account Number : ");

            Console.WriteLine("Account Type:");
            Console.WriteLine("    1) Savings");
            Console.WriteLine("    2) Current");
            Console.WriteLine("    3) Business");
            int typeChoice = InputHelper.ReadMenuChoice("  Choice: ", 1, 3);
            AccountType accountType = (AccountType)(typeChoice - 1);

            string branchCode = InputHelper.ReadNonEmptyString("Branch Code    : ");
            int customerId = InputHelper.ReadInt("Customer Id    : ");

            Console.WriteLine("Ownership Role:");
            Console.WriteLine("    1) Primary");
            Console.WriteLine("    2) CoHolder");
            int roleChoice = InputHelper.ReadMenuChoice("  Choice: ", 1, 2);
            OwnershipType role = roleChoice == 1 ? OwnershipType.Primary : OwnershipType.CoHolder;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Validating branch '" + branchCode + "' and customer #" + customerId + "...");
            Console.ResetColor();

            string result = service.OpenAccount(accountNumber, accountType, branchCode, customerId, role);

            Console.ForegroundColor = result.StartsWith("ERROR") ? ConsoleColor.Red : ConsoleColor.Green;
            Console.WriteLine(result);
            Console.ResetColor();
        }

        static void UpdateAccountStatusFlow(BankService service)
        {
            Console.WriteLine("--- Update Account Status ---");

            string accountNumber = InputHelper.ReadNonEmptyString("Account Number : ");
            int customerId = InputHelper.ReadInt("Customer Id    : ");

            Console.WriteLine("New Status:");
            Console.WriteLine("    1) Active");
            Console.WriteLine("    2) Closed");
            int statusChoice = InputHelper.ReadMenuChoice("  Choice: ", 1, 2);
            AccountStatus newStatus = statusChoice == 1 ? AccountStatus.Active : AccountStatus.Closed;

            string result = service.UpdateAccountStatus(accountNumber, customerId, newStatus);

            Console.ForegroundColor = result.StartsWith("ERROR") ? ConsoleColor.Red : ConsoleColor.Green;
            Console.WriteLine(result);
            Console.ResetColor();
        }

        static void RemoveAccountFlow(BankService service)
        {
            Console.WriteLine("--- Remove Account From Customer ---");

            string accountNumber = InputHelper.ReadNonEmptyString("Account Number : ");
            int customerId = InputHelper.ReadInt("Customer Id    : ");

            Console.WriteLine();
            string result = service.RemoveAccountFromCustomer(accountNumber, customerId);

            Console.ForegroundColor = result.StartsWith("ERROR") ? ConsoleColor.Red : ConsoleColor.Green;
            Console.WriteLine("  " + result);
            Console.ResetColor();
        }

        static void ListCustomersFlow(BankService service)
        {
            Console.WriteLine("--- All Customers ---");
            Console.WriteLine();

            var customers = service.GetAllCustomersWithAccounts();

            int index = 1;
            foreach (var customer in customers)
            {
                Console.WriteLine("#" + index + " " + customer.FullName + " (" + customer.CustomerType + ")");

                if (customer.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("    (no accounts)");
                }
                else
                {
                    foreach (var link in customer.CustomerAccounts)
                    {
                        Console.WriteLine("    " + link.Account.AccountNumber + "   " + link.Account.AccountType +
                            "   Balance: " + link.Account.CurrentBalance.ToString("N2") +
                            "   " + link.OwnershipType + "   " + link.AccountStatus +
                            "   @ " + link.Account.Branch.Name);
                    }
                }

                index++;
            }
        }
    }

}
