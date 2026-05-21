let skipBlurOnce = false;
let isValidating = false;

$(document).ready(function () {
    $("#ItemForm").kendoValidator({
        rules: {
            comboboxrequired: function (input) {
                if (input.is("[name='CompanyId'], [name='BranchId']")) {
                    var widget = input.data("kendoComboBox");
                    return widget && widget.value() !== "";
                }
                return true;
            }
        },
        messages: {
            comboboxrequired: "This field is required"
        }
    });
});

function renderDropdown(taxName, selectedValue, percentages) {
    var selectedTaxCategoryId = "";
    for (var i = 0; i < percentages.length; i++) {
        if (percentages[i].Percentage == selectedValue) {
            selectedTaxCategoryId = percentages[i].TaxCategoryId;
            break;
        }
    }
    var dropdown = '<select class="tax-percentage form-select" ' +
        'data-tax="' + taxName + '" ' +
        'data-selected-id="' + selectedTaxCategoryId + '">';
    dropdown += '<option value="">--Select--</option>';

    for (var i = 0; i < percentages.length; i++) {
        var p = percentages[i];
        var selected = (p.Percentage == selectedValue) ? " selected" : "";

        dropdown += '<option value="' + p.TaxCategoryId + '"' + selected + '>' +
            p.Percentage + '%</option>';
    }
    dropdown += '</select>';
    return dropdown;
}

$(document).on('change', '.tax-percentage', function () {

    var taxName = $(this).data('tax');
    var taxCategoryId = parseInt($(this).val());
    var percentage = parseFloat($(this).find("option:selected").text());

    var grid = $("#TaxGrid").data("kendoGrid");
    var dataItem = grid.dataSource.data().find(d => d.TaxName === taxName);

    if (dataItem) {
        dataItem.set("SelectedPercentage", percentage);
        dataItem.set("TaxCategoryId", taxCategoryId);
    }
});

function filterSubCategory() {
    return {
        categoryId: $("#CategoryId").val(),
    };
}

function onGSTSlabChange(e) {
    if (e.action == "add") {
    }

    if (e.action == "remove") {
    }
}

function validateRowFully(rowElement, fieldName) {
    var grid = $("#gstslabgrid").data("kendoGrid");
    var allRows = grid.items();
    var dataItem = grid.dataItem(rowElement);
    var rowIndex = allRows.index(rowElement);

    var amountFrom = Number(dataItem.AmountFrom) || 0;
    var amountTo = Number(dataItem.AmountTo) || 0;
    if (fieldName === "AmountTo" && (!dataItem.AmountFrom || dataItem.AmountFrom === "")) {
        setTimeout(function () {
            alert("Please enter Amount From before filling Amount To.");
            dataItem.set("AmountTo", "");
            grid.refresh();
        }, 100);
        return false;
    }
    if (fieldName === "AmountTo" && amountTo <= amountFrom) {
        setTimeout(function () {
            alert("Amount To must be greater than Amount From.");
            dataItem.set("AmountTo", ""); // reset to empty
            grid.refresh(); // refresh UI
        }, 100);
        return false;
    }
    if (fieldName === "AmountFrom" && rowIndex > 0) {
        var previousDataItem = grid.dataItem(allRows.eq(rowIndex - 1));
        var previousAmountTo = Number(previousDataItem.AmountTo) || 0;

        if (amountFrom <= previousAmountTo) {
            setTimeout(function () {
                alert("Amount From must be greater than Amount To of the previous row.");
                dataItem.set("AmountFrom", ""); // clear AmountFrom
                grid.refresh(); // refresh UI
            }, 100);
            return false;
        }
    }

    return true;
}

$(document).on("blur", "input[name='AmountTo'], input[name='AmountFrom']", function () {
    if (skipBlurOnce) {
        skipBlurOnce = false;
        return;
    }

    if (isValidating) return;

    isValidating = true;

    var row = $(this).closest("tr");
    var fieldName = $(this).attr("name");
    validateRowFully(row, fieldName);

    setTimeout(function () {
        isValidating = false;
    }, 200);
});

