using CryptoSchool.Core.Interfaces;
using CryptoSchool.Protocol.Models;
using Microsoft.AspNetCore.Mvc;

namespace CryptoSchool.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApiController : ControllerBase
{
    private readonly ICipherService _cipherService;

    public ApiController(ICipherService cipherService)
    {
        _cipherService = cipherService;
    }

    [HttpPost("send")]
    public IActionResult Send([FromBody] EncryptedMessageDto message)
    {
        string encryptedMessage = _cipherService.Encrypt(message.message);
        // is valid message
        // correct algorithm
        // message contains only letters and spaces

        //var encryptedText = _cipherService.Encode(message);

        // add destination
        return Ok(encryptedMessage);
    }

    [HttpPost("receive")]
    public IActionResult Receive([FromBody] EncodeRequest request)
    {
        // is valid message
        // correct algorithm
        // message contains only letters and spaces
        //var decryptedText = _cipherService.Decode(request);
        return Ok("ok");
    }
}
