using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace PayrollPro.Payrolls
{
    public interface IPayrollRunRepository : IRepository<PayrollRun, Guid>
    {
        Task<PayrollRun> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
        
        Task<List<PayrollRun>> GetListWithDetailsAsync(
            int skipCount = 0,
            int maxResultCount = int.MaxValue,
            string? sorting = null,
            string? filter = null,
            CancellationToken cancellationToken = default);
        
        Task<List<PayrollRun>> GetByStatusAsync(
            PayrollRunStatus status,
            CancellationToken cancellationToken = default);
        
        Task<List<PayrollRun>> GetByDateRangeAsync(
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default);
        
        Task<PayrollRun> GetCurrentPayrollRunAsync(
            Guid companyId,
            CancellationToken cancellationToken = default);
        
        Task<List<PayrollRun>> GetPendingApprovalsAsync(
            Guid? approverId = null,
            CancellationToken cancellationToken = default);
        
        Task<bool> ExistsForPeriodAsync(
            Guid companyId,
            DateTime payPeriodStart,
            DateTime payPeriodEnd,
            CancellationToken cancellationToken = default);
    }
}