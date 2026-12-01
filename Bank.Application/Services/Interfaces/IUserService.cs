using Bank.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Application.Services.Interfaces
{
	public interface IUserService
	{
		List<User> GetAllUsers();
		void AddUser(User user);
	}
}
