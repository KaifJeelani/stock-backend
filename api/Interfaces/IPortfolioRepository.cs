using api.model;


namespace api.Interfaces
{
    public interface IPortfolioRepository
    {
        public Task<List<Stock>> GetUserPortfolioAsync(AppUser user);
        public Task<Portfolio> CreatePortfolioAsync(Portfolio portfolio);

        public Task<Portfolio> DeletePortfolioAsync(AppUser user, string symbol);
    }
}
