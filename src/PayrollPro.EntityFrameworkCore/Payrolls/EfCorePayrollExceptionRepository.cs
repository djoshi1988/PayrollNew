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
    public class EfCorePayrollExceptionRepository : EfCoreRepository<PayrollProDbContext, PayrollException, Guid>, IPayrollExceptionRepository
    {
        public EfCorePayrollExceptionRepository(IDbContextProvider<PayrollProDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        public async Task<List<PayrollException>> GetByPayrollRunAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollExceptions
                .Where(x => x.PayrollRunId == payrollRunId)
                .OrderByDescending(x => x.CreationTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<PayrollException>> GetUnresolvedExceptionsAsync(
            Guid? payrollRunId = null,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            var query = dbContext.PayrollExceptions
                .Where(x => !x.IsResolved);

            if (payrollRunId.HasValue)
            {
                query = query.Where(x => x.PayrollRunId == payrollRunId.Value);
            }

            return await query
                .OrderByDescending(x => x.CreationTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<PayrollException>> GetByEmployeeAsync(
            Guid employeeId,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollExceptions
                .Where(x => x.EmployeeId == employeeId)
                .OrderByDescending(x => x.CreationTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<PayrollException>> GetByTypeAsync(
            PayrollExceptionType exceptionType,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollExceptions
                .Where(x => x.Type == exceptionType)
                .OrderByDescending(x => x.CreationTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<int> GetUnresolvedCountAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollExceptions
                .CountAsync(x => x.PayrollRunId == payrollRunId && !x.IsResolved, cancellationToken);
        }
    }
}