$("#gstslabgrid").on("keydown", function (e) {
    var keyCode = e.keyCode || e.which;

    if (keyCode === 13) {
        skipBlurOnce = true;

        var row = $(e.target).closest("tr");
        var fieldName = $(e.target).attr("name");

        if (fieldName === "AmountTo" || fieldName === "AmountFrom") {
            var input = $(e.target);
            var value = input.val();
            var grid = $("#gstslabgrid").data("kendoGrid");
            var dataItem = grid.dataItem(row);
            dataItem.set(fieldName, value);

            if (!validateRowFully(row, fieldName)) {
                e.preventDefault();
                return false;
            }
        }
        salereturnsetvalue(e);
        setTimeout(function () {
            if (!stopEnterIfItemExists) {
                selectItemGstSlabEditColumn(fieldName);
            }
        }, 100);
    }

    if (keyCode === 119) {
        var grid = $('#gstslabgrid').data('kendoGrid');
        if (confirm("Are you sure want to delete this row?")) {
            var rows = grid.select();
            rows.each(function (index, row) {
                var selectedItem = grid.dataItem(row);
                grid.dataSource.remove(selectedItem);
            });

            if (rows.length === 0) {
                var dataItem = grid.dataItem($(e.target).closest("tr"));
                grid.dataSource.remove(dataItem);
            }
            return false;
        }
    }
});

function submitItemForm() {
    debugger;
    if (!$("#ItemForm").valid()) return;
    var formData = new FormData();
    //Basic Information
    formData.append("Id", parseInt($("#itemid").val() || 0));
    formData.append("Code", $("#code").val() || "");
    formData.append("Name", $("#ItemName").val());
    formData.append("Description", $("#description").val() || "");
    formData.append("BarCode", $("#barcode").val() || "");
    formData.append("SkuCode", $("#skucode").val() || "");
    formData.append("SapCode", $("#sapcode").val() || "");
    formData.append("CategoryId", $("#CategoryId").val());
    formData.append("SubCategoryId", $("#SubCategoryId").val());
    appendNullableInt(formData, "BrandId", $("#BrandId").val());
    appendNullableInt(formData, "SizeId", $("#SizeId").val());
    appendNullableInt(formData, "QualityId", $("#QualityId").val());
    appendNullableInt(formData, "ColorId", $("#ColorId").val());
    formData.append("ItemTypeId", $("#ItemTypeId").val());
    formData.append("DepartmentId", $("#DepartmentId").val());
    formData.append("ItemOrder", $("#itemorder").val() || 0);
    formData.append("ServiceType", $("#servicetypeid").val());
    formData.append("StockAudit", $("#stockauditid").val());

    //Price Details
    formData.append("Mrp", $("#mrp").val() || 0);
    formData.append("Sellprice", $("#sellprice").val() || 0);
    formData.append("Costprice", $("#costprice").val() || 0);
    formData.append("STDPrice", $("#stdprice").val() || 0);
    formData.append("PCPrice", $("#pcprice").val() || 0);
    formData.append("Offer", $("#offer").val() || 0);
    formData.append("Reorderlevel", $("#reorderlevel").val() || 0);
    formData.append("HsnCode", $("#hsncode").val());
    formData.append("MaxQty", $("#maxqty").val() || 0);
    formData.append("MinQty", $("#minqty").val() || 0);
    formData.append("BoxQty", $("#boxqty").val() || 0);
    formData.append("MouId", $("#MouId").val());
    appendNullableInt(formData, "SubMouId", $("#SubMouId").val());
    formData.append("Type", $("#type").val() || "");
    formData.append("IsUnique", $("#IsUnique").val());
    formData.append("POQty", $("#poqty").val() || 0);
    formData.append("SOQty", $("#soqty").val() || 0);
    formData.append("ChallanQty", $("#challanqty").val() || 0);
    formData.append("CompanyId", $("#CompanyId").val());
    formData.append("BranchId", $("#BranchId").val());
    formData.append("IsActive", $("#IsActive").is(":checked"));
    debugger
    // File
    var upload = $("#ItemImage").data("kendoUpload");
    if (upload && upload.getFiles().length > 0) {
        var file = upload.getFiles()[0].rawFile;
        formData.append("ItemImage", file);
    }

    // --- Additional Fields ---
    var additionalFields = [];

    $("#ItemForm input[name^='ItemAdditionalFieldsList'][name$='.Value']")
        .each(function () {
            var index = $(this).attr("name").match(/\d+/)[0];
            additionalFields.push({
                AdditionalDetailId: parseInt(
                    $("input[name='ItemAdditionalFieldsList[" + index + "].AdditionalDetailId']").val()
                ),
                Value: $(this).val()
            });
        });

    formData.append("ItemAdditionalFieldsListJson", JSON.stringify(additionalFields));

    // --- Tax Categories ---
    var taxCategories = [];
    var taxGrid = $("#TaxGrid").data("kendoGrid");

    if (taxGrid) {
        taxGrid.dataSource.data().forEach(function (row) {
            // Use old TaxCategoryId if 0 or null
            var taxId = row.TaxCategoryId;
            if (!taxId && row.SelectedPercentage && row.Percentages) {
                // Find TaxCategoryId from Percentages array using SelectedPercentage
                var match = row.Percentages.find(p => p.Percentage == row.SelectedPercentage);
                if (match) {
                    taxId = match.TaxCategoryId;
                }
            }

            if (taxId) {
                taxCategories.push({
                    TaxCategoryId: taxId,
                    Percentage: row.SelectedPercentage
                });
            }
        });
    }

    formData.append("ItemTaxCategoryListJson", JSON.stringify(taxCategories));

    // --- GST Slabs ---
    var gstSlabs = [];
    var gstGrid = $("#gstslabgrid").data("kendoGrid");

    if (gstGrid) {
        gstGrid.dataSource.data().forEach(function (row) {
            gstSlabs.push({
                AmountFrom: row.AmountFrom,
                AmountTo: row.AmountTo,
                GSTPer: row.GSTPer
            });
        });
    }

    formData.append("ItemGSTSlabListJson", JSON.stringify(gstSlabs));

    // --- Break Downs ---
    var breakdowns = [];
    var breakdownGrid = $("#breakdowngrid").data("kendoGrid");

    if (breakdownGrid) {
        breakdownGrid.dataSource.data().forEach(function (row) {
            debugger
            breakdowns.push({
                BreakDownId: row.BreakDownList.Id,
                Description: row.Description
            });
        });
    }

    formData.append("ItemBreakDownListJson", JSON.stringify(breakdowns));

    // Tenant
    var path = window.location.pathname.split('/');
    var tenant = path[1];

    $.ajax({
        url: '/' + tenant + '/Item/AddOrEdit',
        type: 'POST',
        data: formData,
        processData: false,
        contentType: false,
        success: function (res) {
            if (res.success) {
                ItemWindow.close();
                $("#gridItem").data("kendoGrid").dataSource.read();
                showToast("Saved successfully!", "success");
            } else {
                showToast(res.message, "error");
            }
        }
    });
}

