using Bank.Application.Services.Implementation;
using Bank.Domain.Interfaces;
using Bank.Domain.Models;
using Bank.Infrastructure.Repositories;

namespace Bank.UI
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Hello, World!");

			IUserRepository userRepository = new UserRepository();

			UserService userService = new UserService(userRepository);

			User user = new();
			user.Id = 1;
			user.Name = "John";
			user.Email = "ssdd@";
			userService.AddUser(user);



			IAccountRepository accountRepository = new AccountRepository();
			AccountService accountService = new AccountService(accountRepository);

			var accounts = accountService.GetAllAccounts();

			foreach (var item in accounts)
			{
				Console.WriteLine(item);
			}

		}
	}
}
