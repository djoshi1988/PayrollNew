using System;
using System.ComponentModel.DataAnnotations;
using PayrollPro.Payrolls;
using Volo.Abp.Application.Dtos;

namespace PayrollPro.Payrolls
{
    public class PayrollApprovalDto : FullAuditedEntityDto<Guid>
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
        
        public string ApprovalTypeDisplay => ApprovalType.ToString().Replace("Approval", " Approval");
        public string StatusDisplay => IsApproved ? "Approved" : "Pending";
        public string ApprovalDateDisplay => ApprovedDate?.ToString("MM/dd/yyyy HH:mm") ?? "Pending";
    }
    
    public class PayrollApprovalCreateDto
    {
        [Required]
        public Guid PayrollRunId { get; set; }
        
        [Required]
        public ApprovalType ApprovalType { get; set; }
        
        [Required]
        public int ApprovalSequence { get; set; }
    }
    
    public class PayrollApprovalSubmitDto
    {
        [MaxLength(500)]
        public string ApprovalComments { get; set; }
        
        [MaxLength(1000)]
        public string ApprovalSignature { get; set; }
        
        public bool IsApproved { get; set; } = true;
    }
}