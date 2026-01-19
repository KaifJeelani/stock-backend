using api.Extensions;
using api.Interfaces;
using api.model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace api.controllers
{
    [Route("api/portfolio")]
    [ApiController]
    public class PortfolioController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IStockRepository _stockRepo;
        private readonly IPortfolioRepository _portfolioRepo;
        public PortfolioController(IStockRepository stockRepo, UserManager<AppUser> userManager, IPortfolioRepository portfolioRepo)
        {
            _userManager = userManager;
            _stockRepo = stockRepo;
            _portfolioRepo = portfolioRepo;

        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUserPortfolio()
        {

            var username = User.GetUsername();
            var AppUser = await _userManager.FindByNameAsync(username);
            var UserPortfolio = await _portfolioRepo.GetUserPortfolioAsync(AppUser);
            return Ok(UserPortfolio);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddPortfolio(string Symbol)
        {

            var userName = User.GetUsername();
            if (userName == null)
            {
                return BadRequest("Username not found");
            }
            var AppUser = await _userManager.FindByNameAsync(userName);

            var StockToAdd = await _stockRepo.GetBySymbolAsync(Symbol);

            if (StockToAdd == null)
            {
                return BadRequest("Stock Not Found");
            }

            var UserPortfolio = await _portfolioRepo.GetUserPortfolioAsync(AppUser);

            if (UserPortfolio.Any(e => e.Symbol.ToLower() == Symbol.ToLower()))
            {

                return BadRequest("You cannot add same stock twice");
            }



            var PortfolioModel = new Portfolio
            {
                StockId = StockToAdd.Id,
                AppUserId = AppUser.Id,

            };


            if (PortfolioModel == null)
            {
                return null;

            }
            await _portfolioRepo.CreatePortfolioAsync(PortfolioModel);


            return Created();

        }

        [HttpDelete]
        [Authorize]

        public async Task<IActionResult> DeletePortfolio(string Symbol)
        {
            var userName = User.GetUsername();
            var AppUser = await _userManager.FindByNameAsync(userName);

            var userPortfolio = await _portfolioRepo.GetUserPortfolioAsync(AppUser);

            if (userPortfolio == null)
            {
                return NotFound();
            }

            var filteredStock = userPortfolio.Where(x => x.Symbol.ToLower() == Symbol.ToLower()).ToList();
            if(filteredStock.Any())
            {
                await _portfolioRepo.DeletePortfolioAsync(AppUser, Symbol);
            }

            else
            {
                return BadRequest("Stock not in your portfolio");
            }

            return Ok();

        }
    }
}
