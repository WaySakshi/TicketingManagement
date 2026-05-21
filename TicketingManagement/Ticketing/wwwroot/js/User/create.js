// ----------------- Customer Kenod Grid Code for Add Branch , AddSalesman and AddService Engineer ----------------------------

function onBranchGridEdit(e) {
    debugger;
    // Check if we’re editing the SalesmanList cell
    if (e.container.find("input[name='BranchList']").length > 0) {
        // If the model has a default Id = 0, clear it
        if (e.model.BranchList && e.model.BranchList.Id === 0) {
            e.model.set("BranchList", null);

            // Optionally, clear the editor input value
            var combo = e.container.find("input[name='BranchList']").data("kendoMultiColumnComboBox");
            if (combo) {
                combo.value("");
                combo.text("");
            }
        }
    }
}

function onSalesmanGridEdit(e) {
    debugger;
    // Check if we’re editing the SalesmanList cell
    if (e.container.find("input[name='SalesmanList']").length > 0) {
        // If the model has a default Id = 0, clear it
        if (e.model.SalesmanList && e.model.SalesmanList.Id === 0) {
            e.model.set("SalesmanList", null);

            // Optionally, clear the editor input value
            var combo = e.container.find("input[name='SalesmanList']").data("kendoMultiColumnComboBox");
            if (combo) {
                combo.value("");
                combo.text("");
            }
        }
    }
}

function onServiceEngineerGridEdit(e) {
    debugger;
    // Check if we’re editing the ServiceEngineer cell
    if (e.container.find("input[name='ServiceEnginnerList']").length > 0) {
        // If the model has a default Id = 0, clear it
        if (e.model.ServiceEnginnerList && e.model.ServiceEnginnerList.Id === 0) {
            e.model.set("ServiceEnginnerList", null);

            // Optionally, clear the editor input value
            var combo = e.container.find("input[name='ServiceEnginnerList']").data("kendoMultiColumnComboBox");
            if (combo) {
                combo.value("");
                combo.text("");
            }
        }
    }
}



function onBranchChange(e) {

    var combo = e.sender;
    var dataItem = combo.dataItem();

    var grid = $("#Branchgrid").data("kendoGrid");
    var tr = combo.element.closest("tr");
    var model = grid.dataItem(tr);

    if (!dataItem || !model) {
        combo.value("");
        return;
    }

    // ✅ Duplicate check
    var duplicate = grid.dataSource.data().some(item =>
        item !== model && item.BranchId === dataItem.Id
    );

    if (duplicate) {
        ShowInfo("This branch has already been added.");
        combo.value("");
        model.set("Email", "");
        model.set("Address", "");
        model.set("ContactPerson", "");
        return;
    }

    // ✅ Auto-fill
    model.set("BranchId", dataItem.Id);
    model.set("BranchName", dataItem.Name);
    model.set("Email", dataItem.Email);
    model.set("Address", dataItem.Address);
    model.set("ContactPerson", dataItem.ContactPerson);
}




function onBranchChange(e) {

    var combo = e.sender;
    var dataItem = combo.dataItem();

    var grid = $("#Branchgrid").data("kendoGrid");
    var tr = combo.element.closest("tr");
    var model = grid.dataItem(tr);

    if (!dataItem || !model) {
        combo.value("");
        return;
    }

    // 🔁 Duplicate check
    var duplicate = grid.dataSource.data().some(x =>
        x !== model && x.BranchId === dataItem.Id
    );

    if (duplicate) {
        ShowInfo("This branch is already added.");
        combo.value("");
        model.set("Email", "");
        model.set("Address", "");
        model.set("ContactPerson", "");
        return;
    }

    // ✅ Set values
    model.set("BranchId", dataItem.Id);
    model.set("BranchName", dataItem.Name);

    model.set("Email", dataItem.Email);
    model.set("Address", dataItem.Address);
    model.set("ContactPerson", dataItem.ContactPerson);
}


