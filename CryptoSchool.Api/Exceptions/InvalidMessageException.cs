namespace CryptoSchool.Api.Exceptions;

public sealed class InvalidMessageException(string message) : Exception(message)
{
}
