using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Fusion_API.Models;

namespace Fusion_API.Dtos;

public class OrderHeaderCreateDTO
{

  [Required]
  public string PickUpName { get; set; } = string.Empty;
  [Required]
  public string PickUpPhoneNumber { get; set; } = string.Empty;
  [Required]
  public string PickUpEmail { get; set; } = string.Empty;
  public string ApplicationUserId { get; set; } = string.Empty;
  public Double OrderTotal { get; set; }
  public string Status { get; set; } = string.Empty;
  public int TotalItem { get; set; }
  public List<OrderDetailCreateDTO> OrderDetailCreateDTOs { get; set; } = new();

}
