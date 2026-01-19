using api.Helpers;
using api.model;
using Dtos.Stocks;

namespace api.Interfaces
{
    public interface IStockRepository
    {
    public Task<List<Stock>> GetAllAsync(QueryObject query);
    public Task<Stock?> GetByIdAsync(int id);
    public Task<Stock?> GetBySymbolAsync(string  symbol);
    public Task<Stock> CreateAsync(Stock stockModel);
    public Task<Stock?> UpdateAsync(int id, UpdateStockRequestDto stockDto);
    public Task<Stock> DeleteAsync(int id);
    public Task<bool> StockExist(int id);
    }
}
