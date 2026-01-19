using System;
using api.Dtos.Comments;
using api.model;

namespace Dtos.Stocks;

public class StockDto
{
  public int Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public decimal Purchase { get; set; }

    public decimal LastDiv { get; set; }
    public string Industry { get; set; }= string.Empty;
    public long Marketcap { get; set; }

    public List<CommentDto> Comments { get; set; }

}
