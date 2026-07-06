using Microsoft.AspNetCore.Mvc;

namespace semantic_api.Controllers;

[ApiController]
[Route("[controller]")]
public class LexicalController : ControllerBase
{
    [HttpGet(Name = "GetLexical")]
    public IActionResult Get()
    {
        return Ok(new { message = "Lexical endpoint works!" });
    }
}
