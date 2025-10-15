using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace PayrollPro.Payrolls
{
    public interface IPayrollVarianceRepository : IRepository<PayrollVariance, Guid>
    {
        Task<List<PayrollVariance>> GetByPayrollRunAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default);
        
        Task<List<PayrollVariance>> GetSignificantVariancesAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default);
        
        Task<List<PayrollVariance>> GetByEmployeeAsync(
            Guid employeeId,
            CancellationToken cancellationToken = default);
    }
}