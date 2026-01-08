using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Fusion_API.Models;

namespace Fusion_API.Dtos;

public class OrderDetailCreateDTO
{
  [Required]
  public int MenuItemId { get; set; }
  [Required]
  public int Quantity { get; set; }
  [Required]
  public string ItemName { get; set; } = string.Empty;
  [Required]
  public double Price { get; set; }

}
