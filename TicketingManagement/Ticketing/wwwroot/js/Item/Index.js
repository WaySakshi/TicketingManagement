
// Kendo Window for Add/Edit
var ItemWindow = $("#ItemWindow").kendoWindow({
    width: "90%",
    title: "Item",
    visible: false,
    modal: true,
    resizable: false
}).data("kendoWindow");

function onAddItem() {
    openItemPopup(0);
}

function onEditItem(e) {
    e.preventDefault();
    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
    openItemPopup(dataItem.Id);
}

function openItemPopup(id) {
    var title = id === 0 ? "Add New Machine" : "Edit Machine";
    ItemWindow.title(title);
    ItemWindow.refresh({
        url: '@Url.Action("AddOrEdit", "Item")' + '?id=' + id,
        type: "GET",
        complete: function () {
            ItemWindow.center().open();
        }
    });
}

// Toast notification
function showToast(message, type) {
    var toast = $('<div class="toast-message ' + type + '">' + message + '</div>');
    $("#toast-container").append(toast);
    setTimeout(function () {
        toast.fadeOut(600, function () { $(this).remove(); });
    }, 3000);
}

// Delete functionality
var deleteId = 0;
var confirmWindow = $("#confirmDeleteWindow").kendoWindow({
    width: "400px",
    title: "Confirm Delete",
    modal: true,
    visible: false,
    resizable: false,
    actions: ["Close"]
}).data("kendoWindow");

function onDeleteItem(e) {
    e.preventDefault();
    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
    deleteId = dataItem.Id;

    var content = `
                <div class="text-center p-3">
                    <i class="fa-solid fa-triangle-exclamation text-danger fa-3x mb-3"></i>
                    <h5>Are you sure?</h5>
                    <p class="text-muted">You want to delete this Item?</p>
                    <div class="mt-4">
                        <button class="btn btn-danger me-2" onclick="confirmDelete()">Delete</button>
                        <button class="btn btn-secondary" onclick="confirmWindow.close()">Cancel</button>
                    </div>
                </div>
            `;
    confirmWindow.content(content);
    confirmWindow.center().open();
}

function confirmDelete() {
    $.ajax({
        url: '@Url.Action("DeleteConfirmed", "Item")',
        type: "POST",
        data: { id: deleteId },
        success: function (response) {
            if (response.success) {
                showToast(response.message, "success");
                $("#gridItem").data("kendoGrid").dataSource.read();
            } else {
                showToast(response.message, "error");
            }
            confirmWindow.close();
        },
        error: function () {
            showToast("Error deleting Machine!", "error");
            confirmWindow.close();
        }
    });
}

// Upload Excel Code 
var uploadWin = $("#uploadWindow").kendoWindow({
    title: "Excel Bulk Upload",
    width: "400px",
    modal: true,
    visible: false
}).data("kendoWindow");

function openUpload() {
    uploadWin.content(`
                <input type="file" id="excelFile" class="form-control mb-3" />
                <button class="btn btn-primary w-100" onclick="uploadExcel()">Upload</button>
            `);
    uploadWin.center().open();
}

function downloadSample() {
    window.location.href = '/excelsample/Machine_Sample.xlsx';
}

function uploadExcel() {
    var fileInput = document.getElementById("excelFile");
    var file = fileInput.files[0];

    if (!file) {
        showToast("Please select an Excel file.", "error");
        return;
    }

    var fd = new FormData();
    fd.append("file", file);
    debugger;
    $.ajax({
        url: '@Url.Action("UploadItemExcel", "Item")',
        type: "POST",
        data: fd,
        processData: false,
        contentType: false,
        success: function (res) {
            if (res && res.success) {
                showToast(res.message || "Excel uploaded successfully.", "success");
                uploadWin.close();
                $("#gridItem").data("kendoGrid").dataSource.read();
            } else {
                showToast(res.message || "Excel upload failed.", "error");
                uploadWin.close();
                $("#gridItem").data("kendoGrid").dataSource.read();
            }
        },
        error: function () {
            showToast("Something went wrong while uploading Excel.", "error");
            uploadWin.close();
            $("#gridItem").data("kendoGrid").dataSource.read();
        }
    });
}