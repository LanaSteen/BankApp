using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Domain.Models
{
	public class Account
	{
		public int Id { get; set; }
		public string IBAN { get; set; }
		public decimal Balance { get; set; }

		public override string? ToString()
		{
			return $"{Id}|{IBAN}|{Balance}";
		}
	}
}
