$(function () {
    var l = abp.localization.getResource('PayrollPro');
    var payrollRunService = payrollPro.payrolls.payrollRun;
    
    var payrollRunId = $('#Id').val();
    
    // Fallback to get ID from URL if hidden field is not available
    if (!payrollRunId) {
        payrollRunId = window.location.pathname.split('/').pop();
    }
    
    // Validate that we have a valid GUID
    if (!payrollRunId) {
        console.error('PayrollRun ID not found');
        abp.notify.error('PayrollRun ID not found');
        return;
    }

    // Initialize DataTables for each tab
    var employeesTable = $('#EmployeesTable').DataTable(abp.libs.datatables.normalizeConfiguration({
        serverSide: true,
        paging: true,
        order: [[1, "asc"]],
        searching: true,
        ajax: function (data, callback, settings) {
            payrollRunService.getEmployees(payrollRunId).then(function (result) {
                console.log('Employees data received:', result);
                console.log('Number of employees:', result ? result.length : 0);
                
                if (!result || result.length === 0) {
                    console.warn('No employees found for payroll run:', payrollRunId);
                    // Show a message in the DataTable
                    $('#EmployeesTable tbody').html('<tr><td colspan="8" class="text-center text-muted py-4"><i class="fas fa-info-circle me-2"></i>No employees have been added to this payroll run yet.</td></tr>');
                }
                
                callback({
                    data: result || [],
                    recordsTotal: result ? result.length : 0,
                    recordsFiltered: result ? result.length : 0
                });
            }).catch(function (error) {
                console.error('Error loading employees:', error);
                callback({
                    data: [],
                    recordsTotal: 0,
                    recordsFiltered: 0
                });
            });
        },
        columnDefs: [
            {
                title: l('EmployeeNumber'),
                data: "employeeNumber"
            },
            {
                title: l('EmployeeName'),
                data: "employeeName",
                render: function (data, type, row) {
                    return '<strong>' + data + '</strong>';
                }
            },
            {
                title: l('Department'),
                data: "department"
            },
            {
                title: l('RegularHours'),
                data: "regularHours",
                render: function (data) {
                    return data.toFixed(2);
                }
            },
            {
                title: l('OvertimeHours'),
                data: "overtimeHours",
                render: function (data) {
                    return data.toFixed(2);
                }
            },
            {
                title: l('GrossPay'),
                data: "grossPay",
                render: function (data) {
                    return '$' + data.toLocaleString('en-US', { minimumFractionDigits: 2 });
                }
            },
            {
                title: l('NetPay'),
                data: "netPay",
                render: function (data) {
                    return '$' + data.toLocaleString('en-US', { minimumFractionDigits: 2 });
                }
            },
            {
                title: l('Status'),
                data: "statusDisplay",
                render: function (data, type, row) {
                    if (row.hasExceptions) {
                        return '<span class="badge bg-warning">' + l('Exception') + '</span>';
                    } else if (row.isProcessed) {
                        return '<span class="badge bg-success">' + l('Processed') + '</span>';
                    } else {
                        return '<span class="badge bg-secondary">' + l('Pending') + '</span>';
                    }
                }
            },
            {
                title: l('Actions'),
                rowAction: {
                    items: [
                        {
                            text: l('ViewDetails'),
                            action: function (data) {
                                viewEmployeeDetails(data.record);
                            }
                        },
                        {
                            text: l('EditHours'),
                            visible: function (data) {
                                return !data.record.isProcessed;
                            },
                            action: function (data) {
                                editEmployeeHours(data.record);
                            }
                        }
                    ]
                }
            }
        ]
    }));

    var exceptionsTable = $('#ExceptionsTable').DataTable(abp.libs.datatables.normalizeConfiguration({
        serverSide: true,
        paging: true,
        order: [[5, "desc"]],
        ajax: function (data, callback, settings) {
            payrollRunService.getExceptions(payrollRunId).then(function (result) {
                callback({
                    data: result,
                    recordsTotal: result.length,
                    recordsFiltered: result.length
                });
            }).catch(function (error) {
                console.error('Error loading exceptions:', error);
                callback({
                    data: [],
                    recordsTotal: 0,
                    recordsFiltered: 0
                });
            });
        },
        columnDefs: [
            {
                title: l('Employee'),
                data: "employeeName",
                render: function (data, type, row) {
                    return row.employeeNumber + ' - ' + data;
                }
            },
            {
                title: l('ExceptionType'),
                data: "exceptionTypeDisplay"
            },
            {
                title: l('Description'),
                data: "exceptionDescription"
            },
            {
                title: l('AffectedAmount'),
                data: "affectedAmount",
                render: function (data) {
                    return data ? '$' + data.toLocaleString('en-US', { minimumFractionDigits: 2 }) : '';
                }
            },
            {
                title: l('Status'),
                data: "statusDisplay",
                render: function (data, type, row) {
                    if (row.isResolved) {
                        return '<span class="badge bg-success">' + l('Resolved') + '</span>';
                    } else {
                        return '<span class="badge bg-danger">' + l('Open') + '</span>';
                    }
                }
            },
            {
                title: l('CreationTime'),
                data: "creationTime",
                render: function (data) {
                    return new Date(data).toLocaleString();
                }
            },
            {
                title: l('Actions'),
                rowAction: {
                    items: [
                        {
                            text: l('Resolve'),
                            visible: function (data) {
                                return !data.record.isResolved;
                            },
                            action: function (data) {
                                resolveException(data.record);
                            }
                        },
                        {
                            text: l('ViewDetails'),
                            action: function (data) {
                                viewExceptionDetails(data.record);
                            }
                        }
                    ]
                }
            }
        ]
    }));

    var variancesTable = $('#VariancesTable').DataTable(abp.libs.datatables.normalizeConfiguration({
        serverSide: true,
        paging: true,
        order: [[5, "desc"]],
        ajax: function (data, callback, settings) {
            payrollRunService.getVariances(payrollRunId).then(function (result) {
                callback({
                    data: result,
                    recordsTotal: result.length,
                    recordsFiltered: result.length
                });
            }).catch(function (error) {
                console.error('Error loading variances:', error);
                callback({
                    data: [],
                    recordsTotal: 0,
                    recordsFiltered: 0
                });
            });
        },
        columnDefs: [
            {
                title: l('Employee'),
                data: "employeeName",
                render: function (data, type, row) {
                    return row.employeeNumber + ' - ' + data;
                }
            },
            {
                title: l('VarianceType'),
                data: "varianceType"
            },
            {
                title: l('PreviousValue'),
                data: "previousValue",
                render: function (data) {
                    return '$' + data.toLocaleString('en-US', { minimumFractionDigits: 2 });
                }
            },
            {
                title: l('CurrentValue'),
                data: "currentValue",
                render: function (data) {
                    return '$' + data.toLocaleString('en-US', { minimumFractionDigits: 2 });
                }
            },
            {
                title: l('VarianceAmount'),
                data: "varianceAmountDisplay",
                render: function (data, type, row) {
                    var className = row.varianceAmount >= 0 ? 'variance-positive' : 'variance-negative';
                    return '<span class="' + className + '">' + data + '</span>';
                }
            },
            {
                title: l('VariancePercentage'),
                data: "variancePercentageDisplay",
                render: function (data, type, row) {
                    var className = row.variancePercentage >= 0 ? 'variance-positive' : 'variance-negative';
                    return '<span class="' + className + '">' + data + '</span>';
                }
            },
            {
                title: l('Severity'),
                data: "severityDisplay",
                render: function (data, type, row) {
                    if (row.exceedsThreshold) {
                        return '<span class="badge bg-warning">' + l('High') + '</span>';
                    } else {
                        return '<span class="badge bg-success">' + l('Normal') + '</span>';
                    }
                }
            }
        ]
    }));

    var approvalsTable = $('#ApprovalsTable').DataTable(abp.libs.datatables.normalizeConfiguration({
        serverSide: true,
        paging: true,
        order: [[1, "asc"]],
        ajax: function (data, callback, settings) {
            payrollRunService.getApprovals(payrollRunId).then(function (result) {
                callback({
                    data: result,
                    recordsTotal: result.length,
                    recordsFiltered: result.length
                });
            }).catch(function (error) {
                console.error('Error loading approvals:', error);
                callback({
                    data: [],
                    recordsTotal: 0,
                    recordsFiltered: 0
                });
            });
        },
        columnDefs: [
            {
                title: l('ApprovalType'),
                data: "approvalTypeDisplay"
            },
            {
                title: l('Sequence'),
                data: "approvalSequence"
            },
            {
                title: l('Approver'),
                data: "approverName",
                render: function (data) {
                    return data || l('NotAssigned');
                }
            },
            {
                title: l('Status'),
                data: "statusDisplay",
                render: function (data, type, row) {
                    if (row.isApproved) {
                        return '<span class="badge bg-success">' + l('Approved') + '</span>';
                    } else {
                        return '<span class="badge bg-warning">' + l('Pending') + '</span>';
                    }
                }
            },
            {
                title: l('ApprovalDate'),
                data: "approvalDateDisplay"
            },
            {
                title: l('Comments'),
                data: "approvalComments",
                render: function (data) {
                    return data || '';
                }
            },
            {
                title: l('Actions'),
                rowAction: {
                    items: [
                        {
                            text: l('Approve'),
                            visible: function (data) {
                                return !data.record.isApproved;
                            },
                            action: function (data) {
                                approvePayroll(data.record);
                            }
                        }
                    ]
                }
            }
        ]
    }));

    // Tab switching handlers
    $('#payrollTabs button[data-bs-toggle="tab"]').on('shown.bs.tab', function (e) {
        var targetTab = $(e.target).attr('data-bs-target');
        
        switch (targetTab) {
            case '#employees':
                employeesTable.columns.adjust().draw();
                break;
            case '#exceptions':
                exceptionsTable.columns.adjust().draw();
                break;
            case '#variances':
                variancesTable.columns.adjust().draw();
                break;
            case '#approvals':
                approvalsTable.columns.adjust().draw();
                break;
        }
    });

    // Action handlers
    $('#ProcessEmployeesBtn').click(function () {
        processEmployees();
    });

    $('#SoftLockBtn').click(function () {
        softLockPayroll();
    });

    $('#HardLockBtn').click(function () {
        hardLockPayroll();
    });

    $('#SubmitForApprovalBtn').click(function () {
        submitForApproval();
    });

    $('#FinalizeBtn').click(function () {
        finalizePayroll();
    });

    $('#CreateDisbursementBtn').click(function () {
        createDisbursement();
    });

    $('#NewExceptionButton').click(function () {
        createNewException();
    });

    $('#AnalyzeVariancesButton').click(function () {
        analyzeVariances();
    });

    $('#ApproveButton').click(function () {
        showApprovalModal();
    });

    $('#RejectButton').click(function () {
        showRejectionModal();
    });

    // Export handlers
    $('#ExportPayrollRegister').click(function (e) {
        e.preventDefault();
        exportPayrollRegister();
    });

    $('#ExportDirectDeposit').click(function (e) {
        e.preventDefault();
        exportDirectDepositFile();
    });

    // Function implementations
    function viewEmployeeDetails(employee) {
        // Implementation for viewing employee details
        abp.message.info('Employee Details: ' + employee.employeeName);
    }

    function editEmployeeHours(employee) {
        // Implementation for editing employee hours
        abp.message.info('Edit Hours for: ' + employee.employeeName);
    }

    function resolveException(exception) {
        abp.message.confirm(
            l('ResolveExceptionConfirmationMessage'),
            l('AreYouSure'),
            function (isConfirmed) {
                if (isConfirmed) {
                    var resolutionNotes = prompt(l('EnterResolutionNotes'));
                    if (resolutionNotes) {
                        payrollRunService.resolveException(exception.id, {
                            resolutionNotes: resolutionNotes
                        }).then(function () {
                            abp.notify.success(l('ExceptionResolved'));
                            exceptionsTable.ajax.reload();
                        });
                    }
                }
            }
        );
    }

    function viewExceptionDetails(exception) {
        // Implementation for viewing exception details
        abp.message.info('Exception Details: ' + exception.exceptionDescription);
    }

    function createNewException() {
        // Implementation for creating new exception
        abp.message.info('Create New Exception');
    }

    function analyzeVariances() {
        abp.ui.setBusy();
        payrollRunService.analyzeVariances(payrollRunId).then(function () {
            abp.notify.success(l('VarianceAnalysisCompleted'));
            variancesTable.ajax.reload();
        }).finally(function () {
            abp.ui.clearBusy();
        });
    }

    function approvePayroll(approval) {
        // Implementation for approving payroll
        var comments = prompt(l('EnterApprovalComments'));
        payrollRunService.approve(payrollRunId, {
            approvalComments: comments,
            isApproved: true
        }).then(function () {
            abp.notify.success(l('PayrollApproved'));
            location.reload();
        });
    }

    function showApprovalModal() {
        // Implementation for showing approval modal
        abp.message.info('Show Approval Modal');
    }

    function showRejectionModal() {
        // Implementation for showing rejection modal
        abp.message.info('Show Rejection Modal');
    }

    function exportPayrollRegister() {
        abp.ui.setBusy();
        payrollRunService.exportPayrollRegister(payrollRunId).then(function (result) {
            // Handle file download
            var blob = new Blob([result], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
            var url = window.URL.createObjectURL(blob);
            var a = document.createElement('a');
            a.href = url;
            a.download = 'PayrollRegister_' + payrollRunId + '.xlsx';
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
            window.URL.revokeObjectURL(url);
            
            abp.notify.success(l('PayrollRegisterExported'));
        }).finally(function () {
            abp.ui.clearBusy();
        });
    }

    function exportDirectDepositFile() {
        abp.ui.setBusy();
        payrollRunService.exportDirectDepositFile(payrollRunId).then(function (result) {
            // Handle file download
            var blob = new Blob([result], { type: 'text/plain' });
            var url = window.URL.createObjectURL(blob);
            var a = document.createElement('a');
            a.href = url;
            a.download = 'DirectDeposit_' + payrollRunId + '.txt';
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
            window.URL.revokeObjectURL(url);
            
            abp.notify.success(l('DirectDepositFileExported'));
        }).finally(function () {
            abp.ui.clearBusy();
        });
    }

    function processEmployees() {
        abp.message.confirm(
            l('ProcessEmployeesConfirmationMessage', 'Are you sure you want to process employees for this payroll run?'),
            l('AreYouSure'),
            function (isConfirmed) {
                if (isConfirmed) {
                    abp.ui.setBusy();
                    payrollRunService.processEmployees(payrollRunId).then(function () {
                        abp.notify.success(l('EmployeesProcessedSuccessfully', 'Employees have been processed successfully.'));
                        location.reload(); // Reload the page to show updated data
                    }).catch(function (error) {
                        console.error('Error processing employees:', error);
                        abp.notify.error(l('ErrorProcessingEmployees', 'An error occurred while processing employees.'));
                    }).finally(function () {
                        abp.ui.clearBusy();
                    });
                }
            }
        );
    }

    function softLockPayroll() {
        abp.message.confirm(
            l('SoftLockConfirmationMessage', 'Are you sure you want to soft lock this payroll run?'),
            l('AreYouSure'),
            function (isConfirmed) {
                if (isConfirmed) {
                    abp.ui.setBusy();
                    payrollRunService.softLock(payrollRunId).then(function () {
                        abp.notify.success(l('PayrollSoftLocked', 'Payroll run has been soft locked successfully.'));
                        location.reload();
                    }).catch(function (error) {
                        console.error('Error soft locking payroll:', error);
                        abp.notify.error(l('ErrorSoftLockingPayroll', 'An error occurred while soft locking the payroll.'));
                    }).finally(function () {
                        abp.ui.clearBusy();
                    });
                }
            }
        );
    }

    function hardLockPayroll() {
        abp.message.confirm(
            l('HardLockConfirmationMessage', 'Are you sure you want to hard lock this payroll run? This action cannot be undone.'),
            l('AreYouSure'),
            function (isConfirmed) {
                if (isConfirmed) {
                    abp.ui.setBusy();
                    payrollRunService.hardLock(payrollRunId).then(function () {
                        abp.notify.success(l('PayrollHardLocked', 'Payroll run has been hard locked successfully.'));
                        location.reload();
                    }).catch(function (error) {
                        console.error('Error hard locking payroll:', error);
                        abp.notify.error(l('ErrorHardLockingPayroll', 'An error occurred while hard locking the payroll.'));
                    }).finally(function () {
                        abp.ui.clearBusy();
                    });
                }
            }
        );
    }

    function submitForApproval() {
        abp.message.confirm(
            l('SubmitForApprovalConfirmationMessage', 'Are you sure you want to submit this payroll run for approval?'),
            l('AreYouSure'),
            function (isConfirmed) {
                if (isConfirmed) {
                    abp.ui.setBusy();
                    payrollRunService.submitForApproval(payrollRunId).then(function () {
                        abp.notify.success(l('PayrollSubmittedForApproval', 'Payroll run has been submitted for approval.'));
                        location.reload();
                    }).catch(function (error) {
                        console.error('Error submitting for approval:', error);
                        abp.notify.error(l('ErrorSubmittingForApproval', 'An error occurred while submitting for approval.'));
                    }).finally(function () {
                        abp.ui.clearBusy();
                    });
                }
            }
        );
    }

    function finalizePayroll() {
        abp.message.confirm(
            l('FinalizeConfirmationMessage', 'Are you sure you want to finalize this payroll run? This action cannot be undone.'),
            l('AreYouSure'),
            function (isConfirmed) {
                if (isConfirmed) {
                    abp.ui.setBusy();
                    payrollRunService.finalize(payrollRunId).then(function () {
                        abp.notify.success(l('PayrollFinalized', 'Payroll run has been finalized successfully.'));
                        location.reload();
                    }).catch(function (error) {
                        console.error('Error finalizing payroll:', error);
                        abp.notify.error(l('ErrorFinalizingPayroll', 'An error occurred while finalizing the payroll.'));
                    }).finally(function () {
                        abp.ui.clearBusy();
                    });
                }
            }
        );
    }

    function createDisbursement() {
        abp.message.confirm(
            l('CreateDisbursementConfirmationMessage', 'Are you sure you want to create disbursement for this payroll run?'),
            l('AreYouSure'),
            function (isConfirmed) {
                if (isConfirmed) {
                    abp.ui.setBusy();
                    payrollRunService.createDisbursement(payrollRunId).then(function () {
                        abp.notify.success(l('DisbursementCreated', 'Disbursement has been created successfully.'));
                        location.reload();
                    }).catch(function (error) {
                        console.error('Error creating disbursement:', error);
                        abp.notify.error(l('ErrorCreatingDisbursement', 'An error occurred while creating disbursement.'));
                    }).finally(function () {
                        abp.ui.clearBusy();
                    });
                }
            }
        );
    }
});