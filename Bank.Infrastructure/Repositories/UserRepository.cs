using Bank.Domain.Interfaces;
using Bank.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Infrastructure.Repositories
{
	public class UserRepository : IUserRepository
	{
		private readonly string _path = "C:\\Users\\l4nst\\Desktop\\BankApp\\Bank.Infrastructure\\Data\\User.txt";



		//1|saxeli|email
		public List<User> GetAllUsers() 
		{
			var users = new List<User>();
			var lines = File.ReadAllLines(_path);

			foreach (var item in lines)
			{
				var parts = item.Split('|');  // [1, saxeli, email]

				User user = new User();

				user.Id = int.Parse(parts[0]);
				user.Name = parts[1];
				user.Email = parts[2];

				users.Add(user);
			}
			
			return users;

		}



		public void AddUser(User user)
		{

			string newLine = user.ToString();// 1|saas|dsfdgf

			File.AppendAllLines(_path, [ newLine ]);
		}


	}
}
