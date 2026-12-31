using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TowerFight.API.Models;

public record InsertHighscoreRequest : IValidatableObject
{
    [Required]
    public byte? Difficulty { get; init; }

    [Required]
    public int? Score { get; init; }

    [Required]
    [StringLength(32)]
    public string? Name { get; init; } 

    [StringLength(16)]
    public string? Bonus { get; init; }

    public string? Hash { get; init; }

    public Guid? Guid { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Bonus is not null && Encoding.UTF8.GetByteCount(Bonus) > 16)
        {
            yield return new ValidationResult("Bonus must be at most 16 UTF-8 bytes.", [nameof(Bonus)]);
        }
    }
}
