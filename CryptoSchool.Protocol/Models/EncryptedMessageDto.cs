namespace CryptoSchool.Protocol.Models;

public sealed record EncryptedMessageDto
    (
    Guid messageId, 
    string sender,
    string message,
    string algorithm)
{
}
