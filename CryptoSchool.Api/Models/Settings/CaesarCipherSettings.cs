using CryptoSchool.Core;
using System.ComponentModel.DataAnnotations;

namespace CryptoSchool.Api.Models.Settings;

public class CaesarCipherSettings : IValidatableObject
{
    [Required]
    public required string ShiftBy { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(ShiftBy) || ShiftBy.Length != 1)
        {
            yield return new ValidationResult(
                "ShiftBy is required and must be a single character.",
                new[] { nameof(ShiftBy) });
        }
        else
        {
            bool found= AlphabetConsts.AlphabetToIndex.TryGetValue(ShiftBy[0], out var index);

            if (!found)
            {
                yield return new ValidationResult(
                    "ShiftBy must be a valid upper-case alphabet character.",
                    new[] { nameof(ShiftBy) });
            }
        }
    }
}
