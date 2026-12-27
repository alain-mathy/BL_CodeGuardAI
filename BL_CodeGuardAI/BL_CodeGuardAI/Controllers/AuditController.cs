using BL_CodeGuardAI.Shared.DTOs;
using BL_CodeGuardAI.Shared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_CodeGuardAI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditController : ControllerBase
    {
        private readonly IAuditService _auditService;

        public AuditController(IAuditService auditService)
        {
            _auditService = auditService;
        }

        [HttpPost("analyze")]
        public async Task<ActionResult<AuditReport>> Analyze([FromBody] AuditRequest request)
        {
            var result = await _auditService.AnalyzeCodeAsync(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
