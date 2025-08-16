using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Extensions;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("portfolios")]
    public class PortfolioController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly IStockRepository _stockRepo;
        private readonly IPortfolioRepository _portfolioRepo;

        public PortfolioController(UserManager<User> userManager, IStockRepository stockRepo, IPortfolioRepository portfolioRepo)
        {
            _userManager = userManager;
            _stockRepo = stockRepo;
            _portfolioRepo = portfolioRepo;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetPortfolio()
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var username = User.GetUsername();
            if (string.IsNullOrEmpty(username))
            {
                return BadRequest("Unable to get username from claims");
            }

            var user = await _userManager.FindByNameAsync(username);
            if (user == null)
            {
                return NotFound("User not found");
            }

            var portfolio = await _portfolioRepo.GetPortfolioAsync(user);
            return Ok(portfolio);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddToPortfolio([FromQuery] string symbol)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var username = User.GetUsername();
            if (string.IsNullOrEmpty(username))
            {
                return BadRequest("Unable to get username from claims");
            }

            var user = await _userManager.FindByNameAsync(username);
            if (user == null)
            {
                return NotFound("User not found");
            }

            var stock = await _stockRepo.GetBySymbolAsync(symbol);
            if (stock == null)
            {
                return NotFound("Stock not found");
            }

            var portfolio = new Portfolio
            {
                UserId = user.Id,
                StockId = stock.Id,
                User = user,
                Stock = stock
            };

            if (await _portfolioRepo.CheckIfStockInPortfolioAsync(user, symbol))
            {
                return BadRequest("Stock already in portfolio");
            }

            var createdPortfolio = await _portfolioRepo.AddToPortfolioAsync(portfolio);

            // Return 201 Created with the created portfolio object and location
            return CreatedAtAction(
                nameof(GetPortfolio),
                new { },
                new
                {
                    message = "Stock successfully added to portfolio",
                    stock = new
                    {
                        symbol = stock.Symbol,
                        companyName = stock.CompanyName,
                        price = stock.Purchase
                    }
                }
            );
        }

        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> RemoveFromPortfolio([FromQuery] string symbol)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var username = User.GetUsername();
            if (string.IsNullOrEmpty(username))
            {
                return BadRequest("Unable to get username from claims");
            }

            var user = await _userManager.FindByNameAsync(username);
            if (user == null)
            {
                return NotFound("User not found");
            }

            if (await _portfolioRepo.CheckIfStockInPortfolioAsync(user, symbol))
            {
                await _portfolioRepo.RemoveFromPortfolioAsync(user, symbol);
            }
            else
            {
                return BadRequest("Stock is not in your portfolio!");
            }

            return NoContent();
        }
    }
}