function appendNullableInt(formData, key, value) {
    if (value === "" || value === null || value === undefined) {
        formData.append(key, "");
    } else {
        formData.append(key, value);
    }
}

function additionalTaxGridData() {
    return {
        itemId: $("#itemid").val()
    };
}

function additionalGSTSlabData() {
    debugger
    var itemId = $("#itemid").val();
    return {
        itemId: itemId ? itemId : 0
    };
}

function additionalbreakdownData() {
    debugger
    var itemId = $("#itemid").val();
    return {
        itemId: itemId ? itemId : 0
    };
}

//function onBranchChange(e) {
//    var combo = e.sender;
//    var dataItem = combo.dataItem();
//    var grid = $("#breakdowngrid").data("kendoGrid");
//    var tr = combo.element.closest("tr");
//    var model = grid.dataItem(tr);
//    if (!dataItem || !model) {
//        combo.value("");
//        return;
//    }
//    // ✅ Duplicate check
//    var duplicate = grid.dataSource.data().some(item =>
//        item !== model && item.BranchId === dataItem.Id
//    );
//    if (duplicate) {
//        ShowInfo("This breakdown has already been added.");
//        combo.value("");
//        return;
//    }
//}

function onBreakDownChange(e) {
    debugger
    var combo = e.sender;
    var selectedItem = combo.dataItem();
    if (!selectedItem) return;

    var grid = $("#breakdowngrid").data("kendoGrid");
    var data = grid.dataSource.data();

    // current row being edited
    var currentRow = grid.editable.element.closest("tr");
    var currentItem = grid.dataItem(currentRow);

    var exists = data.some(function (item) {
        // ignore current editing row
        if (item === currentItem) {
            return false;
        }

        return item.BreakDownList &&
            item.BreakDownList.Id === selectedItem.Id;
    });

    if (exists) {
        showToast("This breakdown is already added.","error");
        combo.value(null);
        combo.text("");
    }
}

