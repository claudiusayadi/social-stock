using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using api.Data;
using api.Services;

namespace api.Controllers;

[ApiController]
[Route("seed")]
public class SeedController : ControllerBase
{
	private readonly DataSeeder _dataSeeder;
	private readonly ApplicationDBContext _context;
	private readonly ILogger<SeedController> _logger;

	public SeedController(DataSeeder dataSeeder, ApplicationDBContext context, ILogger<SeedController> logger)
	{
		_dataSeeder = dataSeeder;
		_context = context;
		_logger = logger;
	}

	[HttpPost("run")]
	public async Task<IActionResult> SeedDatabase()
	{
		try
		{
			if (!ModelState.IsValid) return BadRequest(ModelState);

			_logger.LogInformation("Seed endpoint called");
			await _dataSeeder.SeedAsync();
			return Ok(new { message = "Database seeded successfully!", timestamp = DateTime.UtcNow });
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error occurred during seeding");
			return StatusCode(500, new { message = "Seeding failed", error = ex.Message });
		}
	}

	[HttpGet("status")]
	public async Task<IActionResult> GetSeedStatus()
	{
		if (!ModelState.IsValid) return BadRequest(ModelState);

		var userCount = await _context.Users.CountAsync();
		var stockCount = await _context.Stocks.CountAsync();
		var portfolioCount = await _context.Portfolios.CountAsync();

		return Ok(new
		{
			message = "Database status",
			users = userCount,
			stocks = stockCount,
			portfolios = portfolioCount,
			timestamp = DateTime.UtcNow
		});
	}

	[HttpGet("sample-data")]
	public async Task<IActionResult> GetSampleData()
	{
		if (!ModelState.IsValid) return BadRequest(ModelState);

		var users = await _context.Users
				.Include(u => u.Portfolios)
				.ThenInclude(p => p.Stock)
				.Take(3)
				.ToListAsync();

		var stocks = await _context.Stocks
				.Include(s => s.Portfolios)
				.Take(5)
				.ToListAsync();

		return Ok(new
		{
			sampleUsers = users.Select(u => new
			{
				u.Email,
				u.UserName,
				portfolioCount = u.Portfolios.Count,
				stocks = u.Portfolios.Select(p => new { p.Stock.Symbol, p.Stock.CompanyName }).ToList()
			}),
			sampleStocks = stocks.Select(s => new
			{
				s.Symbol,
				s.CompanyName,
				s.Industry,
				s.Purchase,
				holdersCount = s.Portfolios.Count
			})
		});
	}
}