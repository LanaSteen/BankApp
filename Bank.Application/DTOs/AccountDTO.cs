using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Application.DTOs
{
	public class AccountDTO
	{
		public string IBAN { get; set; }
		public decimal Balance { get; set; }
	}
}