function onSalesmanChange(e) {
    var comboBox = e.sender;
    var dataItem = comboBox.dataItem();
    // If we have a valid dataItem (selected from dropdown)
    var element = comboBox.element;
    var tr = element.closest("tr");
    var grid = $("#Salesmangrid").data("kendoGrid");
    var model = grid.dataItem(tr);

    // Flush previous typed value if it was invalid
    if (!dataItem) {
        comboBox.value("");
        comboBox.text("");

        if (model) {
            model.set("Description", "");
        }
        return;
    }

    grid.select(tr);
    if (!model) return;
    // Check for duplicates
    var gridData = grid.dataSource.data();

    var newSalesmanName = dataItem.Name;

    if (model.Id === 0) {
        const isDuplicate = gridData.some((item, idx) => idx !== tr[0].rowIndex && item?.SalesmanList?.Name === newSalesmanName);


        if (isDuplicate) {
            ShowInfo("This Name has already been added.");
            grid.cancelRow(); // Cancel editing the new row
            return;
        }
    }
    else {
        const isDuplicate = gridData.some((item, idx) => idx !== tr[0].rowIndex && item?.SalesmanList?.Name === newSalesmanName);

        if (isDuplicate) {
            ShowInfo("This Name has already been added.");
            model.set("Email", "");
            model.set("Mobile", "");
            return;
        }
    }
    model.set("Email", dataItem.Email);
    model.set("Mobile", dataItem.Mobile);
}

function onServiceEnginnerChange(e) {
    var comboBox = e.sender;
    var dataItem = comboBox.dataItem();
    // If we have a valid dataItem (selected from dropdown)
    var element = comboBox.element;
    var tr = element.closest("tr");
    var grid = $("#ServiceEnginnergrid").data("kendoGrid");
    var model = grid.dataItem(tr);

    // Flush previous typed value if it was invalid
    if (!dataItem) {
        comboBox.value("");
        comboBox.text("");

        if (model) {
            model.set("Description", "");
        }
        return;
    }

    grid.select(tr);
    if (!model) return;
    // Check for duplicates
    var gridData = grid.dataSource.data();

    var newSalesmanName = dataItem.Name;

    if (model.Id === 0) {
        const isDuplicate = gridData.some((item, idx) => idx !== tr[0].rowIndex && item?.SalesmanList?.Name === newSalesmanName);


        if (isDuplicate) {
            ShowInfo("This Name has already been added.");
            grid.cancelRow(); // Cancel editing the new row
            return;
        }
    }
    else {
        const isDuplicate = gridData.some((item, idx) => idx !== tr[0].rowIndex && item?.SalesmanList?.Name === newSalesmanName);

        if (isDuplicate) {
            ShowInfo("This Name has already been added.");
            model.set("Email", "");
            model.set("Mobile", "");
            return;
        }
    }
    model.set("Email", dataItem.Email);
    model.set("Mobile", dataItem.Mobile);
}


