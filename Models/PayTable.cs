using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PayTableCrudMvcApp.Models;

public class PayTable
{
    public int PayTableId { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Pay Table")]
    [JsonPropertyName("payTableCode")]
    public string PayTableCode { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    [JsonPropertyName("startDate")]
    public DateTime StartDate { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    [JsonPropertyName("endDate")]
    public DateTime EndDate { get; set; }

    [Required]
    [StringLength(10)]
    [Display(Name = "Pay Plan")]
    [JsonPropertyName("payPlan")]
    public string PayPlan { get; set; } = string.Empty;

    [Required]
    [StringLength(10)]
    [JsonPropertyName("grade")]
    public string Grade { get; set; } = string.Empty;

    [Required]
    [StringLength(10)]
    [JsonPropertyName("step")]
    public string Step { get; set; } = string.Empty;

    [Required]
    [Range(0, 999999999)]
    [DataType(DataType.Currency)]
    [Display(Name = "Basic Salary")]
    [JsonPropertyName("basicSalary")]
    public decimal BasicSalary { get; set; }
}
