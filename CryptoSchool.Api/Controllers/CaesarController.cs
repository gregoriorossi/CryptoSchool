using CryptoSchool.Api.Exceptions;
using CryptoSchool.Api.Models.Requests.Caesar;
using CryptoSchool.Core;
using CryptoSchool.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CryptoSchool.Api.Controllers;

[ApiController]
[Route(Consts.DefaultApiRoute)]
public class CaesarController : ControllerBase
{
    private readonly ICaesarCipher _caesarCipher;

    public CaesarController(ICaesarCipher cipherService)
    {
        _caesarCipher = cipherService;
    }

    [HttpPost("encrypt")]
    public IActionResult Encrypt([FromBody] EncryptRequest request)
    {
        if (!IsValidMessage(request, out string error))
        {
            throw new InvalidMessageException(error);
        }

        string encryptedMessage = _caesarCipher.Encrypt(request.PlainText, request.ShiftBy);
        
        return Ok(encryptedMessage);
    }

    [HttpPost("decrypt")]
    public IActionResult Decrypt([FromBody] DecryptRequest request)
    {
        if (!IsValidMessage(request, out string error))
        {
            throw new InvalidMessageException(error);
        }

        string decryptedMessage = _caesarCipher.Decrypt(request.CipherText, request.ShiftedBy);
       
        return Ok(decryptedMessage);
    }

    private bool IsValidMessage(EncryptRequest request, out string error)
    {
        bool result = IsValidMessage(request.PlainText, request.ShiftBy, out error);
        return result;
    }

    private bool IsValidMessage(DecryptRequest request, out string error)
    {
        bool result = IsValidMessage(request.CipherText, request.ShiftedBy, out error);
        return result;
    }

    private bool IsValidMessage(string message, char shiftBy, out string error)
    {
        error = string.Empty;
        if (!message.All(AlphabetHelper.IsValidCharacter))
        {
            error = "Invalid message. Only letters and spaces are allowed.";
            return false;
        }

        if (!AlphabetHelper.IsValidCharacter(shiftBy))
        {
            error = "Invalid shift value. Only letters and spaces are allowed.";
            return false;
        }

        return true;
    }
}
