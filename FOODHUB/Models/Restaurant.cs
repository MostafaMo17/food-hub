using System.ComponentModel.DataAnnotations;

namespace FOODHUB.Models;

public class Restaurant
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string Address { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}
