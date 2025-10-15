using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PayrollPro.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace PayrollPro.Payrolls
{
    public class EfCorePayrollRunRepository : EfCoreRepository<PayrollProDbContext, PayrollRun, Guid>, IPayrollRunRepository
    {
        public EfCorePayrollRunRepository(IDbContextProvider<PayrollProDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        public async Task<PayrollRun> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollRuns
                .Include(x => x.Employees)
                .Include(x => x.Exceptions)
                .Include(x => x.Variances)
                .Include(x => x.Approvals)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<List<PayrollRun>> GetListWithDetailsAsync(
            int skipCount = 0,
            int maxResultCount = int.MaxValue,
            string? sorting = null,
            string? filter = null,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            var query = dbContext.PayrollRuns
                .Include(x => x.Employees)
                .Include(x => x.Exceptions)
                .Include(x => x.Variances)
                .Include(x => x.Approvals)
                .WhereIf(
                    !string.IsNullOrWhiteSpace(filter),
                    x => x.PayrollRunNumber.Contains(filter) ||
                         x.CompanyName.Contains(filter) ||
                         x.Description.Contains(filter)
                );

            if (!string.IsNullOrWhiteSpace(sorting))
            {
                query = query.OrderBy(sorting);
            }
            else
            {
                query = query.OrderByDescending(x => x.CreationTime);
            }

            return await query
                .Skip(skipCount)
                .Take(maxResultCount)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<PayrollRun>> GetByStatusAsync(
            PayrollRunStatus status,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollRuns
                .Where(x => x.Status == status)
                .OrderByDescending(x => x.CreationTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<PayrollRun>> GetByDateRangeAsync(
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollRuns
                .Where(x => x.PayPeriodStart >= startDate && x.PayPeriodEnd <= endDate)
                .OrderByDescending(x => x.PayPeriodStart)
                .ToListAsync(cancellationToken);
        }

        public async Task<PayrollRun> GetCurrentPayrollRunAsync(
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollRuns
                .Where(x => x.CompanyId == companyId && 
                           (x.Status == PayrollRunStatus.Draft || 
                            x.Status == PayrollRunStatus.Processing ||
                            x.Status == PayrollRunStatus.SoftLocked))
                .OrderByDescending(x => x.CreationTime)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<PayrollRun>> GetPendingApprovalsAsync(
            Guid? approverId = null,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            var query = dbContext.PayrollRuns
                .Include(x => x.Approvals)
                .Where(x => x.Status == PayrollRunStatus.PendingFirstApproval ||
                           x.Status == PayrollRunStatus.PendingFinalApproval);

            if (approverId.HasValue)
            {
                query = query.Where(x => x.Approvals.Any(a => 
                    a.ApproverId == approverId.Value && !a.IsApproved));
            }

            return await query
                .OrderBy(x => x.CreationTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsForPeriodAsync(
            Guid companyId,
            DateTime payPeriodStart,
            DateTime payPeriodEnd,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollRuns
                .AnyAsync(x => x.CompanyId == companyId &&
                              x.PayPeriodStart == payPeriodStart &&
                              x.PayPeriodEnd == payPeriodEnd,
                         cancellationToken);
        }
    }
}