using AutoMapper;
using Barcode.Filters;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticketing.Controllers;
using TicketingBusiness.CustomerService;
using TicketingBusiness.DocumentService;
using TicketingBusiness.EmailService;
using TicketingBusiness.FcmService;
using TicketingBusiness.ItemService;
using TicketingBusiness.StatusService;
using TicketingBusiness.TicketService;
using TicketingBusiness.UserService;
using TicketingData.Context;
using TicketingData.EntityModel;

using TicketingModel.TicketDetails;
using TicketingUtility.Helpers;
using Document = TicketingData.EntityModel.Document.Document;

public class TicketDetailsController : BaseController
{
    private readonly ITicketService _ticketService;
    private readonly ICustomerService _customerService;
    private readonly IMapper _mapper;
    private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;
    private readonly IUserService _userService;
    private readonly IStatusService _statusService;
    private readonly IDocumentService _documentService;
    private readonly IFcmService _fcmService;
    private readonly IItemService _itemService;
    private readonly ApplicationDbContext _context;


    public TicketDetailsController(ITicketService ticketService, IMapper mapper, Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, ICustomerService customerService, IEmailService emailService, IConfiguration configuration, IStatusService statusService, IUserService userService, IDocumentService documentService, IFcmService fcmService, IItemService itemService, ApplicationDbContext context)
    {
        _ticketService = ticketService;
        _mapper = mapper;
        _hostingEnvironment = hostingEnvironment;
        _customerService = customerService;
        _emailService = emailService;
        _configuration = configuration;
        _userService = userService;
        _statusService = statusService;
        _documentService = documentService;
        _fcmService = fcmService;
        _itemService = itemService;
        _context = context;
    }

    public IActionResult Index(string? status = null)
    {
        ViewBag.UserTypeName = CurrentUserType;
        ViewBag.Status = status;
        return View();
    }
    // GET Ticket Details 
    public async Task<IActionResult> GetTickets([DataSourceRequest] DataSourceRequest request, string status)
    {
        Dictionary<string, (string, string)> filters = FilterBuilder.PrepareFilters(request);

        // STATUS FILTER FROM DASHBOARD
        if (!string.IsNullOrEmpty(status) && status != "all")
        {
            switch (status.ToLower())
            {
                case "active":
                    filters.Add("StatusId", ("1", "equals"));
                    break;

                case "inprogress":
                    filters.Add("StatusId", ("2", "equals"));
                    break;

                case "closed":
                    filters.Add("StatusId", ("3", "equals"));
                    break;

                case "unassigned":
                    filters.Add("StatusId", ("4", "equals"));
                    break;
            }
        }

        var (data, totalCount) = await _ticketService.GetAllAsync(filters, CurrentUserType, CurrentUserId);



        var result = new DataSourceResult
        {
            Data = data,
            Total = totalCount
        };
        return Json(result);
    }

    // Add aciton of Ticket Generate page
    [HttpGet]
    public async Task<IActionResult> AddOrEdit(int id)
    {
        TicketDetailsViewModel model;

        if (id == 0)
        {
            model = new TicketDetailsViewModel
            {
                IsActive = true,
                CustomerId = CurrentUserType == "Customer" ? CurrentUserId : 0,
                CreatedOn = DateTime.Now
            };
        }
        else
        {
            var entity = await _ticketService.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            model = _mapper.Map<TicketDetailsViewModel>(entity);
        }
        ViewBag.UserTypeName = CurrentUserType;
        return PartialView("AddOrEdit", model);
    }

