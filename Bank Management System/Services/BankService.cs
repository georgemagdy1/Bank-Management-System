using Bank_Management_System.Data;
using Bank_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace Bank_Management_System.Services
{
    public class BankService
    {
        private readonly BankDbContext context;

        public BankService(BankDbContext context)
        {
            this.context = context;
        }

        public Customer AddCustomer(string fullName, string nationalId, DateTime dateOfBirth, string email, string phone, string address, CustomerType customerType)
        {
            Customer customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            context.Customers.Add(customer);
            context.SaveChanges();

            return customer;
        }

        public bool BranchExists(string branchCode)
        {
            return context.Branches.Any(b => b.Code == branchCode);
        }

        public bool CustomerExists(int customerId)
        {
            return context.Customers.Any(c => c.Id == customerId);
        }

        public bool AccountNumberExists(string accountNumber)
        {
            return context.Accounts.Any(a => a.AccountNumber == accountNumber);
        }

        public string OpenAccount(string accountNumber, AccountType accountType, string branchCode, int customerId, OwnershipType ownershipRole)
        {
            if (!BranchExists(branchCode))
                return "ERROR: Branch '" + branchCode + "' does not exist.";

            if (!CustomerExists(customerId))
                return "ERROR: Customer #" + customerId + " does not exist.";

            if (AccountNumberExists(accountNumber))
                return "ERROR: Account '" + accountNumber + "' already exists.";

            Account account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                BranchCode = branchCode,
                OpeningDate = DateTime.Now,
                CurrentBalance = 0
            };

            CustomerAccount link = new CustomerAccount
            {
                AccountNumber = accountNumber,
                CustomerId = customerId,
                OwnershipType = ownershipRole,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = AccountStatus.Active
            };

            account.CustomerAccounts.Add(link);

            context.Accounts.Add(account);
            context.SaveChanges();

            return "Account '" + accountNumber + "' created and linked to customer " + customerId + " as " + ownershipRole + " owner.";
        }

        public string UpdateAccountStatus(string accountNumber, int customerId, AccountStatus newStatus)
        {
            CustomerAccount link = context.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

            if (link == null)
                return "ERROR: No link found between account '" + accountNumber + "' and customer #" + customerId + ".";

            link.AccountStatus = newStatus;
            context.SaveChanges();

            return "Status updated to " + newStatus + ".";
        }

        public string RemoveAccountFromCustomer(string accountNumber, int customerId)
        {
            CustomerAccount link = context.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

            if (link == null)
                return "ERROR: No link found between account '" + accountNumber + "' and customer #" + customerId + ".";

            context.CustomerAccounts.Remove(link);
            context.SaveChanges();

            int remainingOwners = context.CustomerAccounts.Count(ca => ca.AccountNumber == accountNumber);

            if (remainingOwners == 0)
            {
                Account account = context.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
                if (account != null)
                {
                    context.Accounts.Remove(account);
                    context.SaveChanges();
                    return "Ownership link deleted.\n    That was the last owner - account '" + accountNumber + "' was also removed.";
                }
            }

            return "Ownership link deleted.";
        }

        public List<Customer> GetAllCustomersWithAccounts()
        {
            return context.Customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .ToList();
        }
    }

}
