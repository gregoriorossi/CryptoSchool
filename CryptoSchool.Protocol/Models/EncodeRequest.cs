namespace CryptoSchool.Protocol.Models;

public sealed record EncodeRequest
    (
    string algorithmId,
    string message)
{
}
