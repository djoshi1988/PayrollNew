using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace PayrollPro.Payrolls
{
    public interface IPayrollApprovalRepository : IRepository<PayrollApproval, Guid>
    {
        Task<List<PayrollApproval>> GetByPayrollRunAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default);
        
        Task<List<PayrollApproval>> GetPendingApprovalsAsync(
            Guid? approverId = null,
            CancellationToken cancellationToken = default);
        
        Task<PayrollApproval> GetNextPendingApprovalAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default);
        
        Task<bool> HasPendingApprovalsAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default);
    }
}