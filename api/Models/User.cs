using System;
using Microsoft.AspNetCore.Identity;

namespace api.Models;

public class User : IdentityUser
{
	public List<Portfolio> Portfolios = new List<Portfolio>();
}
