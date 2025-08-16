using Bogus;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using api.Data;
using api.Models;

namespace api.Services;

public class DataSeeder
{
	private readonly ApplicationDBContext _context;
	private readonly UserManager<User> _userManager;
	private readonly ILogger<DataSeeder> _logger;

	public DataSeeder(ApplicationDBContext context, UserManager<User> userManager, ILogger<DataSeeder> logger)
	{
		_context = context;
		_userManager = userManager;
		_logger = logger;
	}

	public async Task SeedAsync()
	{
		try
		{
			_logger.LogInformation("Starting database seeding...");

			// Clear existing data
			await ClearExistingDataAsync();

			// Seed data
			var users = await SeedUsersAsync();
			var stocks = await SeedStocksAsync();
			await SeedPortfoliosAsync(users, stocks);

			_logger.LogInformation("Database seeding completed successfully!");
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An error occurred while seeding the database");
			throw;
		}
	}

	private async Task ClearExistingDataAsync()
	{
		_logger.LogInformation("Clearing existing data...");

		_context.Portfolios.RemoveRange(_context.Portfolios);
		_context.Comments.RemoveRange(_context.Comments);
		_context.Stocks.RemoveRange(_context.Stocks);

		// Clear users except system users
		var users = await _context.Users.Where(u => u.Email != "admin@system.com").ToListAsync();
		foreach (var user in users)
		{
			await _userManager.DeleteAsync(user);
		}

		await _context.SaveChangesAsync();
	}

	private async Task<List<User>> SeedUsersAsync()
	{
		_logger.LogInformation("Seeding users...");

		var userFaker = new Faker<User>()
				.RuleFor(u => u.UserName, f => f.Internet.UserName())
				.RuleFor(u => u.Email, f => f.Internet.Email())
				.RuleFor(u => u.EmailConfirmed, f => true)
				.RuleFor(u => u.PhoneNumber, f => f.Phone.PhoneNumber())
				.RuleFor(u => u.PhoneNumberConfirmed, f => f.Random.Bool(0.7f));

		var users = new List<User>();

		for (int i = 0; i < 10; i++)
		{
			var user = userFaker.Generate();
			var result = await _userManager.CreateAsync(user, "Password123!");

			if (result.Succeeded)
			{
				users.Add(user);
				_logger.LogInformation("Created user: {Email}", user.Email);
			}
			else
			{
				_logger.LogWarning("Failed to create user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
			}
		}

		return users;
	}

	private async Task<List<Stock>> SeedStocksAsync()
	{
		_logger.LogInformation("Seeding stocks...");

		var industries = new[]
		{
						"Technology", "Healthcare", "Finance", "Energy", "Consumer Goods",
						"Manufacturing", "Real Estate", "Telecommunications", "Utilities", "Entertainment"
				};

		var stockFaker = new Faker<Stock>()
				.RuleFor(s => s.Symbol, f => f.Finance.Random.String2(3, 5).ToUpper())
				.RuleFor(s => s.CompanyName, f => f.Company.CompanyName())
				.RuleFor(s => s.Purchase, f => f.Random.Decimal(10, 500))
				.RuleFor(s => s.LastDiv, f => f.Random.Decimal(0, 10))
				.RuleFor(s => s.Industry, f => f.PickRandom(industries))
				.RuleFor(s => s.MarketCap, f => f.Random.Long(1000000, 1000000000000)); // 1M to 1T

		var stocks = stockFaker.Generate(20);

		// Ensure unique symbols
		for (int i = 0; i < stocks.Count; i++)
		{
			stocks[i].Symbol = $"STK{i + 1:D3}";
		}

		_context.Stocks.AddRange(stocks);
		await _context.SaveChangesAsync();

		_logger.LogInformation("Created {Count} stocks", stocks.Count);
		return stocks;
	}

	private async Task SeedPortfoliosAsync(List<User> users, List<Stock> stocks)
	{
		_logger.LogInformation("Seeding portfolios...");

		var portfolios = new List<Portfolio>();
		var random = new Random();

		// Create 3-7 portfolios per user
		foreach (var user in users)
		{
			var portfolioCount = random.Next(3, 8);
			var selectedStocks = stocks.OrderBy(x => random.Next()).Take(portfolioCount).ToList();

			foreach (var stock in selectedStocks)
			{
				// Check if this combination already exists
				var existingPortfolio = portfolios.FirstOrDefault(p => p.UserId == user.Id && p.StockId == stock.Id);
				if (existingPortfolio == null)
				{
					portfolios.Add(new Portfolio
					{
						UserId = user.Id,
						StockId = stock.Id,
						User = user,
						Stock = stock
					});
				}
			}
		}

		_context.Portfolios.AddRange(portfolios);
		await _context.SaveChangesAsync();

		_logger.LogInformation("Created {Count} portfolio entries", portfolios.Count);
	}
}
