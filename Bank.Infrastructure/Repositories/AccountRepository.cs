using Bank.Domain.Interfaces;
using Bank.Domain.Models;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Bank.Infrastructure.Repositories
{
	public class AccountRepository : IAccountRepository
	{

		private readonly string _path = "C:\\Users\\l4nst\\Desktop\\BankApp\\Bank.Infrastructure\\Data\\Account.txt";


		public List<Account> GetAllAccounts()
		{

			List<Account> accounts = new List<Account>();
	
			if (!File.Exists(_path))
			{
				return accounts;
			}
			var lines = File.ReadAllLines(_path);
			foreach (var item in lines)
			{
				var parts = item.Split("|");
				Account account = new Account
				{
					Id = int.Parse(parts[0]),
					IBAN = parts[1],
					Balance = decimal.Parse(parts[2])
				};

				accounts.Add(account);

			}



			return accounts;


		}


		public void AddAccount(Account account)
		{
			
			File.AppendAllLines(_path, [ account.ToString() ]);
		}


		public void DeleteAccount(int accountId)
		{
			var accounts = GetAllAccounts();
			var accountToDelete = accounts.FirstOrDefault(a => a.Id == accountId);
			if (accountToDelete != null)
			{
				accounts.Remove(accountToDelete);

				File.WriteAllLines(_path, accounts.Select(a => a.ToString()));
			}
		}

		public void UpdateAccount(Account updatedAccount)
		{
			var accounts = GetAllAccounts();
			var accountToUpdate = accounts.FirstOrDefault(a => a.Id == updatedAccount.Id);
			if (accountToUpdate != null)
			{
				accountToUpdate.IBAN = updatedAccount.IBAN;
				accountToUpdate.Balance = updatedAccount.Balance;
				File.WriteAllLines(_path, accounts.Select(a => a.ToString()));
			}
		}


	}
}


//CRUD