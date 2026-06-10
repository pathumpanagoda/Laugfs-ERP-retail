var txnWorkFlowStatusLinesGrid = null;

function bindTxnWorkFlowStatusLinesGrid() {
    txnWorkFlowStatusLinesGrid = $("#txnWorkFlowStatusLinesContainer").dxDataGrid({
        dataSource: apiUrl + "Common/TxnWorkFlowLines/WithPendingLines/" + $("#TxnWorkFlowId").val(),
        allowColumnReordering: true,
        allowColumnResizing: true,
        columnAutoWidth: true,
        rowAlternationEnabled: true,
        showRowLines: true,
        showBorders: true,
        onContentReady: function () {
            $(".dx-datagrid-table").addClass("table");
            $(".dx-header-row").addClass("table-active");
        },

        columns: [
            {
                dataField: "sequenceNumber"
            },
            {
                dataField: "designationName",
                caption: "Designation"
            },
            {
                dataField: "userName",
                caption: "User"
            },
            {
                dataField: "combinationName"
            },
            {
                dataField: "status"
            }
        ],
        paging: {
            pageSize: 10
        },
        pager: {
            showPageSizeSelector: true,
            allowedPageSizes: [10, 20],
            showInfo: true
        },
        groupPanel: {
            visible: true
        },
        searchPanel: {
            visible: false
        },
        filterRow: {
            visible: true
        }
    }).dxDataGrid("instance");
}

function showApprovalStatusModal(rowData) {
    $("#TxnWorkFlowId").val(rowData.assignedTxnWorkFlowId);

    if (txnWorkFlowStatusLinesGrid)
        txnWorkFlowStatusLinesGrid.refresh();
    else
        bindTxnWorkFlowStatusLinesGrid();

    $('#TxnWorkFlowLineModal').modal('show');
}