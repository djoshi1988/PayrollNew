namespace PayrollPro.Payrolls
{
    public enum PayrollRunStatus
    {
        Draft = 0,
        Processing = 1,
        SoftLocked = 2,
        HardLocked = 3,
        PendingFirstApproval = 4,
        PendingFinalApproval = 5,
        Approved = 6,
        Finalized = 7,
        Disbursed = 8,
        Reconciled = 9,
        Cancelled = 99
    }

    public enum PayrollRunType
    {
        Regular = 0,
        Bonus = 1,
        Commission = 2,
        Correction = 3,
        Supplemental = 4,
        YearEnd = 5,
        Final = 6
    }

    public enum ApprovalType
    {
        PayrollLead = 1,
        Finance = 2
    }

    public enum PayrollArtifactType
    {
        Payslip = 1,
        BankFile = 2,
        ThirdPartyPaymentFile = 3,
        StatutoryRemittanceWorksheet = 4,
        GlJournalBatch = 5,
        ApprovalPackage = 6
    }
}