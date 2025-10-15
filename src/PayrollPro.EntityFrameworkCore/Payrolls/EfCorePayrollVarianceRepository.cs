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
    public class EfCorePayrollVarianceRepository : EfCoreRepository<PayrollProDbContext, PayrollVariance, Guid>, IPayrollVarianceRepository
    {
        public EfCorePayrollVarianceRepository(IDbContextProvider<PayrollProDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        public async Task<List<PayrollVariance>> GetByPayrollRunAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollVariances
                .Where(x => x.PayrollRunId == payrollRunId)
                .OrderByDescending(x => x.ExceedsThreshold)
                .ThenByDescending(x => Math.Abs(x.VariancePercentage))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<PayrollVariance>> GetSignificantVariancesAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollVariances
                .Where(x => x.PayrollRunId == payrollRunId && x.ExceedsThreshold)
                .OrderByDescending(x => Math.Abs(x.VariancePercentage))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<PayrollVariance>> GetByEmployeeAsync(
            Guid employeeId,
            CancellationToken cancellationToken = default)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.PayrollVariances
                .Where(x => x.EmployeeId == employeeId)
                .OrderByDescending(x => x.PayrollRunId)
                .ToListAsync(cancellationToken);
        }
    }
}