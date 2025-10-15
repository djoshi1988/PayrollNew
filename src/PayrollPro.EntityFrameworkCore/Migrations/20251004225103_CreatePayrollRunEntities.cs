using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PayrollPro.Migrations
{
    /// <inheritdoc />
    public partial class CreatePayrollRunEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppPayrollRuns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PayrollRunNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    RunType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PayPeriodStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PayPeriodEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PayDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalGrossPay = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalNetPay = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalDeductions = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalTaxes = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalEmployees = table.Column<int>(type: "int", nullable: false),
                    ProcessedEmployees = table.Column<int>(type: "int", nullable: false),
                    ExceptionCount = table.Column<int>(type: "int", nullable: false),
                    SoftLockDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HardLockDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FirstApprovalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FinalApprovalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FinalizedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DisbursementDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AuditTrail = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppPayrollRuns", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppPayrollApprovals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayrollRunId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApprovalType = table.Column<int>(type: "int", nullable: false),
                    ApprovalSequence = table.Column<int>(type: "int", nullable: false),
                    ApproverId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApproverName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovalComments = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    ApprovalSignature = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReminderSentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppPayrollApprovals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppPayrollApprovals_AppPayrollRuns_PayrollRunId",
                        column: x => x.PayrollRunId,
                        principalTable: "AppPayrollRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppPayrollExceptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayrollRunId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsResolved = table.Column<bool>(type: "bit", nullable: false),
                    Resolution = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ResolvedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ResolvedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExceptionData = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppPayrollExceptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppPayrollExceptions_AppPayrollRuns_PayrollRunId",
                        column: x => x.PayrollRunId,
                        principalTable: "AppPayrollRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppPayrollRunEmployees",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayrollRunId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RegularHours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OvertimeHours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HourlyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GrossPay = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetPay = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FederalTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProvincialTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StateTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SocialSecurityTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MedicareTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CppContribution = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EiContribution = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BenefitDeductions = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OtherDeductions = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    YtdGross = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    YtdCpp = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    YtdEi = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    YtdFederalTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    YtdProvincialTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HasExceptions = table.Column<bool>(type: "bit", nullable: false),
                    IsProcessed = table.Column<bool>(type: "bit", nullable: false),
                    ProcessedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BankTransitNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BankAccountNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppPayrollRunEmployees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppPayrollRunEmployees_AppPayrollRuns_PayrollRunId",
                        column: x => x.PayrollRunId,
                        principalTable: "AppPayrollRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppPayrollVariances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayrollRunId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmployeeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    VarianceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PreviousValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CurrentValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VarianceAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VariancePercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExceedsThreshold = table.Column<bool>(type: "bit", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppPayrollVariances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppPayrollVariances_AppPayrollRuns_PayrollRunId",
                        column: x => x.PayrollRunId,
                        principalTable: "AppPayrollRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollApprovals_ApprovalType_ApprovalSequence",
                table: "AppPayrollApprovals",
                columns: new[] { "ApprovalType", "ApprovalSequence" });

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollApprovals_ApproverId",
                table: "AppPayrollApprovals",
                column: "ApproverId");

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollApprovals_PayrollRunId",
                table: "AppPayrollApprovals",
                column: "PayrollRunId");

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollExceptions_EmployeeId",
                table: "AppPayrollExceptions",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollExceptions_IsResolved",
                table: "AppPayrollExceptions",
                column: "IsResolved");

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollExceptions_PayrollRunId",
                table: "AppPayrollExceptions",
                column: "PayrollRunId");

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollExceptions_Type",
                table: "AppPayrollExceptions",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollRunEmployees_PayrollRunId_EmployeeId",
                table: "AppPayrollRunEmployees",
                columns: new[] { "PayrollRunId", "EmployeeId" });

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollRuns_CompanyId",
                table: "AppPayrollRuns",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollRuns_PayrollRunNumber",
                table: "AppPayrollRuns",
                column: "PayrollRunNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollRuns_Status",
                table: "AppPayrollRuns",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollVariances_EmployeeId",
                table: "AppPayrollVariances",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollVariances_ExceedsThreshold",
                table: "AppPayrollVariances",
                column: "ExceedsThreshold");

            migrationBuilder.CreateIndex(
                name: "IX_AppPayrollVariances_PayrollRunId",
                table: "AppPayrollVariances",
                column: "PayrollRunId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppPayrollApprovals");

            migrationBuilder.DropTable(
                name: "AppPayrollExceptions");

            migrationBuilder.DropTable(
                name: "AppPayrollRunEmployees");

            migrationBuilder.DropTable(
                name: "AppPayrollVariances");

            migrationBuilder.DropTable(
                name: "AppPayrollRuns");
        }
    }
}
