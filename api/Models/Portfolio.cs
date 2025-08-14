using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models;

[Table("Portfolios")]
public class Portfolio
{
	public required string UserId { get; set; }
	public int StockId { get; set; }
	public required User User { get; set; }
	public required Stock Stock { get; set; }
}
