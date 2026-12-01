using Bank.Domain.Interfaces;
using Bank.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Application.Services.Implementation
{
	public class AccountService
	{

		//DI
		private readonly IAccountRepository _accountRepository;
		
		public AccountService(IAccountRepository accountRepository)
		{
			_accountRepository = accountRepository;
		}


		public List<Account> GetAllAccounts()
		{

			var accoutns = _accountRepository.GetAllAccounts();
			if(accoutns == null || accoutns.Count == 0)
			{
				throw new Exception("No accounts found.");
			}
			return accoutns;
		}
	}
}
