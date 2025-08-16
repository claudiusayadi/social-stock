using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories;

public class PortfolioRepository : IPortfolioRepository
{
    private readonly ApplicationDBContext _context;

    public PortfolioRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<Portfolio> AddToPortfolioAsync(Portfolio portfolio)
    {
        await _context.Portfolios.AddAsync(portfolio);
        await _context.SaveChangesAsync();

        return portfolio;
    }

    public async Task<bool> CheckIfStockInPortfolioAsync(User user, string symbol)
    {
        return await _context.Portfolios.AnyAsync(p => p.UserId == user.Id && p.Stock.Symbol == symbol);
    }

    public async Task<List<Stock>> GetPortfolioAsync(User user)
    {
        return await _context.Portfolios
                        .Where(p => p.UserId == user.Id)
                        .Select(stock => new Stock
                        {
                            Id = stock.Stock.Id,
                            Symbol = stock.Stock.Symbol,
                            CompanyName = stock.Stock.CompanyName,
                            Purchase = stock.Stock.Purchase,
                            LastDiv = stock.Stock.LastDiv,
                            Industry = stock.Stock.Industry,
                            MarketCap = stock.Stock.MarketCap
                        }).ToListAsync();
    }

    public async Task<Portfolio?> RemoveFromPortfolioAsync(User user, string symbol)
    {
        var portfolio = await _context.Portfolios.FirstOrDefaultAsync(p => p.UserId == user.Id && p.Stock.Symbol == symbol);
        if (portfolio == null)
        {
            return null;
        }

        _context.Portfolios.Remove(portfolio);
        await _context.SaveChangesAsync();

        return portfolio;
    }
}
