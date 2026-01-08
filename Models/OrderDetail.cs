using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Fusion_API.Models;

public class OrderDetail
{
  [Key]
  public int OrderDetailId { get; set; }
  [Required]
  public int OrderHeaderId { get; set; }
  [ForeignKey("OrderHeaderId")]
  [JsonIgnore]
  public OrderHeader? OrderHeader { get; set; }
  [Required]
  public int MenuItemId { get; set; }
  [ForeignKey("MenuItemId")]
  public MenuItems? MenuItems { get; set; }
  [Required]
  public int Quantity { get; set; }
  [Required]
  public string ItemName { get; set; } = string.Empty;
  [Required]
  public double Price { get; set; }
  public int? Rating { get; set; } = null;

}
