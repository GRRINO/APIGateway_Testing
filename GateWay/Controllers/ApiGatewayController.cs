using Microsoft.AspNetCore.Mvc;

namespace Gateway.Controllers
{
    [ApiController]
    [Route("gateway")]
    [ApiExplorerSettings(GroupName = "Gateway Routes")]
    public class ApiGatewayController : ControllerBase
    {
        
    
            // This endpoint is ONLY for Swagger visibility
            [HttpGet("users")]
            public IActionResult Users()
            {
                return Ok(new
                {
                    Note = "This endpoint is proxied by Ocelot to /api/Users",
                    Example = "/gateway/users"
                });
            }
        
    }

}


