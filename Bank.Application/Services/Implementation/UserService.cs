using Bank.Application.Services.Interfaces;
using Bank.Domain.Interfaces;
using Bank.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Application.Services.Implementation
{
	public class UserService  : IUserService
	{

		// DI 

		private readonly IUserRepository _userRepository;

		public UserService(IUserRepository userRepository)
		{
			_userRepository = userRepository;
		}

		//GetAllUsers()


		public List<User> GetAllUsers()
		{
			return _userRepository.GetAllUsers();
		}

		public void AddUser(User user)
		{

			if(string.IsNullOrEmpty(user.Name) || string.IsNullOrEmpty(user.Email))
			{
				throw new Exception("Name and Email cannot be empty");
			}
			_userRepository.AddUser(user);
		}
	}
}