function onBranchDataBound(e) {
    debugger;
    if (e.sender._old === "0") {
        var element = e.sender.element;
        var row = element.closest("tr");
        var grid = $("#Branchgrid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
    }
}

function onSalesmanDataBound(e) {
    debugger;
    if (e.sender._old === "0") {
        var element = e.sender.element;
        var row = element.closest("tr");
        var grid = $("#Salesmangrid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
    }
}

function onServiceEnginnerDataBound(e) {
    debugger;
    if (e.sender._old === "0") {
        var element = e.sender.element;
        var row = element.closest("tr");
        var grid = $("#ServiceEnginnergrid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
    }
}

function getBranchGridData() {
    debugger;
    var grid = $("#Branchgrid").data("kendoGrid");
    if (!grid) {
        return [];
    }
    var data = grid.dataSource.data();

    var result = [];

    data.forEach(function (item) {
        result.push({
            Id: item.Id,
            BranchList: item.BranchList,
            Email: item.Email,
            Address: item.Address,
            ContactPerson: item.ContactPerson,
        });
    });

    return result;
}

function getSalesmanGridData() {
    var grid = $("#Salesmangrid").data("kendoGrid");
    if (!grid) {
        return [];
    }
    var data = grid.dataSource.data();

    var result = [];

    data.forEach(function (item) {
        result.push({
            Id: item.Id,
            SalesmanList: item.SalesmanList,
            Email: item.Email,
            Mobile: item.Mobile
        });
    });

    return result;
}
function getServiceEngineerGridData() {
    var grid = $("#ServiceEnginnergrid").data("kendoGrid");
    if (!grid) {
        return [];
    }
    var data = grid.dataSource.data();

    var result = [];

    data.forEach(function (item) {
        result.push({
            Id: item.Id,
            ServiceEnginnerList: item.ServiceEnginnerList,
            Email: item.Email,
            Mobile: item.Mobile
        });
    });

    return result;
}










function onRoleChange(e) {

    var roleText = this.text();

    if (roleText === "Customer") {
        $("#customerAssignmentSection").show();
    } else {
        $("#customerAssignmentSection").hide();

        var grid = $("#Salesmangrid").data("kendoGrid");
        if (grid) {
            grid.dataSource.data([]);
        }
    }
}
function onRoleDataBound(e) {
    var combo = this;

    if (combo.text() === "Customer") {
        $("#customerAssignmentSection").show();
    }
}
function getAssignUserGridData() {
    debugger;
    var grid = $("#AssignUsergrid").data("kendoGrid");

    if (!grid) {
        return [];
    }
    var data = grid.dataSource.data();

    var result = [];

    data.forEach(function (item) {
        result.push({
            Id: item.Id,
            UserAssignList: item.UserAssignList,
            Email: item.Email,
            Mobile: item.Mobile,
            RoleName: item.RoleName,
        });
    });

    return result;
}
function onAssignUserGridEdit(e) {
    debugger;
    // Check if we’re editing the SalesmanList cell
    if (e.container.find("input[name='UserAssignList']").length > 0) {
        // If the model has a default Id = 0, clear it
        if (e.model.BranchList && e.model.BranchList.Id === 0) {
            e.model.set("BranchList", null);

            // Optionally, clear the editor input value
            var combo = e.container.find("input[name='UserAssignList']").data("kendoMultiColumnComboBox");
            if (combo) {
                combo.value("");
                combo.text("");
            }
        }
    }
}
function onAssignUserChange(e) {

    var combo = e.sender;
    var dataItem = combo.dataItem();

    var grid = $("#AssignUsergrid").data("kendoGrid");
    var tr = combo.element.closest("tr");
    var model = grid.dataItem(tr);

    if (!dataItem || !model) {
        combo.value("");
        return;
    }

    // ✅ Duplicate check
    var duplicate = grid.dataSource.data().some(item =>
        item !== model && item.ChildUserId === dataItem.Id
    );

    if (duplicate) {
        ShowInfo("This branch has already been added.");
        combo.value("");
        model.set("Email", "");
        model.set("Mobile", "");
        model.set("RoleName", "");
        return;
    }

    // ✅ Auto-fill
    model.set("ChildUserId", dataItem.Id);
    model.set("Name", dataItem.Name);
    model.set("Email", dataItem.Email);
    model.set("Mobile", dataItem.Mobile);
    model.set("RoleName", dataItem.RoleName);
}
function onAssignUserDataBound(e) {
    debugger;
    if (e.sender._old === "0") {
        var element = e.sender.element;
        var row = element.closest("tr");
        var grid = $("#AssignUsergrid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
    }
}



//$.validator.unobtrusive.parse("#userForm");
function submitUserForm() {
    if (!$("#userForm").valid()) return;

    // vlidate form
    //var validator = $("#userForm").data("kendoValidator");
    //if (!validator.validate()) return;

    // Get grid data
    var branchGridData = getBranchGridData();
    var salesmanGridData = getSalesmanGridData();
    var serviceEngineerGridData = getServiceEngineerGridData();
    var assignUserData = getAssignUserGridData();

    // Put JSON into hidden fields
    $("#BranchGridJson").val(JSON.stringify(branchGridData));
    $("#SalesmanGridJson").val(JSON.stringify(salesmanGridData));
    $("#ServiceEnginnerGridJson").val(JSON.stringify(serviceEngineerGridData));
    $("#AssignUserGridJson").val(JSON.stringify(assignUserData));

    var path = window.location.pathname.split('/');
    var tenant = path[1];

    $.ajax({
        url: '/' + tenant + '/User/_AddOrEdit',
        type: 'POST',
        data: $("#userForm").serialize(),
        success: function (response) {
            if (response.success) {
                userWindow.close();
                $("#gridUser").data("kendoGrid").dataSource.read();
                window.parent.showToast(response.message, "success");
            } else {
                window.parent.showToast(response.message, "error");
            }
        },
        error: function () {
            window.parent.showToast("Server error occurred!", "error");
        }
    });
}

