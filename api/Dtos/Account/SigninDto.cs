using System;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Account;

public class SigninDto
{
	[Required]
	public required string UserName { get; set; }

	[Required]
	[DataType(DataType.Password)]
	public required string Password { get; set; }
}
