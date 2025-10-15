using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace PayrollPro.Payrolls
{
    public class PayrollException : FullAuditedEntity<Guid>
    {
        public Guid PayrollRunId { get; set; }
        public Guid? EmployeeId { get; set; }
        public PayrollExceptionType Type { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Severity { get; set; } // High, Medium, Low
        public bool IsResolved { get; set; }
        public string Resolution { get; set; }
        public Guid? ResolvedBy { get; set; }
        public DateTime? ResolvedDate { get; set; }
        
        // Exception Data (JSON)
        public string ExceptionData { get; set; }
        
        // Navigation Properties
        public virtual PayrollRun PayrollRun { get; set; }
        
        protected PayrollException()
        {
        }
        
        public PayrollException(
            Guid id,
            Guid payrollRunId,
            PayrollExceptionType type,
            string title,
            string description,
            string severity = "Medium") : base(id)
        {
            PayrollRunId = payrollRunId;
            Type = type;
            Title = title;
            Description = description;
            Severity = severity;
            IsResolved = false;
        }
        
        public void Resolve(string resolution, Guid resolvedBy)
        {
            IsResolved = true;
            Resolution = resolution;
            ResolvedBy = resolvedBy;
            ResolvedDate = DateTime.UtcNow;
        }
    }
}