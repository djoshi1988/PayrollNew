using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace PayrollPro.Payrolls
{
    public interface IPayrollExceptionRepository : IRepository<PayrollException, Guid>
    {
        Task<List<PayrollException>> GetByPayrollRunAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default);
        
        Task<List<PayrollException>> GetUnresolvedExceptionsAsync(
            Guid? payrollRunId = null,
            CancellationToken cancellationToken = default);
        
        Task<List<PayrollException>> GetByEmployeeAsync(
            Guid employeeId,
            CancellationToken cancellationToken = default);
        
        Task<List<PayrollException>> GetByTypeAsync(
            PayrollExceptionType exceptionType,
            CancellationToken cancellationToken = default);
        
        Task<int> GetUnresolvedCountAsync(
            Guid payrollRunId,
            CancellationToken cancellationToken = default);
    }
}