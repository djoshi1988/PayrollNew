using System;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;

namespace PayrollPro.Payrolls
{
    public class PayrollApproval : AuditedEntity<Guid>
    {
        public Guid PayrollRunId { get; set; }
        public ApprovalType ApprovalType { get; set; }
        public int ApprovalSequence { get; set; }
        public Guid? ApproverId { get; set; }
        public string ApproverName { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string ApprovalComments { get; set; }
        public bool IsApproved { get; set; }
        public string ApprovalSignature { get; set; }
        public string IpAddress { get; set; }
        public DateTime? ReminderSentDate { get; set; }
        
        // Navigation Properties
        public virtual PayrollRun PayrollRun { get; set; }
        
        protected PayrollApproval()
        {
        }
        
        public PayrollApproval(
            Guid id,
            Guid payrollRunId,
            ApprovalType approvalType,
            int approvalSequence) : base(id)
        {
            PayrollRunId = payrollRunId;
            ApprovalType = approvalType;
            ApprovalSequence = approvalSequence;
            IsApproved = false;
        }
        
        public void Approve(Guid approverId, string approverName, string? comments = null, string? signature = null, string? ipAddress = null)
        {
            ApproverId = approverId;
            ApproverName = approverName;
            ApprovedDate = DateTime.UtcNow;
            ApprovalComments = comments;
            ApprovalSignature = signature;
            IpAddress = ipAddress;
            IsApproved = true;
        }
        
        public void SetReminder()
        {
            ReminderSentDate = DateTime.UtcNow;
        }
    }
}