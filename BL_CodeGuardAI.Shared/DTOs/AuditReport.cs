using System;
using System.Collections.Generic;
using System.Text;

namespace BL_CodeGuardAI.Shared.DTOs
{
    public class AuditReport
    {
        public bool Success { get; set; } = true;
        public string? ErrorMessage { get; set; }
        public int QualityScore { get; set; } // Calculé côté serveur (0 à 100)
        public string Summary { get; set; } = string.Empty;
        public List<CodeIssue> Issues { get; set; } = new();
        public string RefactoredCode { get; set; } = string.Empty;
    }
}
