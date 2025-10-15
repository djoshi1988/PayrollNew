$(function () {
    var l = abp.localization.getResource('PayrollPro');
    var payrollRunService = payrollPro.payrolls.payrollRun;

    var dataTable = $('#PayrollRunsTable').DataTable(abp.libs.datatables.normalizeConfiguration({
        serverSide: true,
        paging: true,
        pageLength: 25,
        lengthMenu: [[10, 25, 50, 100], [10, 25, 50, 100]],
        order: [[0, "desc"]],
        searching: false,
        scrollX: true,
        responsive: true,
        stateSave: true,
        processing: true,
        language: {
            processing: '<div class="d-flex align-items-center"><div class="spinner-border spinner-border-sm me-2" role="status"></div>Loading payroll runs...</div>',
            emptyTable: '<div class="text-center py-4"><i class="fas fa-inbox fa-3x text-muted mb-3"></i><br><h5>No payroll runs found</h5><p class="text-muted">Try adjusting your search criteria or create a new payroll run.</p></div>',
            zeroRecords: '<div class="text-center py-4"><i class="fas fa-search fa-3x text-muted mb-3"></i><br><h5>No matching records</h5><p class="text-muted">Try different search terms or clear the filters.</p></div>'
        },
        ajax: abp.libs.datatables.createAjax(payrollRunService.getList, function() {
            return {
                filter: $('#PayrollRunFilterText').val(),
                status: $('#StatusFilter').val(),
                companyId: $('#CompanyFilter').val(),
                payDateFrom: $('#PayDateFromFilter').val(),
                payDateTo: $('#PayDateToFilter').val()
            };
        }),
        drawCallback: function(settings) {
            var api = this.api();
            var recordsTotal = api.page.info().recordsTotal;
            $('#ResultsCount').text(recordsTotal);
            
            // Add tooltips to action buttons
            $('[data-bs-toggle="tooltip"]').tooltip();
        },
        columnDefs: [
            {
                title: l('PayrollRunNumber'),
                data: "payrollRunNumber",
                className: "fw-bold",
                render: function (data, type, row) {
                    var html = '<a href="/PayrollRuns/Details/' + row.id + '" class="text-decoration-none fw-bold">' + data + '</a>';
                    if (row.exceptionCount > 0) {
                        html += '<br><small class="text-danger"><i class="fas fa-exclamation-triangle"></i> ' + row.exceptionCount + ' issues</small>';
                    }
                    return html;
                }
            },
            {
                title: l('Company'),
                data: "companyName",
                render: function (data, type, row) {
                    return '<div><strong>' + data + '</strong></div>';
                }
            },
            {
                title: l('PayPeriod'),
                data: "payPeriodStart",
                render: function (data, type, row) {
                    var startDate = new Date(data).toLocaleDateString('en-US', { month: 'short', day: 'numeric' });
                    var endDate = new Date(row.payPeriodEnd).toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' });
                    var daysDiff = Math.ceil((new Date(row.payPeriodEnd) - new Date(data)) / (1000 * 60 * 60 * 24));
                    return '<div>' + startDate + ' - ' + endDate + '</div><small class="text-muted">' + daysDiff + ' days</small>';
                }
            },
            {
                title: l('PayDate'),
                data: "payDate",
                render: function (data) {
                    var payDate = new Date(data);
                    var today = new Date();
                    var diffDays = Math.ceil((payDate - today) / (1000 * 60 * 60 * 24));
                    var dateStr = payDate.toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' });
                    
                    var statusClass = '';
                    var statusText = '';
                    if (diffDays < 0) {
                        statusClass = 'text-muted';
                        statusText = 'Past due';
                    } else if (diffDays <= 7) {
                        statusClass = 'text-warning';
                        statusText = 'Due soon';
                    } else {
                        statusClass = 'text-success';
                        statusText = diffDays + ' days';
                    }
                    
                    return '<div>' + dateStr + '</div><small class="' + statusClass + '">' + statusText + '</small>';
                }
            },
            {
                title: l('Status'),
                data: "status",
                render: function (data, type, row) {
                    return getEnhancedStatusBadge(data, row);
                }
            },
            {
                title: l('Employees'),
                data: "totalEmployees",
                className: "text-center",
                render: function (data, type, row) {
                    var processed = row.processedEmployees || 0;
                    var percentage = data > 0 ? Math.round((processed / data) * 100) : 0;
                    var progressClass = percentage === 100 ? 'bg-success' : (percentage > 0 ? 'bg-warning' : 'bg-secondary');
                    
                    return '<div class="text-center">' +
                           '<div><strong>' + data + '</strong></div>' +
                           '<div class="progress mt-1" style="height: 4px;">' +
                           '<div class="progress-bar ' + progressClass + '" style="width: ' + percentage + '%"></div>' +
                           '</div>' +
                           '<small class="text-muted">' + processed + ' processed</small>' +
                           '</div>';
                }
            },
            {
                title: l('GrossPay'),
                data: "totalGrossPay",
                className: "text-end",
                render: function (data) {
                    return '<div class="fw-bold text-success">$' + data.toLocaleString('en-US', { minimumFractionDigits: 2 }) + '</div>';
                }
            },
            {
                title: l('NetPay'),
                data: "totalNetPay",
                className: "text-end",
                render: function (data, type, row) {
                    var percentage = row.totalGrossPay > 0 ? ((data / row.totalGrossPay) * 100).toFixed(1) : 0;
                    return '<div class="fw-bold">$' + data.toLocaleString('en-US', { minimumFractionDigits: 2 }) + '</div>' +
                           '<small class="text-muted">' + percentage + '% of gross</small>';
                }
            },
            {
                title: l('Issues'),
                data: "exceptionCount",
                className: "text-center",
                render: function (data, type, row) {
                    if (data > 0) {
                        var severityClass = data >= 5 ? 'bg-danger' : (data >= 2 ? 'bg-warning' : 'bg-info');
                        return '<span class="badge ' + severityClass + ' position-relative">' + data + 
                               '<span class="position-absolute top-0 start-100 translate-middle p-1 bg-danger border border-light rounded-circle">' +
                               '<span class="visually-hidden">Issues</span></span></span>';
                    }
                    return '<span class="badge bg-success"><i class="fas fa-check"></i></span>';
                }
            },
            {
                title: l('Actions'),
                rowAction: {
                    items: [
                        {
                            text: l('Details'),
                            action: function (data) {
                                location.href = '/PayrollRuns/Details/' + data.record.id;
                            }
                        },
                        {
                            text: l('Edit'),
                            visible: function (data) {
                                return data.status === 'Draft';
                            },
                            action: function (data) {
                                location.href = '/PayrollRuns/Edit/' + data.record.id;
                            }
                        },
                        {
                            text: l('Process'),
                            visible: function (data) {
                                return data.status === 'Draft';
                            },
                            action: function (data) {
                                processPayrollRun(data.record.id);
                            }
                        },
                        {
                            text: l('Delete'),
                            visible: function (data) {
                                return data.status === 'Draft';
                            },
                            confirmMessage: function (data) {
                                return l('PayrollRunDeletionConfirmationMessage', data.record.payrollRunNumber);
                            },
                            action: function (data) {
                                payrollRunService
                                    .delete(data.record.id)
                                    .then(function () {
                                        abp.notify.info(l('SuccessfullyDeleted'));
                                        dataTable.ajax.reload();
                                    });
                            }
                        }
                    ]
                }
            }
        ]
    }));

    // Enhanced Search functionality with debouncing
    var searchTimeout;
    function performSearch() {
        clearTimeout(searchTimeout);
        searchTimeout = setTimeout(function() {
            dataTable.ajax.reload();
        }, 300);
    }

    // Real-time search as user types
    $('#PayrollRunFilterText').on('input', performSearch);
    
    // Quick search button
    $('#QuickSearchBtn, #SearchButton').click(function (e) {
        e.preventDefault();
        dataTable.ajax.reload();
    });

    // Filter changes trigger immediate search
    $('#StatusFilter, #CompanyFilter, #PayDateFromFilter, #PayDateToFilter').change(function () {
        dataTable.ajax.reload();
    });

    // Clear all filters
    $('#ClearFiltersBtn').click(function() {
        $('#PayrollRunFilterText').val('');
        $('#StatusFilter').val('');
        $('#CompanyFilter').val('');
        $('#PayDateFromFilter').val('');
        $('#PayDateToFilter').val('');
        $('.quick-filter').removeClass('active btn-primary').addClass('btn-outline-primary');
        dataTable.ajax.reload();
        abp.notify.info('Filters cleared');
    });

    // Quick filter buttons
    $('.quick-filter').click(function() {
        $('.quick-filter').removeClass('active btn-primary').addClass('btn-outline-primary');
        $(this).removeClass('btn-outline-primary').addClass('btn-primary active');
        
        var status = $(this).data('status');
        var exceptions = $(this).data('exceptions');
        
        if (status) {
            $('#StatusFilter').val(status);
        }
        
        if (exceptions) {
            // Custom filter for exceptions - will need backend support
            $('#PayrollRunFilterText').val('has:exceptions');
        }
        
        dataTable.ajax.reload();
    });

    // Refresh button
    $('#RefreshBtn').click(function() {
        dataTable.ajax.reload();
        abp.notify.success('Data refreshed');
    });

    // Export buttons (placeholder - implement based on your export service)
    $('#ExportExcelBtn').click(function() {
        abp.message.info('Excel export functionality will be implemented');
    });

    $('#ExportPdfBtn').click(function() {
        abp.message.info('PDF export functionality will be implemented');
    });

    // New payroll run functionality
    var createModal = new abp.ModalManager({
        viewUrl: abp.appPath + 'PayrollRuns/CreateModal',
        scriptUrl: '/Pages/PayrollRuns/createModal.js',
        modalClass: 'payrollRunCreate'
    });

    $('#NewPayrollRunButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });

    // Auto-refresh every 30 seconds for processing payrolls
    setInterval(function() {
        // Only refresh if there are processing payrolls visible
        var hasProcessing = false;
        dataTable.rows().every(function() {
            var data = this.data();
            if (data && (data.status === 'Processing' || data.status === 'PendingFirstApproval' || data.status === 'PendingFinalApproval')) {
                hasProcessing = true;
                return false; // break
            }
        });
        
        if (hasProcessing) {
            dataTable.ajax.reload(null, false); // Keep current page
        }
    }, 30000); // 30 seconds

    createModal.onResult(function () {
        dataTable.ajax.reload();
    });

    function getStatusBadge(status) {
        var statusMap = {
            'Draft': { class: 'bg-secondary', text: l('Draft') },
            'Processing': { class: 'bg-info', text: l('Processing') },
            'SoftLocked': { class: 'bg-warning', text: l('SoftLocked') },
            'HardLocked': { class: 'bg-warning', text: l('HardLocked') },
            'PendingFirstApproval': { class: 'bg-primary', text: l('PendingFirstApproval') },
            'PendingFinalApproval': { class: 'bg-primary', text: l('PendingFinalApproval') },
            'Approved': { class: 'bg-success', text: l('Approved') },
            'Finalized': { class: 'bg-success', text: l('Finalized') },
            'Disbursed': { class: 'bg-success', text: l('Disbursed') },
            'Reconciled': { class: 'bg-dark', text: l('Reconciled') }
        };

        var statusInfo = statusMap[status] || { class: 'bg-secondary', text: status };
        return '<span class="badge ' + statusInfo.class + '">' + statusInfo.text + '</span>';
    }

    function getEnhancedStatusBadge(status, row) {
        var statusMap = {
            'Draft': { class: 'bg-secondary', icon: 'fas fa-edit', text: l('Draft') },
            'Processing': { class: 'bg-info', icon: 'fas fa-cog fa-spin', text: l('Processing') },
            'SoftLocked': { class: 'bg-warning text-dark', icon: 'fas fa-lock-open', text: l('SoftLocked') },
            'HardLocked': { class: 'bg-warning text-dark', icon: 'fas fa-lock', text: l('HardLocked') },
            'PendingFirstApproval': { class: 'bg-primary', icon: 'fas fa-eye', text: l('PendingFirstApproval') },
            'PendingFinalApproval': { class: 'bg-primary', icon: 'fas fa-hand-paper', text: l('PendingFinalApproval') },
            'Approved': { class: 'bg-success', icon: 'fas fa-check-circle', text: l('Approved') },
            'Finalized': { class: 'bg-success', icon: 'fas fa-flag-checkered', text: l('Finalized') },
            'Disbursed': { class: 'bg-success', icon: 'fas fa-money-bill-wave', text: l('Disbursed') },
            'Reconciled': { class: 'bg-dark', icon: 'fas fa-check-double', text: l('Reconciled') }
        };

        var statusInfo = statusMap[status] || { class: 'bg-secondary', icon: 'fas fa-question', text: status };
        var html = '<span class="badge ' + statusInfo.class + ' status-badge">' +
                  '<i class="' + statusInfo.icon + '"></i> ' + statusInfo.text +
                  '</span>';
        
        // Add processing indicator for active states
        if (status === 'Processing') {
            html += '<br><small class="text-muted">Step ' + (row.currentStep || 1) + ' of 5</small>';
        }
        
        return html;
    }

    function processPayrollRun(id) {
        abp.message.confirm(
            l('ProcessPayrollRunConfirmationMessage'),
            l('AreYouSure'),
            function (isConfirmed) {
                if (isConfirmed) {
                    payrollRunService.processEmployees(id).then(function () {
                        abp.notify.success(l('PayrollRunProcessed'));
                        dataTable.ajax.reload();
                    });
                }
            }
        );
    }
});