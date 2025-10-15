namespace PayrollPro.Payrolls;

public enum PayrollExceptionType
{
    InvalidPayRate = 1,
    ExcessiveHours = 2,
    MissingDeductions = 3,
    TaxCalculationError = 4,
    BankingInformationMissing = 5,
    InvalidEmployeeData = 6,
    SystemError = 7,
    ComplianceViolation = 8,
    DataIntegrityIssue = 9,
    ApprovalRequired = 10
}