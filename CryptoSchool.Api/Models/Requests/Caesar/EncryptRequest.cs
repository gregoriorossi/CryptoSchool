using System.ComponentModel.DataAnnotations;

namespace CryptoSchool.Api.Models.Requests.Caesar;

public class EncryptRequest
{
    [Required]
    public required string PlainText
    {
        get;
        init => field = value?.ToUpperInvariant()!;
    }

    [Required]
    public required char ShiftBy { get; init; }
}
