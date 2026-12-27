using System;
using System.Collections.Generic;
using System.Text;

namespace BL_CodeGuardAI.Shared.DTOs
{
    public class CodeIssue
    {
        public int LineNumber { get; set; }
        public string Category { get; set; } = string.Empty; // Security, Performance, CleanCode
        public string Severity { get; set; } = string.Empty; // High, Medium, Low
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string SuggestedFix { get; set; } = string.Empty;
    }
}
