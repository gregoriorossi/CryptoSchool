using System.ComponentModel.DataAnnotations;

namespace CryptoSchool.Api.Models.Requests.Caesar;

public class DecryptRequest
{
    [Required]
    public required string CipherText
    {
        get;
        init => field = value?.ToUpperInvariant()!;
    }

    [Required]
    public required char ShiftedBy { get; init; }
}
