    // ── Page-level flags ───────────────────────────────────────────────────────
    var PAGE_USER_TYPE      = '@ViewBag.UserTypeName';
    var PAGE_STATUS_ID      = '@Model.StatusId';
    var PAGE_IS_SERVICE_ENG = (PAGE_USER_TYPE === 'Service Engineer');
    var PAGE_IS_ADMIN       = (PAGE_USER_TYPE === 'Admin');
    var PAGE_IS_CUSTOMER    = (PAGE_USER_TYPE === 'Customer');
    var PAGE_IS_CLOSED      = (PAGE_STATUS_ID === '3');
    var PAGE_IS_EDITABLE    = (PAGE_IS_ADMIN || PAGE_IS_SERVICE_ENG);

    // ── Helpers ────────────────────────────────────────────────────────────────
    function getCombo(sel) { return $(sel).data("kendoComboBox") || null; }

    function disableAllKendo(container) {
        $(container).find("[data-role]").each(function () {
            var w = kendo.widgetInstance($(this));
            if (w && typeof w.enable === "function") w.enable(false);
        });
    }

    function resetSubmitButton() {
        $("#btnSaveTicket").prop("disabled", false)
            .find(".btn-text").removeClass("d-none");
    $("#btnSaveTicket .btn-loader").addClass("d-none");
    }

    // ── IsDone checkbox handler ────────────────────────────────────────────────
    // Ye function checkbox change hone par Kendo dataSource mein IsDone update karta hai
    function setIsDone(checkbox, itemId) {
        var grid = $("#checklistGrid").data("kendoGrid");
    if (!grid) return;

    var allItems = grid.dataSource.data();
    var targetItem = null;

    // Loop se dhundo — loose == use karo (int vs string safe)
    for (var i = 0; i < allItems.length; i++) {
            if (allItems[i].Id == itemId) {
        targetItem = allItems[i];
    break;
            }
        }

    if (targetItem) {
        targetItem.set("IsDone", checkbox.checked); // boolean set karo
        }
    }

    // ── Remark visibility ──────────────────────────────────────────────────────
    function toggleRemark() {
        var combo = getCombo("#StatusId");
    var val   = combo ? combo.value() : $("#StatusId").val();

    if (val == "3") {
        $("#remarkContainer").show();
    var canEdit = PAGE_IS_EDITABLE && !PAGE_IS_CLOSED;
    $("#Remark").prop("readonly", !canEdit).prop("disabled", !canEdit);
        } else {
        $("#remarkContainer").hide();
    $("#Remark").val("");
        }
    }

    // ── Engineer duplicate + autofill ──────────────────────────────────────────
    function onComboChange(e, gridSelector, listField) {
        var combo = e.sender;
    var selectedItem = combo.dataItem();
    if (!selectedItem) return;

    var grid = gridSelector
    ? $(gridSelector).data("kendoGrid")
    : combo.element.closest("[data-role='grid']").data("kendoGrid");

    var data        = grid.dataSource.data();
    var currentRow  = grid.editable.element.closest("tr");
    var currentItem = grid.dataItem(currentRow);

    var exists = data.some(function (item) {
            if (item === currentItem) return false;
    return item[listField] && item[listField].Id === selectedItem.Id;
        });

    if (exists) {
        showToast("This " + listField.replace("List", "") + " is already added.", "error");
    combo.value(null);
    combo.text("");
        }
    }

    function onEngineerChange(e) {
        var combo        = e.sender;
    var selectedItem = combo.dataItem();
    if (!selectedItem || !selectedItem.Id) return;

    var grid        = combo.element.closest("[data-role='grid']").data("kendoGrid");
    var data        = grid.dataSource.data();
    var currentRow  = grid.editable.element.closest("tr");
    var currentItem = grid.dataItem(currentRow);

    // Duplicate check
    var exists = data.some(function (item) {
            if (item === currentItem) return false;
    return item.EngineerList && item.EngineerList.Id === selectedItem.Id;
        });

    if (exists) {
        showToast("This engineer is already added.", "error");
    combo.value(null);
    combo.text("");
    return;
        }

    // Auto-fill PhoneNo & Email
    currentItem.set("PhoneNo", selectedItem.PhoneNo || "");
    currentItem.set("Email",   selectedItem.Email   || "");

    currentRow.find("td").each(function () {
        $(this).find("input[name='PhoneNo']").val(selectedItem.PhoneNo || "");
    $(this).find("input[name='Email']").val(selectedItem.Email   || "");
        });
    }

    // ── Grid Data Collectors ───────────────────────────────────────────────────
    function collectElectricalEngineers() {
        var grid = $("#electricalEngineerGrid").data("kendoGrid");
    if (!grid) return [];
    grid.closeCell && grid.closeCell();

    var items = [];
    grid.dataSource.data().forEach(function (item) {
        items.push({
            Id: item.Id || 0,
            TicketId: parseInt($("#TicketId").val()) || 0,
            EngineerId: item.EngineerList ? (item.EngineerList.Id || 0) : 0,
            PhoneNo: item.PhoneNo || "",
            Email: item.Email || "",
            StatusId: item.StatusList ? (item.StatusList.Id || null) : null
        });
        });
    return items;
    }

    function collectMechanicalEngineers() {
        var grid = $("#mechanicalEngineerGrid").data("kendoGrid");
    if (!grid) return [];
    grid.closeCell && grid.closeCell();

    var items = [];
    grid.dataSource.data().forEach(function (item) {
        items.push({
            Id: item.Id || 0,
            TicketId: parseInt($("#TicketId").val()) || 0,
            EngineerId: item.EngineerList ? (item.EngineerList.Id || 0) : 0,
            PhoneNo: item.PhoneNo || "",
            Email: item.Email || "",
            StatusId: item.StatusList ? (item.StatusList.Id || null) : null
        });
        });
    return items;
    }

    function collectChecklistItems() {
        var grid = $("#checklistGrid").data("kendoGrid");
    if (!grid) return [];
    grid.closeCell && grid.closeCell();

    var items = [];
    grid.dataSource.data().forEach(function (item) {

            // ── IsDone: checkbox ki actual DOM state bhi read karo (fallback) ──
            var isDoneFromDS = item.IsDone; // dataSource value

    // DOM se bhi verify karo — item.Id se checkbox dhundo
    var $cb = $("#checklistGrid").find(
    "input[type='checkbox'][onchange*='setIsDone'][onchange*='" + item.Id + "']"
    );
    var isDoneFromDOM = $cb.length ? $cb.prop("checked") : isDoneFromDS;

    // Dono mein se jo bhi true ho
    var finalIsDone = (isDoneFromDS == true  ||
    isDoneFromDS == "true" ||
    isDoneFromDS === 1     ||
    isDoneFromDOM === true);

    var isMandatory = (item.IsMandatory == true  ||
    item.IsMandatory == "true" ||
    item.IsMandatory === 1);

    items.push({
        Id:          item.Id          || 0,
    TicketId:    parseInt($("#TicketId").val()) || 0,
    ChecklistId: item.ChecklistId || 0,
    IsDone:      finalIsDone,
    IsMandatory: isMandatory,
    Remarks:     item.Remarks     || ""
            });
        });
    return items;
    }

    // ── Mandatory Checklist Validation ─────────────────────────────────────────
    function validateMandatoryChecklist() {
        var statusCombo    = getCombo("#StatusId");
    var selectedStatus = statusCombo ? statusCombo.value() : $("#StatusId").val();

    // Sirf close hone pe validate karo
    if (selectedStatus != "3") return true;

    var grid = $("#checklistGrid").data("kendoGrid");
    if (!grid) return true;

    var failedItems = [];

    grid.dataSource.data().forEach(function (item) {
            var isMandatory = (item.IsMandatory == true  ||
    item.IsMandatory == "true" ||
    item.IsMandatory === 1);

    // DOM se actual checkbox state lo — ye sabse reliable hai
    var $cb = $("#checklistGrid").find(
    "input[type='checkbox'][onchange*='setIsDone'][onchange*='" + item.Id + "']"
    );
    var isDone = $cb.length
    ? $cb.prop("checked")                                   // DOM state
    : (item.IsDone == true || item.IsDone == "true" || item.IsDone === 1); // fallback

    if (isMandatory && !isDone) {
        failedItems.push(item.ChecklistDescription || "Item");
            }
        });

        if (failedItems.length > 0) {
        showToast(
            "Ticket cannot be closed! Mandatory items are still pending: " +
            failedItems.join(", "),
            "error"
        );
    return false;
        }
    return true;
    }

    // ── Document Ready ─────────────────────────────────────────────────────────
    $(document).ready(function () {

        // 1. Closed ticket ya Customer → full readonly
        if (PAGE_IS_CLOSED || PAGE_IS_CUSTOMER) {
        $("#AssignTicketForm")
            .find("input, textarea, select")
            .not("input[type='hidden']")
            .prop("readonly", true).prop("disabled", true);
    disableAllKendo("#AssignTicketForm");
    $("#btnSaveTicket").hide();
        }

    // 2. Customer → hide internal fields
    if (PAGE_IS_CUSTOMER) {
        $(".customer-hide").hide();
        }

    // 3. Service Engineer → sirf Status, Remark aur Checklist IsDone editable
    @*         if (PAGE_IS_SERVICE_ENG && !PAGE_IS_CLOSED) {
        $("#AssignTicketForm")
            .find("input, textarea, select")
            .not("#Remark, input[type='hidden'], input[type='file']")
            .prop("readonly", true).prop("disabled", true);

    $("#AssignTicketForm").find("[data-role]").each(function () {
                var w  = kendo.widgetInstance($(this));
    if (!w || typeof w.enable !== "function") return;
    var id = $(this).attr("id");
    w.enable(id === "StatusId");
            });

    $("#Remark").prop("readonly", false).prop("disabled", false);

    // Checklist IsDone checkboxes enable rakho service engineer ke liye
    $("#checklistGrid").on("dataBound", function () {
        $(this).find("input[type='checkbox'][onchange*='setIsDone']")
            .prop("disabled", false);
            });
        } *@
    if (PAGE_IS_SERVICE_ENG && !PAGE_IS_CLOSED) {

        // Engineer grid ke andar ke inputs exclude karo readonly se
        $("#AssignTicketForm")
            .find("input, textarea, select")
            .not("#StatusId, #Remark, input[type='hidden'], input[type='file']")
            .not("#electricalEngineerGrid input, #electricalEngineerGrid select")
            .not("#mechanicalEngineerGrid input, #mechanicalEngineerGrid select")
            .prop("readonly", true)
            .prop("disabled", true);

    // Kendo widgets
    $("#AssignTicketForm").find("[data-role]").each(function () {
            var w  = kendo.widgetInstance($(this));
    if (!w || typeof w.enable !== "function") return;
    var id = $(this).attr("id");

    // StatusId, engineer grids — enable rakho
    if (id === "StatusId" ||
    id === "electricalEngineerGrid" ||
    id === "mechanicalEngineerGrid") {
        w.enable(true);
            } else {
        w.enable(false);
            }
        });

    $("#Remark").prop("readonly", false).prop("disabled", false);

    // Checklist IsDone checkboxes enable rakho
    $("#checklistGrid").on("dataBound", function () {
        $(this).find("input[type='checkbox'][onchange*='setIsDone']")
            .prop("disabled", false);
        });
    }


    // 4. Remark initial state + live toggle
    var statusCombo = getCombo("#StatusId");
    toggleRemark();
    if (statusCombo) statusCombo.bind("change", toggleRemark);

    // 5. Kendo Validator
    $("#AssignTicketForm").kendoValidator({
        rules: {
        comboboxrequired: function (input) {
                    if (input.is("[name='ComplaintTypeId'],[name='ComplainReasonId']")) {
                        var w = input.data("kendoComboBox");
    return w && w.value() !== "";
                    }
    return true;
                }
            },
    messages: {
        comboboxrequired: "This field is required"
            }
        });
    });

    // ── Submit ─────────────────────────────────────────────────────────────────
    function submitAssignTicketForm() {
        var validator = $("#AssignTicketForm").data("kendoValidator");
    if (!validator || !validator.validate()) return;

    var isPM = ('@Model.ComplaintTypeName' === 'Preventive Maintenance');

    // PM: mandatory checklist validate karo
    if (isPM && !validateMandatoryChecklist()) return;

    var $btn = $("#btnSaveTicket");
    $btn.prop("disabled", true);
    $btn.find(".btn-text").addClass("d-none");
    $btn.find(".btn-loader").removeClass("d-none");

    // PM: grid data hidden fields mein set karo
    if (isPM) {
        $("input[name='SupportiveElectricalListJson']")
            .val(JSON.stringify(collectElectricalEngineers()));
    $("input[name='SupportiveMechanicalListJson']")
    .val(JSON.stringify(collectMechanicalEngineers()));
    $("input[name='CheckListJson']")
    .val(JSON.stringify(collectChecklistItems()));
        }

    // Disabled fields temporarily enable karo taaki FormData mein aayein
    var $disabled = $("#AssignTicketForm")
    .find(":input:disabled")
    .prop("disabled", false);

    var formData = new FormData(document.getElementById("AssignTicketForm"));
    $disabled.prop("disabled", true);

    $.ajax({
        url: '@Url.Action("AssignTicket", "TicketDetails")',
    type: "POST",
    data: formData,
    processData: false,
    contentType: false,
    success: function (response) {
        assignTicketWindow.close();
    $("#gridTicket").data("kendoGrid").dataSource.read();
    if (response.success) {
        showToast(response.message, "success");
                } else {
        showToast(response.message || "Something went wrong!", "error");
    resetSubmitButton();
                }
            },
    error: function () {
        assignTicketWindow.close();
    $("#gridTicket").data("kendoGrid").dataSource.read();
    showToast("Server error occurred!", "error");
    resetSubmitButton();
            }
        });
    }

                //add by vms

            //   function onLeadEngineersChange() {
            //     debugger

            //     // Electrical Grid Reload
            //     $("#electricalEngineerGrid")
            //         .data("kendoGrid")
            //         .dataSource.read();

            //     // Mechanical Grid Reload
            //     $("#mechanicalEngineerGrid")
            //         .data("kendoGrid")
            //         .dataSource.read();
            // }

    