    // Save ticket details and send emails customer and their repective users
    [HttpPost]
    public async Task<IActionResult> AddOrEdit(TicketDetailsViewModel model, List<IFormFile>? TicketImages)
    {
        try
        {
            TicketDetails entity;

            // ================= CREATE =================
            //int? assignedId = 0;
            if (model.Id == 0)
            {
                //if (model.ComplaintTypeId == 1) //Here model.BreakdownTypeId = 1 is Preventive Maintenance
                //{
                //    assignedId = 0;
                //}
                //else
                //{
                //    assignedId = await _ticketService.AutoAssignIdByMachineId(model.MachineId, CurrentUserId, (int)model.ComplaintTypeId);
                //}


                // var status = await _statusService.GetByNameAsync("Active");

                entity = _mapper.Map<TicketDetails>(model);
                entity.TicketNo = await _ticketService.GenerateTicketNoAsync();
                entity.CreatedOn = DateTime.Now;
                entity.CreatedBy = CurrentUserId;
                entity.StatusId = 4; // for Un Assigned
                entity.CustomerId = model.CustomerId > 0 ? model.CustomerId.Value : CurrentUserId;
                entity.AssignedTo = model.AssignedTo;
                //entity.MachineId = model.MachineId;

                await _ticketService.AddAsync(entity);
                model.Id = entity.Id;

                // ================= PM: CHECKLIST COPY FROM MASTER =================
                if (model.ComplaintTypeId == 1) // 1 = Preventive Maintenance
                {
                    // Step 1: MachineId se MappingCheckList dhundo
                    var mappings = await _context.MappingCheckList
                        .Where(x => x.MachineId == model.MachineId && x.IsDeleted == null)
                        .ToListAsync();

                    if (mappings.Any())
                    {
                        // Step 2: Har mapping ke liye CheckList aur uske items lo
                        foreach (var mapping in mappings)
                        {
                            // Master CheckList header
                            var checkList = await _context.CheckList
                                .Where(x => x.Id == mapping.CheckListId && x.IsDeleted == null)
                                .FirstOrDefaultAsync();

                            if (checkList == null) continue;

                            // Step 3: TicketDetialsCheckList mein save karo (header)
                            var ticketCheckList = new TicketDetailsCheckList
                            {
                                TicketId = entity.Id,
                                Name = checkList.Name,
                                Description = checkList.Description,
                                IsMandatory = checkList.IsMandatory,
                                CreatedBy = CurrentUserId,
                                CreatedOn = DateTime.Now
                            };

                            _context.TicketDetailsCheckList.Add(ticketCheckList);
                            await _context.SaveChangesAsync(); // Id generate hoga

                            // Step 4: Us CheckList ke saare items lo
                            var checkListItems = await _context.CheckListItem
                                .Where(x => x.CheckListId == mapping.CheckListId && x.IsDeleted == null)
                                .ToListAsync();

                            // Step 5: TicketDetailsCheckListItem mein copy karo
                            var ticketCheckListItems = checkListItems.Select(item =>
                                new TicketDetailsCheckListItem
                                {
                                    TicketId = entity.Id,
                                    CheckListId = ticketCheckList.Id, // ← naya saved header ka Id
                                    Name = item.Name,
                                    IsMandatory = item.IsMandatory,
                                    IsDone = false,              // default
                                    CreatedOn = DateTime.Now
                                }).ToList();

                            _context.TicketDetailsCheckListItem.AddRange(ticketCheckListItems);
                            await _context.SaveChangesAsync();
                        }
                    }
                }
                // ================= END CHECKLIST COPY =================



                //// 🔔 AUTO ASSIGN → Service Engineer
                //if (entity.AssignedTo != null && entity.AssignedTo > 0)
                //{
                //    await SendTicketNotification(
                //        entity.AssignedTo.Value,
                //        "New Ticket Assigned",
                //        $"Ticket ({entity.TicketNo}) has been assigned to you",
                //        entity.Id
                //    );
                //}
                //else
                //{
                //    // 🔔 NOT auto assigned → ALL Admins
                //    var admins = await _userService.GetUserTypeByIdAsync(1); // Admin role

                //    foreach (var admin in admins)
                //    {
                //        await SendTicketNotification(
                //            admin.Id,
                //            "New Ticket Created",
                //            $"New ticket ({entity.TicketNo}) needs assignment",
                //            entity.Id
                //        );
                //    }
                //}


                // ← Log initial status
                await LogTicketStatusChangeAsync(entity.Id, entity.StatusId);
            }
            else
            {
                // ================= UPDATE =================
                entity = await _ticketService.GetByIdAsync(model.Id);
                if (entity == null)
                    return Json(new { success = false, message = "Ticket not found." });

                // Important: remember old status before changing
                int oldStatusId = entity.StatusId;

                entity.CustomerId = model.CustomerId!.Value;
                entity.ComplaintTypeId = model.ComplaintTypeId!.Value;
                entity.StatusId = model.StatusId;
                entity.AssignedTo = model.AssignedTo;
                entity.Description = model.Description;
                entity.IsActive = model.IsActive;
                entity.UpdatedOn = DateTime.Now;

                await _ticketService.UpdateAsync(entity);


                // ← Log only if status actually changed
                if (oldStatusId != model.StatusId)
                {
                    await LogTicketStatusChangeAsync(entity.Id, model.StatusId);
                }
            }


            // ================= IMAGE SAVE =================
            if (TicketImages?.Any() == true)
            {
                string dateFolder = DateTime.Now.ToString("yyyy-MM-dd");
                string uploadPath = Path.Combine(
                    _hostingEnvironment.WebRootPath!,
                    "TicketImages",
                    entity.TicketNo,
                    dateFolder);

                Directory.CreateDirectory(uploadPath);

                string serverPath =
                    $"{Request.Scheme}://{Request.Host}/TicketImages/{entity.TicketNo}/{dateFolder}";

                foreach (var file in TicketImages)
                {
                    Guid uniqueId = Guid.NewGuid();
                    string extension = Path.GetExtension(file.FileName);
                    string filePath = Path.Combine(uploadPath, uniqueId + extension);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    await _ticketService.SaveDocumentAsync(new Document
                    {
                        SourceId = entity.Id,
                        Source = "Ticket",
                        Directory = uploadPath,
                        ServerPath = serverPath,
                        Name = file.FileName,
                        UniqueName = uniqueId,
                        Extention = extension,
                        Size = (int)file.Length,
                        ContentType = file.ContentType,
                        CreatedOn = DateTime.Now,
                        CreatedBy = CurrentUserId
                    });
                }
            }


            // ================= ENGINEER EMAIL (ON CREATE IF ASSIGNED) =================
            if (entity.AssignedTo != null && entity.AssignedTo > 0)
            {
                var serviceEngineerDetails =
                    await _userService.GetByIdAsync(entity.AssignedTo.Value);

                var ticketDetails =
                    await _ticketService.GetByTicketNoAsync(entity.TicketNo);

                string engineerBody = EmailTemplateHelper.EngineerTicketAssigned(
                    engineerName: serviceEngineerDetails.Name,
                    ticketNo: entity.TicketNo,
                    customerName: ticketDetails.CustomerName,
                    description: ticketDetails.Description,
                    complainType: ticketDetails.ComplaintTypeName,
                    createdDate: ticketDetails.CreatedOn.ToString("dd/MM/yyyy"),
                    assignedBy: User.Identity?.Name ?? "System",
                    tenantName: CurrentTenant,
                    ticketUrl: null
                );

                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.SendEmailAsync(
                            serviceEngineerDetails.Email,
                            $"Ticket Assigned - {entity.TicketNo}",
                            engineerBody
                        );
                    }
                    catch (Exception ex)
                    {
                        // TODO: log error
                        Console.WriteLine(ex);
                    }
                });
            }

            // ================= EMAIL DATA =================
            var customerData = await _userService.GetByIdAsync((int)entity.CustomerId);
            var ticket = await _ticketService.GetByTicketNoAsync(entity.TicketNo);
            var adminEmails = await _userService.GetUserTypeByIdAsync(1);

            string customerBody = EmailTemplateHelper.CustomerTicketCreated(
                ticket.CustomerName,
                ticket.TicketNo,
                ticket.Description,
                ticket.ComplaintTypeName,
                DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt"),
                CurrentTenant);

            string adminBody = EmailTemplateHelper.AdminTicketCreated(
                ticket.CustomerName,
                ticket.TicketNo,
                ticket.Description,
                ticket.ComplaintTypeName,
                DateTime.Now.ToString("dd-MM-yyyy"),
                CurrentTenant);

            // ================= EMAIL SEND (FAST - BACKGROUND) =================
            _ = Task.Run(async () =>
            {
                try
                {
                    // Customer email
                    await _emailService.SendEmailAsync(
                        customerData.Email,
                        $"Ticket Created - {entity.TicketNo}",
                        customerBody);

                    // Admin emails
                    foreach (var row in adminEmails)
                    {
                        await _emailService.SendEmailAsync(
                            row.Email,
                            $"New Ticket Created - {entity.TicketNo}",
                            adminBody);
                    }
                }
                catch (Exception ex)
                {
                    // TODO: log exception (recommended)
                    Console.WriteLine(ex);
                }
            });

            return Json(new
            {
                success = true,
                message = "Ticket saved successfully",
                ticketNo = entity.TicketNo
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                message = "Internal server error",
                error = ex.Message
            });
        }
    }

    // For Delete Ticket
    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _ticketService.DeleteAsync(id);

        if (result == 0)
            return Json(new { success = false, message = "Ticket not found." });

        if (result == 1)
            return Json(new { success = true, message = "Deleted successfully." });

        return Json(new { success = false, message = "Something went wrong." });
    }


    [HttpGet]
    public IActionResult GetServiceEngineersByCustomer(int customerId)
    {
        var engineers = _ticketService.GetServiceEngineersByCustomer(customerId);

        return Json(engineers);
    }


    // Open Assign Page
    [HttpGet]
    public async Task<IActionResult> AssignTicket(string TicketNo)
    {
        ViewBag.UserTypeName = CurrentUserType;
        TicketDetailsViewModel ticket = await _ticketService.GetByTicketNoAsync(TicketNo.Trim());
        return PartialView("_AssignTicket", ticket);
    }


    // Assign Ticket Post Action for status changes , status and mail
    [HttpPost]
    public async Task<IActionResult> AssignTicket(TicketDetailsViewModel model, List<IFormFile>? TicketImages)
    {
        try
        {
            TicketDetails entity = await _ticketService.GetByIdAsync(model.Id);
            if (entity == null)
                return Json(new { success = false, message = "Ticket not found." });

            // Remember old status
            int oldStatusId = entity.StatusId;
            int? oldAssignedTo = entity.AssignedTo;

            // ================= UPDATE TICKET =================
            if (model.StatusId == 3)
            {
                entity.ClosedOn = DateTime.Now;
                entity.Remark = model.Remark;
            }

            entity.StatusId = model.StatusId;
            entity.AssignedTo = model.AssignedTo;
            entity.PriorityId = model.PriorityId;
            entity.UpdatedOn = DateTime.Now;
            entity.CustomerId = model.CustomerId;

            if (model.StatusId == 4)
            {
                entity.AssignedTo = null;
            }

            await _ticketService.UpdateAsync(entity);


            // ================= PM: SAVE ENGINEERS + CHECKLIST =================
            bool isPM = !string.IsNullOrWhiteSpace(model.CheckListJson)
                     || !string.IsNullOrWhiteSpace(model.SupportiveElectricalListJson)
                     || !string.IsNullOrWhiteSpace(model.SupportiveMechanicalListJson);

            if (isPM)
            {
                var jsonOptions = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                // ── Checklist deserialize ─────────────────────────────────────────
                List<ChecklistItemSaveDto>? checklistItems = null;

                if (!string.IsNullOrWhiteSpace(model.CheckListJson)
                    && model.CheckListJson != "[]")
                {
                    checklistItems = System.Text.Json.JsonSerializer
                        .Deserialize<List<ChecklistItemSaveDto>>(
                            model.CheckListJson, jsonOptions);
                }

                // ── Server-side mandatory validation (sirf close hone pe) ────────
                if (model.StatusId == 3 && checklistItems?.Any() == true)
                {
                    var (isValid, errorMessage) =
                        _ticketService.ValidateMandatoryChecklist(checklistItems);

                    if (!isValid)
                        return Json(new { success = false, message = errorMessage });
                }

                // ── Checklist save ────────────────────────────────────────────────
                if (checklistItems?.Any() == true)
                    await _ticketService.SaveChecklistItemsAsync(entity.Id, checklistItems);

                // ── Electrical Engineers save ─────────────────────────────────────
                if (!string.IsNullOrWhiteSpace(model.SupportiveElectricalListJson)
                    && model.SupportiveElectricalListJson != "[]")
                {
                    var electricalList = System.Text.Json.JsonSerializer
                        .Deserialize<List<SupportiveElectricalEngineerSaveDto>>(
                            model.SupportiveElectricalListJson, jsonOptions);

                    //if (electricalList?.Any() == true)
                    //    await _ticketService.SaveElectricalEngineersAsync(
                    //        entity.Id, electricalList);

                    if (electricalList?.Any() == true)
                    {
                        // Existing engineers BEFORE save
                        var existingEngineerIds =
                            await _ticketService
                            .GetExistingSupportiveEngineerIds(entity.Id);

                        // SAVE
                        await _ticketService.SaveElectricalEngineersAsync(
                            entity.Id,
                            electricalList);

                        // ONLY NEW engineers
                        var newEngineerIds =
                            electricalList
                            .Select(x => x.EngineerId)
                            .Distinct()
                            .Where(x => !existingEngineerIds.Contains(x))
                            .ToList();

                        // Notification ONLY for NEW engineers
                        if (newEngineerIds.Any())
                        {
                            foreach (var engineerId in newEngineerIds)
                            {
                                await SendTicketNotification(
                                    engineerId,
                                    "Supportive Engineer Assigned",
                                    $"Ticket ({entity.TicketNo}) assigned to you.",
                                    entity.Id
                                );
                            }
                        }
                    }
                }

                //// ── Mechanical Engineers save ─────────────────────────────────────
                //if (!string.IsNullOrWhiteSpace(model.SupportiveMechanicalListJson)
                //    && model.SupportiveMechanicalListJson != "[]")
                //{
                //    var electricalList = System.Text.Json.JsonSerializer
                //        .Deserialize<List<SupportiveElectricalEngineerSaveDto>>(
                //            model.SupportiveMechanicalListJson, jsonOptions);

                //    if (electricalList?.Any() == true)
                //        await _ticketService.SaveMechanicalEngineersAsync(
                //            entity.Id, electricalList);
                //}
                // ── Mechanical Engineers save ─────────────────────────────────────
                if (!string.IsNullOrWhiteSpace(model.SupportiveMechanicalListJson)
                    && model.SupportiveMechanicalListJson != "[]")
                {
                    var mechanicalList = System.Text.Json.JsonSerializer
                        .Deserialize<List<SupportiveElectricalEngineerSaveDto>>(
                            model.SupportiveMechanicalListJson, jsonOptions);

                    if (mechanicalList?.Any() == true)
                    {
                        // Existing engineers BEFORE save
                        var existingEngineerIds =
                            await _ticketService
                            .GetExistingSupportiveEngineerIds(entity.Id);

                        // SAVE
                        await _ticketService.SaveMechanicalEngineersAsync(
                            entity.Id,
                            mechanicalList);

                        // ONLY NEW engineers
                        var newEngineerIds =
                            mechanicalList
                            .Select(x => x.EngineerId)
                            .Distinct()
                            .Where(x => !existingEngineerIds.Contains(x))
                            .ToList();

                        // Notification ONLY for NEW engineers
                        if (newEngineerIds.Any())
                        {
                            foreach (var engineerId in newEngineerIds)
                            {
                                await SendTicketNotification(
                                    engineerId,
                                    "Supportive Mechanical Engineer Assigned",
                                    $"Ticket ({entity.TicketNo}) assigned to you.",
                                    entity.Id
                                );
                            }
                        }
                    }
                }
            }
            // ================= END PM SAVE =================




            //  Log status change (only if different)
            if (oldStatusId != model.StatusId)
            {
                await LogTicketStatusChangeAsync(entity.Id, model.StatusId);
            }

            // ================= IMAGE SAVE (SINGLE FOLDER) =================
            if (TicketImages?.Any() == true)
            {
                string uploadPath = Path.Combine(
                    _hostingEnvironment.WebRootPath ?? "wwwroot",
                    "TicketImages"
                );

                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                string serverPath = $"{Request.Scheme}://{Request.Host}/TicketImages";

                foreach (var file in TicketImages)
                {
                    string extension = Path.GetExtension(file.FileName);
                    Guid uniqueId = Guid.NewGuid();
                    string fileName = uniqueId + extension;

                    string filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    Document document = new Document
                    {
                        SourceId = entity.Id,
                        Source = "Service Engineer Document", // or "Ticket"
                        Directory = uploadPath,
                        ServerPath = serverPath,
                        Name = file.FileName,
                        UniqueName = uniqueId,
                        Extention = extension,
                        Size = (int)file.Length,
                        ContentType = file.ContentType,
                        CreatedOn = DateTime.Now,
                        CreatedBy = CurrentUserId
                    };

                    await _documentService.SaveAsync(document);
                }
            }


            //// 🔔 MANUAL ASSIGN → Notify Service Engineer
            //if (oldAssignedTo != entity.AssignedTo &&
            //    entity.AssignedTo > 0 &&
            //    CurrentUserType != "Service Engineer")
            //{
            //    await SendTicketNotification(
            //        entity.AssignedTo.Value,
            //        "Ticket Assigned",
            //        $"Ticket ({entity.TicketNo}) has been assigned to you",
            //        entity.Id
            //    );
            //}

            //// 🔔 STATUS CHANGE → Notify Ticket Creator
            //if (oldStatusId != entity.StatusId)
            //{
            //    string statusText = entity.StatusId switch
            //    {
            //        1 => "Active",
            //        2 => "In Progress",
            //        3 => "Closed",
            //        _ => "Updated"
            //    };

            //    await SendTicketNotification(
            //        entity.CreatedBy,
            //        "Ticket Status Updated",
            //        $"Your ticket ({entity.TicketNo}) is now {statusText}",
            //        entity.Id
            //    );
            //}



            // ================= EMAIL (FAST – BACKGROUND) =================
            if (CurrentUserType != "Service Engineer" && entity.AssignedTo != null)
            {
                // Fetch required data BEFORE background thread
                var serviceEngineerDetails =
                    await _userService.GetByIdAsync((int)entity.AssignedTo);

                var ticketDetails =
                    await _ticketService.GetByTicketNoAsync(entity.TicketNo);

                string emailBody = EmailTemplateHelper.EngineerTicketAssigned(
                    engineerName: serviceEngineerDetails.Name,
                    ticketNo: entity.TicketNo,
                    customerName: ticketDetails.CustomerName,
                    description: ticketDetails.Description,
                    complainType: ticketDetails.ComplaintTypeName,
                    createdDate: ticketDetails.CreatedOn.ToString("dd/MM/yyyy"),
                    assignedBy: User.Identity?.Name ?? "Admin",
                    tenantName: CurrentTenant,
                    ticketUrl: null
                );

                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.SendEmailAsync(
                            serviceEngineerDetails.Email,
                            $"Ticket Assigned - {entity.TicketNo}",
                            emailBody
                        );
                    }
                    catch (Exception ex)
                    {
                        // TODO: Log email error (do not affect ticket)
                        Console.WriteLine(ex);
                    }
                });
            }

            return Json(new
            {
                success = true,
                message = model.StatusId == 3 ? "Ticket closed successfully!" : "Ticket assigned successfully!"
            });
        }
        catch (Exception ex)
        {
            return Json(new
            {
                success = false,
                message = ex.Message
            });
        }
    }


    // Get Ticket Documents
    public IActionResult TicketDocuments(int ticketId)
    {
        var model = _ticketService.GetTicketDocuments(ticketId, "Ticket");
        return PartialView("_ViewTicketDocument", model);
    }



    //For Ticket Detials log private method
    private async Task LogTicketStatusChangeAsync(int ticketId, int newStatusId)
    {
        var log = new TicketStatusLog
        {
            TicketId = ticketId,
            StatusId = newStatusId,
            CreatedBy = CurrentUserId,
            CreatedOn = DateTime.Now,

        };

        await _ticketService.AddTicketStatusLogAsync(log);

    }


    private async Task SendTicketNotification(int userId,string title,string body,int ticketId)
    {
        if (userId <= 0) return;

        var user = await _userService.GetByIdAsync(userId);
        if (user?.DeviceToken == null) return;

        await _fcmService.SendPushNotificationAsync(
            target: user.DeviceToken,
            title: title,
            body: body,
            data: new Dictionary<string, string>
            {
            { "ticketId", ticketId.ToString() },
            { "type", "Ticket" }
            },
            isTopic: false,
            projectId: "pms-kapoor-app"
        );
    }

    ///bhujveer
    
    [HttpPost]
    public async Task<IActionResult> CreateTicketLog(int TicketId, string? CommentAndReolay,string? CommentAndReolayInternal,List<IFormFile>? ComplaintImageLogo)
    {
    try
    {
        List<int> attachmentIds = new List<int>();
        if (ComplaintImageLogo != null && ComplaintImageLogo.Any())
        {
            string uploadPath = Path.Combine(
                _hostingEnvironment.WebRootPath ?? "wwwroot",
                "TicketImages"
            );
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            string serverPath = $"{Request.Scheme}://{Request.Host}/TicketImages";

            foreach (var file in ComplaintImageLogo)
            {
                string extension = Path.GetExtension(file.FileName);
                Guid uniqueId = Guid.NewGuid();
                string filePath = Path.Combine(uploadPath, uniqueId + extension);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var document = new Document
                {
                    SourceId = TicketId,
                    Source = "TicketLog",
                    Directory = uploadPath,
                    ServerPath = serverPath,
                    Name = file.FileName,
                    UniqueName = uniqueId,
                    Extention = extension,
                    Size = (int)file.Length,
                    ContentType = file.ContentType,
                    CreatedOn = DateTime.Now,
                    CreatedBy = CurrentUserId
                };

                await _documentService.SaveAsync(document);
                attachmentIds.Add(document.Id);
            }
        }

        string? complainImageId = attachmentIds.Count > 0
            ? string.Join(",", attachmentIds)
            : null;

        var ticket = await _ticketService.GetByIdAsync(TicketId);

        // Customer Chat
        if (!string.IsNullOrEmpty(CommentAndReolay) ||
            (complainImageId != null && string.IsNullOrEmpty(CommentAndReolayInternal)))
        {
            var log = new Cpl_TicketLog
            {
                TicketId = TicketId,
                Code = ticket?.TicketNo ?? "",
                CommentAndReplay = CommentAndReolay,
                CommentAndReolayInternal = null,
                IsPrivate = false,
                CommentedBy = CurrentUserName,
                UserId = CurrentUserId.ToString(),
                CreatedBy = CurrentUserId,
                CreatedOn = DateTime.Now,
                ComplaintImageId = complainImageId
            };
            await _ticketService.InsertTicketLogAsync(log);
        }

        // Internal Chat
        if (!string.IsNullOrEmpty(CommentAndReolayInternal) ||
            (complainImageId != null && string.IsNullOrEmpty(CommentAndReolay)))
        {
            var log = new Cpl_TicketLog
            {
                TicketId = TicketId,
                Code = ticket?.TicketNo ?? "",
                CommentAndReplay = null,
                CommentAndReolayInternal = CommentAndReolayInternal,
                IsPrivate = true,
                CommentedBy = CurrentUserName,
                UserId = CurrentUserId.ToString(),
                CreatedBy = CurrentUserId,
                CreatedOn = DateTime.Now,
                ComplaintImageId = complainImageId
            };
            await _ticketService.InsertTicketLogAsync(log);
        }

        return Json(new { success = true, message = "Reply sent successfully!" });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = ex.Message });
    }
}

    public IActionResult GetTicketLog(int Id, bool? isPrivate, [DataSourceRequest] DataSourceRequest request)
    {
        if (isPrivate == true &&
            CurrentUserType != "Admin" &&
            CurrentUserType != "Service Engineer")
        {
            return Json(new List<ListTicketLogViewModel>().ToDataSourceResult(request));
        }

        var logs = _ticketService.GetTicketLogAsync(Id, isPrivate);

        var result = logs.ToDataSourceResult(request, p => new ListTicketLogViewModel
        {
            Id = p.Id,
            CommentAndReolay = isPrivate == true
            ? (string.IsNullOrEmpty(p.CommentAndReolayInternal) ? "📷 Image" : p.CommentAndReolayInternal)
            : (string.IsNullOrEmpty(p.CommentAndReolay) ? "📷 Image" : p.CommentAndReolay),
            CommentedBy = p.CommentedBy,
            CreatedOn = p.CreatedOn,
            UserName = p.UserName,
            UserId = p.UserId
        });

        return Json(result);
    }

    public IActionResult GetTicketLogImages(int id)
    {
        var complainImageId = _ticketService.GetComplaintImageIdAsync(id);
        var complaintImages = new List<Document>();

        if (!string.IsNullOrEmpty(complainImageId))
        {
            var ids = complainImageId.Split(',')
                .Where(x => !string.IsNullOrEmpty(x))
                .Select(x => Convert.ToInt32(x))
                .ToList();

            var images = _documentService.GetDocumentsByIdsAsync(ids);
            complaintImages.AddRange(images);
        }

        return Json(complaintImages);
    }

    [HttpGet]
    public async Task<IActionResult> GetMachineDetails(int id)
    {
        var item = await _ticketService.GetItemByIdAsync(id);
        if (item == null)
            return Json(null);

        return Json(item);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllEngineers(int? leadEngineerId)
    {
        var data = await _ticketService.GetAllEngineers(leadEngineerId);
        return Json(data);
    }
    [HttpGet]
    public async Task<IActionResult> GetAllMechanicalEngineers(int? leadEngineerId)
    {
        var data = await _ticketService.GetAllMechanicalEngineers(leadEngineerId);
        return Json(data);
    }

    [HttpGet]
    public async Task<IActionResult> GetStatusesDropdown()
    {
        var data = await _context.Status.Where(x => x.IsDeleted == null).Select(opt => new StatusDto
        {
            Id = opt.Id,
            Name = opt.Name
        }).ToListAsync();
        return Json(data);
    }

    public IActionResult GetElectricalEngineers([DataSourceRequest] DataSourceRequest request, int ticketId)
    {
        var result = (
            from csp in _context.SupportiveElectricalEngineer
            join u in _context.User
                on csp.EngineerId equals u.Id
            join s in _context.Status
                on csp.StatusId equals s.Id
            where csp.TicketId == ticketId
                  && csp.IsDeleted == null && u.IsDeleted == null
                  && u.ComplaintTypeId ==2
            select new SupportiveElectricalEngineerViewModel
            {
                Id = csp.Id,
                TicketId = csp.TicketId,
                EngineerId = csp.EngineerId,
                PhoneNo = csp.PhoneNo,
                Email = csp.Email,
                StatusList = s != null ? new StatusDto
                {
                    Id = s.Id,
                    Name = s.Name
                } : null,
                //StatusId = csp.StatusId,
                EngineerList = u != null ? new EngineerDto
                {
                    Id = u.Id,
                    Name = u.Name
                } : null
            }
        ).ToList();
        return Json(result.ToDataSourceResult(request));
    }
    public IActionResult GetMechanicalEngineers([DataSourceRequest] DataSourceRequest request, int ticketId)
    {
        var result = (
            from csp in _context.SupportiveElectricalEngineer
            join u in _context.User
                on csp.EngineerId equals u.Id
            join s in _context.Status
                on csp.StatusId equals s.Id
            where csp.TicketId == ticketId
                  && csp.IsDeleted == null && u.IsDeleted == null
                  && u.ComplaintTypeId ==3
            select new SupportiveElectricalEngineerViewModel
            {
                Id = csp.Id,
                TicketId = csp.TicketId,
                EngineerId = csp.EngineerId,
                PhoneNo = csp.PhoneNo,
                Email = csp.Email,
                StatusList = s != null ? new StatusDto
                {
                    Id = s.Id,
                    Name = s.Name
                } : null,
                //StatusId = csp.StatusId,
                EngineerList = u != null ? new EngineerDto
                {
                    Id = u.Id,
                    Name = u.Name
                } : null
            }
        ).ToList();
        return Json(result.ToDataSourceResult(request));
    }

    // GET - Checklist items load karo
    //[HttpPost]
    //public async Task<IActionResult> GetChecklistItems([DataSourceRequest] DataSourceRequest request,int machineId)
    //{
    //    // Step 1: Machine ke liye checklist mapping dhundo
    //    var mapping = await _context.MappingCheckList
    //        .FirstOrDefaultAsync(x => x.MachineId == machineId && x.IsDeleted == null);

    //    if (mapping == null)
    //        return Json(new List<ChecklistItemViewModel>());  // empty return

    //    // Step 2: Us checklist ke saare child items lo
    //    var data = await _context.CheckListItem
    //        .Where(x => x.CheckListId == mapping.CheckListId && x.IsDeleted == null)
    //        .ToListAsync();

    //    // Step 3: ViewModel map karo
    //    var result = data.Select((c, index) => new ChecklistItemViewModel
    //    {
    //        Id = c.Id,
    //        TicketId = 0,             
    //        ChecklistId = c.CheckListId,  
    //        ChecklistDescription = c.Name,  
    //        IsMandatory = c.IsMandatory,
    //        StatusId =  2, 
    //        Remarks = ""
    //    }).ToList();

    //    return Json(result.ToDataSourceResult(request));
    //}

    [HttpPost]
    public async Task<IActionResult> GetChecklistItems(
        [DataSourceRequest] DataSourceRequest request,
        int ticketId)
    {
        if (ticketId <= 0)
            return Json(new List<ChecklistItemViewModel>().ToDataSourceResult(request));

        var headers = await _context.TicketDetailsCheckList
            .Where(x => x.TicketId == ticketId && x.IsDeleted == null)
            .ToListAsync();

        if (!headers.Any())
            return Json(new List<ChecklistItemViewModel>().ToDataSourceResult(request));

        var headerIds = headers.Select(x => x.Id).ToList();

        var items = await _context.TicketDetailsCheckListItem
            .Where(x => headerIds.Contains(x.CheckListId) && x.IsDeleted == null)
            .ToListAsync();

        var result = items.Select(x => new ChecklistItemViewModel
        {
            Id = x.Id,
            TicketId = x.TicketId,
            ChecklistId = x.CheckListId,
            ChecklistDescription = x.Name,
            IsMandatory = x.IsMandatory,
            IsDone = x.IsDone,
            Remarks = x.Remarks ?? ""
        }).ToList();

        return Json(result.ToDataSourceResult(request));
    }

}
