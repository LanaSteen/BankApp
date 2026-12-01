using Bank.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Domain.Interfaces
{
	public interface IAccountRepository
	{

		List<Account> GetAllAccounts();
		void AddAccount(Account account);
		void DeleteAccount(int accountId);
		void UpdateAccount(Account updatedAccount);

	}
}
