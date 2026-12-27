using BL_CodeGuardAI.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_CodeGuardAI.Shared.Interfaces
{
    public interface IAuditService
    {
        Task<AuditReport> AnalyzeCodeAsync(AuditRequest request);
    }
}
