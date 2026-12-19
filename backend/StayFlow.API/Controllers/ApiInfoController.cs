using Microsoft.AspNetCore.Mvc;

namespace StayFlow.API.Controllers;

[ApiController]
[Route("/")]
public sealed class ApiInfoController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() =>
        Ok(new
        {
            name = "StayFlow API",
            openApi = "/openapi/v1.json"
        });
}
