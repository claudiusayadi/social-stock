using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.Interfaces
{
    public interface IPortfolioRepository
    {
        Task<List<Stock>> GetPortfolioAsync(User user);
        Task<Portfolio> AddToPortfolioAsync(Portfolio portfolio);
        Task<bool> CheckIfStockInPortfolioAsync(User user, string symbol);
        Task<Portfolio?> RemoveFromPortfolioAsync(User user, string symbol);
    }
}