using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AgentController : ControllerBase
{
    private readonly AgentService _agentService;
    public AgentController(AgentService agentService)
    {
        _agentService = agentService;
    }

    [HttpPost("run")]
    public async Task<IActionResult> RunAgent([FromBody] AgentRequest request)
    {
        var result = await _agentService.RunAgentAsync(request.UserMessage);
        return Ok(result);
    }
}

public class AgentRequest
{
    public string UserMessage { get; set; } = string.Empty;
}
