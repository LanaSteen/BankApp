using Bank.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Application.Services.Interfaces
{
	public interface IAccountService
	{
		List<Account> GetAllAccounts();
	}
}
