using System;
using api.model;
using Data;
using Dtos.Stocks;

namespace api.Mappers;

public static class StockMapper
{
  public static StockDto ToStockDto(this Stock stockModel)
  {
    return new StockDto
    {
      Id = stockModel.Id,
      Symbol = stockModel.Symbol,
      CompanyName = stockModel.CompanyName,
      Purchase = stockModel.Purchase,
      LastDiv = stockModel.LastDiv,
      Industry = stockModel.Industry,
      Marketcap = stockModel.Marketcap,
      Comments = stockModel.Comments.Select(c => c.ToCommentDto()).ToList()

    };
  }

  public static Stock ToStock(this CreateStockRequestDto stockDto)
  {
    return new Stock
    {
      Symbol = stockDto.Symbol,
      CompanyName = stockDto.CompanyName,
      Purchase = stockDto.Purchase,
      LastDiv = stockDto.LastDiv,
      Industry = stockDto.Industry,
      Marketcap = stockDto.Marketcap
    };
  }
}
