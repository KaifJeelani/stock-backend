using System;
using System.ComponentModel.DataAnnotations;

namespace Dtos.Stocks;


public class CreateStockRequestDto
{


  [Required]
  [MaxLength(10, ErrorMessage = "Symbol cannot be over 10 characters")]
  public string Symbol { get; set; } = string.Empty;

  [Required]
  [MaxLength(50, ErrorMessage = "CompanyName cannot be over 50 characters")]
  public string CompanyName { get; set; } = string.Empty;

  [Required]
  [Range(1, 10000000000)]
  public decimal Purchase { get; set; }

  [Required]
  [Range(0.001, 100)]
  public decimal LastDiv { get; set; }

  [Required]
  [MaxLength(30, ErrorMessage = "Industry cannot be over 30 characters")]
  public string Industry { get; set; } = string.Empty;

  [Required]
  [Range(1,5000000000)]
  public long Marketcap { get; set; }
}
