using Bank.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Domain.Interfaces
{
	public interface IUserRepository
	{
		List<User> GetAllUsers();
		void AddUser(User user);
	}
}
