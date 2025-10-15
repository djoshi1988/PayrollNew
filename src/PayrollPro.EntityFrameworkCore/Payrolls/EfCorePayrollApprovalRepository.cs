using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PayrollPro.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace PayrollPro.Payrolls
{
    public class EfCorePayrollApprovalRepository : EfCoreRepository<PayrollProDbContext, PayrollApproval, Guid>, IPayrollApprovalRepository
    {
        public EfCorePayrollApprovalRepository(IDbContextProvider<PayrollProDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        public async Task<List<PayrollApproval>> GetByPayrollRunAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollApprovals
                .Where(x => x.PayrollRunId == payrollRunId)
                .OrderBy(x => x.ApprovalSequence)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<PayrollApproval>> GetPendingApprovalsAsync(
            Guid? approverId = null,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            var query = dbContext.PayrollApprovals
                .Where(x => !x.IsApproved);

            if (approverId.HasValue)
            {
                query = query.Where(x => x.ApproverId == approverId.Value);
            }

            return await query
                .OrderBy(x => x.CreationTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<PayrollApproval> GetNextPendingApprovalAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollApprovals
                .Where(x => x.PayrollRunId == payrollRunId && !x.IsApproved)
                .OrderBy(x => x.ApprovalSequence)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> HasPendingApprovalsAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollApprovals
                .AnyAsync(x => x.PayrollRunId == payrollRunId && !x.IsApproved, cancellationToken);
        }
    }
}