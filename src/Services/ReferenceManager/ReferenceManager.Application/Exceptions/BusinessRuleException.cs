using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Exceptions
{
    /// <summary>
    /// İş kuralı ihlalinde fırlatılır (400)
    /// </summary>
    public class BusinessRuleException : Exception
    {
        public string RuleName { get; }

        public BusinessRuleException(string message) : base(message)
        {
            RuleName = string.Empty;
        }

        public BusinessRuleException(string ruleName, string message) : base(message)
        {
            RuleName = ruleName;
        }
    }
}
