using System;
using System.Collections.Generic;
using System.Text;

namespace BL_CodeGuardAI.Shared.DTOs
{
    public class AuditRequest
    {
        public string FileName { get; set; } = "Code.cs";
        public string SourceCode { get; set; } = string.Empty;
    }
}
