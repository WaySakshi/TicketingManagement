using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.SqlClient;
using Telerik.SvgIcons;
using TicketingData.Context;
using TicketingData.EntityModel;
using TicketingData.EntityModel.Document;
using TicketingModel.TicketDetails;
using TicketingModel.UserModel;

namespace TicketingData.TicketRepository
{
    public class TicketRepository : ITicketRepository
    {
        private readonly ApplicationDbContext _context;

        public TicketRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //public async Task<(List<TicketListViewDto> Data, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters, string userType, int currentUserId)
        //{
        //    var now = DateTime.Now;

        //    // Get current user details
        //    var currentUser = await _context.User
        //        .Where(u => u.Id == currentUserId)
        //        .Select(u => new { u.UserTypeId, u.DesignationId, u.ComplaintTypeId })
        //        .FirstOrDefaultAsync();

        //    if (currentUser == null)
        //        return (new List<TicketListViewDto>(), 0);

        //    int userTypeId = (int)currentUser.UserTypeId;
        //    int? designationId = currentUser.DesignationId;
        //    int? complaintTypeId = currentUser.ComplaintTypeId;

        //    // Get departments assigned to current user (used for Head roles)
        //    var userDepartmentIds = await _context.UserDepartment
        //        .Where(ud => ud.UserId == currentUserId && ud.IsDeleted == null)
        //        .Select(ud => ud.DepartmentId)
        //        .ToListAsync();

        //    var query = from td in _context.TicketDetails
        //                join ct in _context.ComplaintType on td.ComplaintTypeId equals ct.Id
        //                join cr in _context.ComplainReason on td.ComplainReasonId equals cr.Id
        //                //join itm in _context.Item on td.MachineId equals itm.Id
        //                join itm in _context.Item on td.MachineId equals itm.Id into itemJoin
        //                from itm in itemJoin.DefaultIfEmpty()
        //                    //join dept in _context.Department on itm.DepartmentId equals dept.Id
        //                join dept in _context.Department on itm.DepartmentId equals dept.Id into deptJoin
        //                from dept in deptJoin.DefaultIfEmpty()
        //                join au in _context.User on td.AssignedTo equals au.Id into assignedUserJoin
        //                from au in assignedUserJoin.DefaultIfEmpty()
        //                join p in _context.Priority on td.PriorityId equals p.Id into priorityJoin
        //                from p in priorityJoin.DefaultIfEmpty()
        //                join c in _context.User on td.CustomerId equals c.Id into customerJoin
        //                from c in customerJoin.DefaultIfEmpty()
        //                join cb in _context.User on td.CreatedBy equals cb.Id into createdByJoin
        //                from cb in createdByJoin.DefaultIfEmpty()
        //                join s in _context.Status on td.StatusId equals s.Id into statusJoin
        //                from s in statusJoin.DefaultIfEmpty()
        //                where td.IsDeleted == null
        //                                && (
        //            // 1. Admin → sees everything
        //            userType == "Admin"

        //            // 2. Customer Head (UserTypeId=2, DesignationId=1) → department-wise
        //            || (
        //                userType == "Customer"
        //                && designationId == 1
        //                && userDepartmentIds.Contains((int)itm.DepartmentId)
        //            )

        //            // 3. Head Engineer (UserTypeId=3, DesignationId=1) → department-wise
        //            || (
        //                userType == "Service Engineer"
        //                && designationId == 1
        //                && userDepartmentIds.Contains((int)itm.DepartmentId)
        //            )

        //            // 4. Normal Service Engineer (UserTypeId=3, DesignationId != 1) → assigned tickets only
        //            || (
        //                userType == "Service Engineer"
        //                && (designationId == null || designationId != 1)
        //                && td.AssignedTo == currentUserId
        //            )

        //            // 5. Unassigned tickets matching engineer's ComplaintType + department
        //            || (
        //                userType == "Service Engineer"
        //                && (td.AssignedTo == null || td.AssignedTo == 0)
        //                //&& td.ComplaintTypeId == complaintTypeId
        //                && userDepartmentIds.Contains((int)itm.DepartmentId)
        //            )

        //            // 6. Other users (Customer, etc.) → own tickets only
        //            || (
        //                userType != "Admin"
        //                && userType != "Service Engineer"
        //                && td.CreatedBy == currentUserId
        //            )
        //        )
        //                orderby (td.AssignedTo == null || td.AssignedTo == 0) ? 0 : 1, td.StatusId
        //                select new TicketListViewDto
        //                {
        //                    Id = td.Id,
        //                    TicketNo = td.TicketNo,
        //                    CustomerName = c != null ? c.Name : null,
        //                    ComplaintTypeName = ct.Name,
        //                    Priority = p != null ? p.Name : null,
        //                    CreatedBy = td.CreatedBy,
        //                    CreatedByName = cb != null ? cb.Name : null,
        //                    CreatedByMobile = cb != null ? cb.PhoneNumber : null,
        //                    StatusId = td.StatusId,
        //                    StatusName = s != null ? s.Name : null,
        //                    Description = td.Description ?? td.Remark,
        //                    CreatedOn = td.CreatedOn,
        //                    ClosedOn = td.ClosedOn,
        //                    AssignedTo = td.AssignedTo,
        //                    AssignedToName = td.AssignedTo.HasValue && td.AssignedTo > 0 && au != null ? au.Name : null,
        //                    ComplainReasonName = cr.Desription,
        //                    StandardTimeHrs = cr.StandardTimeHrs,
        //                    //DepartmentName = dept.Name,
        //                    DepartmentName = dept != null ? dept.Name : null,
        //                    CompletedAndPendingHours = 0,
        //                    Variation = 0,
        //                };

        //    query = QueryableExtensions
        //        .CreateLinqQueryWithApplyFilters(query, filters, out int totalCount);

        //    var data = await query
        //        .AsNoTracking()
        //        .ToListAsync();

        //    foreach (var item in data)
        //    {
        //        decimal hoursSpent = item.StatusName == "Closed" && item.ClosedOn.HasValue
        //            ? (decimal)(item.ClosedOn.Value - item.CreatedOn).TotalHours
        //            : (decimal)(now - item.CreatedOn).TotalHours;

        //        TimeSpan completedSpan = TimeSpan.FromHours((double)hoursSpent);
        //        TimeSpan standardSpan = TimeSpan.FromHours((double)(item.StandardTimeHrs));
        //        TimeSpan variationSpan = completedSpan - standardSpan;

        //        item.CompletedAndPendingHours = hoursSpent;
        //        item.CompletedAndPendingHoursFormatted = $"{(int)completedSpan.TotalHours}:{completedSpan.Minutes:D2}";
        //        item.StandardTimeHrsFormatted = $"{(int)standardSpan.TotalHours}:{standardSpan.Minutes:D2}";
        //        item.VariationFormatted = $"{(int)variationSpan.TotalHours}:{Math.Abs(variationSpan.Minutes):D2}";
        //    }

        //    return (data, totalCount);
        //}


        #region ---- Update GetAllAsync Code For Filter -------
        public async Task<(List<TicketListViewDto> Data, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters, string userType, int currentUserId)
        {
            var now = DateTime.Now;

            // Get current user details
            var currentUser = await _context.User
                .Where(u => u.Id == currentUserId)
                .Select(u => new { u.UserTypeId, u.DesignationId, u.ComplaintTypeId })
                .FirstOrDefaultAsync();

            if (currentUser == null)
                return (new List<TicketListViewDto>(), 0);

            int userTypeId = (int)currentUser.UserTypeId;
            int? designationId = currentUser.DesignationId;
            int? complaintTypeId = currentUser.ComplaintTypeId;

            // Get departments assigned to current user
            var userDepartmentIds = await _context.UserDepartment
                .Where(ud => ud.UserId == currentUserId && ud.IsDeleted == null)
                .Select(ud => ud.DepartmentId)
                .ToListAsync();

            var query = from td in _context.TicketDetails
                        join ct in _context.ComplaintType on td.ComplaintTypeId equals ct.Id
                        join cr in _context.ComplainReason on td.ComplainReasonId equals cr.Id
                        join itm in _context.Item on td.MachineId equals itm.Id into itemJoin
                        from itm in itemJoin.DefaultIfEmpty()
                        join dept in _context.Department on itm.DepartmentId equals dept.Id into deptJoin
                        from dept in deptJoin.DefaultIfEmpty()
                        join au in _context.User on td.AssignedTo equals au.Id into assignedUserJoin
                        from au in assignedUserJoin.DefaultIfEmpty()
                        join p in _context.Priority on td.PriorityId equals p.Id into priorityJoin
                        from p in priorityJoin.DefaultIfEmpty()
                        join c in _context.User on td.CustomerId equals c.Id into customerJoin
                        from c in customerJoin.DefaultIfEmpty()
                        join cb in _context.User on td.CreatedBy equals cb.Id into createdByJoin
                        from cb in createdByJoin.DefaultIfEmpty()
                        join s in _context.Status on td.StatusId equals s.Id into statusJoin
                        from s in statusJoin.DefaultIfEmpty()
                        where td.IsDeleted == null
                        && (
                    
                            userType == "Admin"

                            || ((
                                userType == "Customer"
                                && designationId == 1
                                && userDepartmentIds.Contains((int)itm.DepartmentId)
                            )

                            || (
                                userType == "Service Engineer"
                                && designationId == 1
                                && userDepartmentIds.Contains((int)itm.DepartmentId)
                            )

                            || (
                                userType == "Service Engineer"
                                && (designationId == null || designationId != 1)
                                && td.AssignedTo == currentUserId
                            )

                                || (
                                userType == "Service Engineer"
                                && (td.AssignedTo == null || td.AssignedTo == 0)
                                && td.StatusId == 4
                                && userDepartmentIds.Contains((int)itm.DepartmentId)
                            )

                            || (
                                td.CreatedBy == currentUserId
                            )
                            ||
                            _context.SupportiveElectricalEngineer.Any(se =>
                            se.TicketId == td.Id
                            && se.EngineerId == currentUserId
                            && se.IsDeleted == null
                        )
                            )
                        )
                        orderby (td.AssignedTo == null || td.AssignedTo == 0) ? 0 : 1, td.StatusId
                        select new TicketListViewDto
                        {
                            Id = td.Id,
                            TicketNo = td.TicketNo,
                            CustomerName = c != null ? c.Name : null,
                            ComplaintTypeName = ct.Name,
                            Priority = p != null ? p.Name : null,
                            CreatedBy = td.CreatedBy,
                            CreatedByName = cb != null ? cb.Name : null,
                            CreatedByMobile = cb != null ? cb.PhoneNumber : null,
                            StatusId = td.StatusId,
                            StatusName = s != null ? s.Name : null,
                            Description = td.Description ?? td.Remark,
                            CreatedOn = td.CreatedOn,
                            ClosedOn = td.ClosedOn,
                            AssignedTo = td.AssignedTo,
                            MachineName = itm.Name,
                            AssignedToName = td.AssignedTo.HasValue && td.AssignedTo > 0 && au != null ? au.Name : null,
                            ComplainReasonName = cr.Desription,
                            StandardTimeHrs = cr.StandardTimeHrs,
                            DepartmentName = dept != null ? dept.Name : null,
                            CompletedAndPendingHours = 0,
                            Variation = 0,
                        };

            // ✅ STEP 1: Status filter (AND) — DB level pe lagao
            if (filters.TryGetValue("StatusId", out var statusFilter))
            {
                if (int.TryParse(statusFilter.Item1, out int statusId))
                    query = query.Where(x => x.StatusId == statusId);
            }

            // ✅ STEP 2: DB se saara data fetch karo
            var rawData = await query.AsNoTracking().ToListAsync();

            // ✅ STEP 3: Formatted fields set karo
            foreach (var item in rawData)
            {
                decimal hoursSpent = item.StatusName == "Closed" && item.ClosedOn.HasValue
                    ? (decimal)(item.ClosedOn.Value - item.CreatedOn).TotalHours
                    : (decimal)(now - item.CreatedOn).TotalHours;

                TimeSpan completedSpan = TimeSpan.FromHours((double)hoursSpent);
                TimeSpan standardSpan = TimeSpan.FromHours((double)(item.StandardTimeHrs));
                TimeSpan variationSpan = completedSpan - standardSpan;

                item.CompletedAndPendingHours = hoursSpent;
                item.CompletedAndPendingHoursFormatted = $"{(int)completedSpan.TotalHours}:{completedSpan.Minutes:D2}";
                item.StandardTimeHrsFormatted = $"{(int)standardSpan.TotalHours}:{standardSpan.Minutes:D2}";
                item.VariationFormatted = $"{(int)variationSpan.TotalHours}:{Math.Abs(variationSpan.Minutes):D2}";
            }

            // ✅ STEP 4: In-memory search/filter lagao
            var memList = rawData.AsEnumerable();

            bool isOrLogic = filters.TryGetValue("logicOperator", out var logicOp) &&
                             logicOp.Item1?.ToUpper() == "OR";

            if (isOrLogic)
            {
                // Search bar — OR logic, ek value sab columns mein dhundo
                var searchValue = filters
                    .Where(f => f.Value.Item2?.ToLower() == "contains")
                    .Select(f => f.Value.Item1)
                    .FirstOrDefault();

                if (!string.IsNullOrEmpty(searchValue))
                {
                    var sv = searchValue.ToLower();
                    memList = memList.Where(item =>
                        (item.TicketNo?.ToLower().Contains(sv) ?? false) ||
                        (item.CustomerName?.ToLower().Contains(sv) ?? false) ||
                        (item.ComplaintTypeName?.ToLower().Contains(sv) ?? false) ||
                        (item.MachineName?.ToLower().Contains(sv) ?? false) ||
                        (item.ComplainReasonName?.ToLower().Contains(sv) ?? false) ||
                        (item.DepartmentName?.ToLower().Contains(sv) ?? false) ||
                        (item.StatusName?.ToLower().Contains(sv) ?? false) ||
                        (item.AssignedToName?.ToLower().Contains(sv) ?? false) ||
                        (item.CreatedByName?.ToLower().Contains(sv) ?? false) ||
                        (item.CreatedByMobile?.ToLower().Contains(sv) ?? false) ||
                        (item.Description?.ToLower().Contains(sv) ?? false) ||
                        (item.CompletedAndPendingHoursFormatted?.ToLower().Contains(sv) ?? false) ||
                        (item.StandardTimeHrsFormatted?.ToLower().Contains(sv) ?? false) ||
                        (item.VariationFormatted?.ToLower().Contains(sv) ?? false)
                    );
                }
            }
            else
            {
                // Column filters — AND logic
                foreach (var kv in filters)
                {
                    var propName = kv.Key;
                    var rawValue = kv.Value.Item1;
                    var op = kv.Value.Item2?.ToLower();

                    // Reserved keys skip karo
                    if (propName.Equals("page", StringComparison.OrdinalIgnoreCase) ||
                        propName.Equals("pageSize", StringComparison.OrdinalIgnoreCase) ||
                        propName.Equals("logicOperator", StringComparison.OrdinalIgnoreCase) ||
                        propName.Equals("sortField", StringComparison.OrdinalIgnoreCase) ||
                        propName.Equals("sortDir", StringComparison.OrdinalIgnoreCase) ||
                        propName.Equals("StatusId", StringComparison.OrdinalIgnoreCase)) // already DB level pe laga
                        continue;

                    var prop = typeof(TicketListViewDto).GetProperty(propName);
                    if (prop == null || propName == "CreatedOn" || propName == "CreatedOn_2") continue;

                    memList = op switch
                    {
                        "contains" => memList.Where(x =>
                            prop.GetValue(x)?.ToString()?.ToLower()
                                .Contains(rawValue.ToLower()) ?? false),

                        "=" or "equals" => memList.Where(x =>
                            prop.GetValue(x)?.ToString() == rawValue),

                        "!=" or "notequals" => memList.Where(x =>
                            prop.GetValue(x)?.ToString() != rawValue),

                        "startswith" => memList.Where(x =>
                            prop.GetValue(x)?.ToString()?.ToLower()
                                .StartsWith(rawValue.ToLower()) ?? false),

                        "endswith" => memList.Where(x =>
                            prop.GetValue(x)?.ToString()?.ToLower()
                                .EndsWith(rawValue.ToLower()) ?? false),

                        _ => memList
                    };

                    //memList = op switch
                    //{
                    //    "contains" => memList.Where(x =>
                    //        prop.GetValue(x)?.ToString()?.ToLower()
                    //            .Contains(rawValue.ToLower()) ?? false),

                    //    // ✅ Ye "=" case replace karo
                    //    "=" or "equals" => memList.Where(x =>
                    //    {
                    //        var val = prop.GetValue(x);
                    //        // DateTime ke liye sirf Date compare karo (time ignore)
                    //        if (val is DateTime dt && DateTime.TryParse(rawValue, out var filterDate))
                    //            return dt.Date == filterDate.Date;
                    //        return val?.ToString() == rawValue;
                    //    }),

                    //    // ✅ Ye "!=" case replace karo
                    //    "!=" or "notequals" => memList.Where(x =>
                    //    {
                    //        var val = prop.GetValue(x);
                    //        if (val is DateTime dt && DateTime.TryParse(rawValue, out var filterDate))
                    //            return dt.Date != filterDate.Date;
                    //        return val?.ToString() != rawValue;
                    //    }),

                    //    // ✅ Date range ke liye >= aur <= bhi add karo
                    //    ">=" => memList.Where(x =>
                    //    {
                    //        var val = prop.GetValue(x);
                    //        if (val is DateTime dt && DateTime.TryParse(rawValue, out var filterDate))
                    //            return dt.Date >= filterDate.Date;
                    //        return false;
                    //    }),

                    //    "<=" => memList.Where(x =>
                    //    {
                    //        var val = prop.GetValue(x);
                    //        if (val is DateTime dt && DateTime.TryParse(rawValue, out var filterDate))
                    //            return dt.Date <= filterDate.Date;
                    //        return false;
                    //    }),

                    //    "startswith" => memList.Where(x =>
                    //        prop.GetValue(x)?.ToString()?.ToLower()
                    //            .StartsWith(rawValue.ToLower()) ?? false),

                    //    "endswith" => memList.Where(x =>
                    //        prop.GetValue(x)?.ToString()?.ToLower()
                    //            .EndsWith(rawValue.ToLower()) ?? false),

                    //    _ => memList
                    //};
                }
            }

            // ✅ STEP 5: Sorting in-memory
            if (filters.TryGetValue("sortField", out var sf) && !string.IsNullOrEmpty(sf.Item1))
            {
                var sortField = sf.Item1;
                var sortDir = filters.TryGetValue("sortDir", out var sd) ? sd.Item1 : "desc";
                var sortProp = typeof(TicketListViewDto).GetProperty(sortField);

                if (sortProp != null)
                {
                    memList = sortDir == "asc"
                        ? memList.OrderBy(x => sortProp.GetValue(x))
                        : memList.OrderByDescending(x => sortProp.GetValue(x));
                }
            }

            // ✅ STEP 6: Count aur Paging
            int pageNumber = 1, pageSize = 10;
            if (filters.TryGetValue("page", out var pg)) int.TryParse(pg.Item1, out pageNumber);
            if (filters.TryGetValue("pageSize", out var ps)) int.TryParse(ps.Item1, out pageSize);

            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Max(1, pageSize);

            // ✅ TryGetValue se safe access
            // ✅ IsNullOrEmpty condition sahi ki - !IsNullOrEmpty matlab value hai tabhi convert karo
            // ✅ From date me >= aur To date me <= hona chahiye

            // ✅ FromDate - din ka start (00:00:00)
            if (filters.TryGetValue("CreatedOn", out var fromDate) &&
                !string.IsNullOrEmpty(fromDate.Item1))
            {
                DateTime from = Convert.ToDateTime(fromDate.Item1).Date; // Sirf Date, time 00:00:00
                memList = memList.Where(x => x.CreatedOn.Date >= from);
            }

            // ✅ ToDate - din ka end (23:59:59)
            if (filters.TryGetValue("CreatedOn_2", out var toDate) &&
                !string.IsNullOrEmpty(toDate.Item1))
            {
                DateTime to = Convert.ToDateTime(toDate.Item1).Date.AddDays(1).AddSeconds(-1); // 23:59:59
                memList = memList.Where(x => x.CreatedOn <= to);
            }

            int totalCount = memList.Count();



            var pagedData = memList
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (pagedData, totalCount);
        }
        #endregion

        public async Task<TicketDetails?> GetByIdAsync(int id)
        {
            return await _context.TicketDetails
                .FirstOrDefaultAsync(t => t.Id == id && t.IsDeleted == null);
        }

        public async Task<TicketListViewDto?> GetByTicketNoAsync(string ticketNo)
        {
            if (string.IsNullOrWhiteSpace(ticketNo))
                return null;

            ticketNo = ticketNo.Trim();

            var query =
                from td in _context.TicketDetails
                join ct in _context.ComplaintType
                    on td.ComplaintTypeId equals ct.Id

                join u in _context.User
                    on td.AssignedTo equals u.Id into userJoin
                from u in userJoin.DefaultIfEmpty()

                join p in _context.Priority
                    on td.PriorityId equals p.Id into priorityJoin
                from p in priorityJoin.DefaultIfEmpty()

                join c in _context.User
                    on td.CustomerId equals c.Id into customerJoin
                from c in customerJoin.DefaultIfEmpty()

                join s in _context.Status
                    on td.StatusId equals s.Id into statusJoin
                from s in statusJoin.DefaultIfEmpty()

                join cs in _context.ComplainReason
                    on td.ComplainReasonId equals cs.Id into complainReasonJoin
                from cs in complainReasonJoin.DefaultIfEmpty()

                join i in _context.Item
                    on td.MachineId equals i.Id into itemJoin
                from i in itemJoin.DefaultIfEmpty()


                where td.IsDeleted == null && td.TicketNo == ticketNo
                orderby td.CreatedOn descending
                select new TicketListViewDto
                {
                    Id = td.Id,
                    TicketNo = td.TicketNo,
                    CustomerName = c != null ? c.Name : null,
                    Email = c != null ? c.Email : null,
                    Mobile = c != null ? c.PhoneNumber : null,
                    ComplaintTypeName = ct.Name,
                    Priority = p != null ? p.Name : null,
                    PriorityId = td.PriorityId == 0 ? null : td.PriorityId,
                    CreatedBy = td.CreatedBy,
                    StatusId = td.StatusId == 0 ? 1 : td.StatusId, // if null then sending 1 for defautl Actvie 
                    Description = td.Description ?? td.Remark,
                    CreatedOn = td.CreatedOn,
                    ClosedOn = td.ClosedOn,
                    AssignedTo = td.AssignedTo == 0 ? null : td.AssignedTo,
                    CustomerId = td.CustomerId == 0 ? null : td.CustomerId,
                    AssignedToName = u != null ? u.Name : null,
                    StatusName = s != null ? s.Name : null,
                    ComplainReasonName = cs != null ? cs.Desription : null,
                    ItemName = i != null ? i.Name : null,
                    Remark = td.Remark,
                    MachineId = td.MachineId,
                };

            //return await query.FirstOrDefaultAsync(x => x.TicketNo == ticketNo);
            return await query.FirstOrDefaultAsync();
        }

        public async Task AddAsync(TicketDetails ticket)
        {
            await _context.TicketDetails.AddAsync(ticket);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TicketDetails ticket)
        {
            _context.TicketDetails.Update(ticket);
            await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var ticket = await _context.TicketDetails
                .FirstOrDefaultAsync(t => t.Id == id && t.IsDeleted == null);

            if (ticket == null)
                return 0;

            ticket.IsDeleted = DateTime.Now;
            _context.TicketDetails.Update(ticket);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }

        // Generate Ticket No
        //public async Task<int> GetNextTicketSequenceAsync()
        //{
        //    var lastTicketNo = await _context.TicketDetails
        //        .OrderByDescending(x => x.Id)
        //        .Select(x => x.TicketNo)
        //        .FirstOrDefaultAsync();
        //    if (string.IsNullOrEmpty(lastTicketNo))
        //        return 1;
        //    // Expected format: T000123
        //    if (!lastTicketNo.StartsWith("T"))
        //        return 1;
        //    var numericPart = lastTicketNo.Substring(1);
        //    if (!int.TryParse(numericPart, out int lastNumber))
        //        return 1;
        //    return lastNumber + 1;
        //}

        public async Task<string> GetNextTicketNoAsync()
        {
            return _context.Database
                .SqlQuery<string>($"EXEC dbo.Usp_GenerateTicketNo")
                .AsEnumerable()     // ← VERY IMPORTANT
                .First();
        }

        // SAVE DOCUMENT INTO Document TABLE
        public async Task SaveDocumentAsync(Document document)
        {
            _context.Document.Add(document);
            await _context.SaveChangesAsync();
        }


        public List<UserViewModel> GetServiceEngineersByCustomer(int customerId)
        {
            // Check if customer has mapped service engineers
            //bool hasCustomerSE = _context.CustomerServiceEngineer
            //    .Any(cs => cs.CustomerId == customerId);

            //if (hasCustomerSE)
            //{
            //    // Fetch mapped service engineers
            //    return _context.CustomerServiceEngineer
            //        .Where(cs => cs.CustomerId == customerId && cs.IsDeleted == null)
            //        .Join(
            //            _context.User,
            //            cs => cs.ServiceEngineerId,
            //            u => u.Id,
            //            (cs, u) => new UserViewModel
            //            {
            //                Id = u.Id,
            //                Name = u.Name
            //            }
            //        )
            //        .ToList();
            //}

            // Fallback: fetch all service engineers (UserTypeId = 3)
            return _context.User
                .Where(u => u.UserTypeId == 3 && u.IsDeleted == null && u.IsActive==true)
                .Select(u => new UserViewModel
                {
                    Id = u.Id,
                    Name = u.Name
                })
                .ToList();
        }


        public List<TicketDocumentViewModel> GetTicketDocuments(int ticketId, string source)
        {
            return _context.Document
                .Where(x => x.SourceId == ticketId && (x.Source == source || x.Source == "TicketDocument") && x.IsDeleted == null)
                .Select(x => new TicketDocumentViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    FileName = x.UniqueName + x.Extention,
                    FilePath = x.ServerPath + "\\" + x.UniqueName + x.Extention
                })
                .ToList();
        }

        //public async Task<int?> AutoAssignIdByMachineId(int? machineId , int userId, int complaintTypeId)
        //{

        //    // 1. Get DepartmentId of the machine

        //    var departmentId = await _context.Item

        //        .Where(i => i.Id == machineId && i.IsDeleted == null)

        //        .Select(i => i.DepartmentId)

        //        .FirstOrDefaultAsync();

        //    if (departmentId == 0) // No department found

        //        return null;

        //    // 2. Get all users in that department

        //    var usersInDept = _context.User

        //        .Where(u => u.DepartmentId == departmentId && u.UserTypeId == 3 && u.ComplaintTypeId == complaintTypeId && u.Id != userId && u.IsDeleted == null && u.IsActive == true);

        //    // 3. Find user with the lowest ticket count

        //    var userWithLowestTickets = await usersInDept

        //        .Select(u => new

        //        {

        //            UserId = u.Id,

        //            TicketCount = _context.TicketDetails.Count(td => td.AssignedTo == u.Id)

        //        })

        //        .OrderBy(x => x.TicketCount)

        //        .ThenBy(x => x.UserId) // Optional: deterministic if multiple users have same ticket count

        //        .FirstOrDefaultAsync();

        //    return userWithLowestTickets?.UserId;
        //}


        public async Task<int?> AutoAssignIdByMachineId(int? machineId, int userId, int complaintTypeId)
        {
            var departmentId = await _context.Item
                .Where(i => i.Id == machineId && i.IsDeleted == null)
                .Select(i => i.DepartmentId)
                .FirstOrDefaultAsync();

            if (departmentId == null || departmentId == 0)
                return null;

            var query =
                from u in _context.User
                join ud in _context.UserDepartment
                    on u.Id equals ud.UserId
                where ud.DepartmentId == departmentId
                      && ud.IsDeleted == null
                      && u.UserTypeId == 3
                      && u.ComplaintTypeId == complaintTypeId
                      && u.Id != userId
                      && u.IsDeleted == null
                      && u.IsActive == true
                select new
                {
                    UserId = u.Id,
                    TicketCount = _context.TicketDetails
                        .Count(td => td.AssignedTo == u.Id)
                };

            var result = await query
                .OrderBy(x => x.TicketCount)
                .ThenBy(x => x.UserId)
                .FirstOrDefaultAsync();

            return result?.UserId;
        }

        public async Task AddStatusLogAsync(TicketStatusLog log)
        {
            await _context.TicketStatusLog.AddAsync(log);
            await _context.SaveChangesAsync();
        }


        public async Task<TicketDashboardStatsDto> GetDashboardStatsAsync(string userType, int userId)
        {
            // Get current user details (mirrors GetAllAsync)
            var currentUser = await _context.User
                .Where(u => u.Id == userId)
                .Select(u => new { u.UserTypeId, u.DesignationId, u.ComplaintTypeId })
                .FirstOrDefaultAsync();

            if (currentUser == null)
                return new TicketDashboardStatsDto();

            int? designationId = currentUser.DesignationId;
            int? complaintTypeId = currentUser.ComplaintTypeId;

            // Get departments assigned to current user (used for Head roles)
            var userDepartmentIds = await _context.UserDepartment
                .Where(ud => ud.UserId == userId && ud.IsDeleted == null)
                .Select(ud => ud.DepartmentId)
                .ToListAsync();

            //var baseQuery = _context.TicketDetails
            //    .Join(_context.Item,
            //        td => td.MachineId,
            //        itm => itm.Id,
            //        (td, itm) => new { td, itm })
            var baseQuery = _context.TicketDetails
                    .GroupJoin(_context.Item,
                        td => td.MachineId,
                        itm => itm.Id,
                        (td, itms) => new { td, itms })
                    .SelectMany(
                        x => x.itms.DefaultIfEmpty(),
                        (x, itm) => new { x.td, itm })
                    .Where(x =>
                userType == "Admin"

                || (
                    userType == "Customer"
                    && designationId == 1
                    && userDepartmentIds.Contains((int)x.itm.DepartmentId)
                )

                || (
                    userType == "Service Engineer"
                    && designationId == 1
                    && userDepartmentIds.Contains((int)x.itm.DepartmentId)
                )

                || (
                    userType == "Service Engineer"
                    && (designationId == null || designationId != 1)
                    && x.td.AssignedTo == userId
                )

                    || (
                    userType == "Service Engineer"
                    && (x.td.AssignedTo == null || x.td.AssignedTo == 0)
                    //&& x.td.StatusId != 3
                    && x.td.StatusId == 4 
                    && userDepartmentIds.Contains((int)x.itm.DepartmentId)
                )

                || (
                    //userType != "Admin"
                    //&& userType != "Service Engineer"&& 
                    x.td.CreatedBy == userId
                )
            );

            // Use a projected query to access td fields cleanly
            var ticketQuery = baseQuery.Select(x => x.td);

            var all = await ticketQuery.CountAsync();
            var active = await ticketQuery.CountAsync(x => x.StatusId == 1);
            var inProgress = await ticketQuery.CountAsync(x => x.StatusId == 2);
            var closed = await ticketQuery.CountAsync(x => x.StatusId == 3);
            var unassigned = await ticketQuery.CountAsync(x => x.StatusId == 4);
            //var unassigned = await ticketQuery.CountAsync(x => (x.AssignedTo == null || x.AssignedTo == 0) && x.StatusId != 3);

            // USER TYPE WISE COUNTS (NO USER FILTER)
            var userTypeCounts = await _context.User
                .Where(x => x.IsDeleted == null && x.IsActive == true)
                .GroupBy(u => u.UserTypeId)
                .Select(g => new { UserTypeId = g.Key, Count = g.Count() })
                .ToListAsync();

            // Daily Status Report (Line Chart)
            var last15Days = DateTime.Today.AddDays(-14);

            var dailyStatus = ticketQuery
                .Where(x => x.CreatedOn >= last15Days)
                .GroupBy(x => x.CreatedOn.Date)
                .AsEnumerable()
                .Select(g => new DailyTicketDto
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    Active = g.Count(x => x.StatusId == 1),
                    InProgress = g.Count(x => x.StatusId == 2),
                    Closed = g.Count(x => x.StatusId == 3)
                })
                .OrderBy(x => x.Date)
                .ToList();

            // Ticket Age Report
            var today = DateTime.Today;

            var ticketAgeData = await ticketQuery
                .Where(x => x.StatusId != 3)  // Not inlcued Closed Tickets
                .Select(x => EF.Functions.DateDiffDay(x.CreatedOn, today))
                .ToListAsync();

            var ticketAge = new List<TicketAgeDto>
            {
                new TicketAgeDto { Label = "≤ 3 Days",  Count = ticketAgeData.Count(x => x <= 3) },
                new TicketAgeDto { Label = "3 – 6 Days", Count = ticketAgeData.Count(x => x > 3 && x <= 6) },
                new TicketAgeDto { Label = "≥ 6 Days",  Count = ticketAgeData.Count(x => x > 6) }
            };

            // Priority Report
            var priorityData = await ticketQuery
                .Join(_context.Priority,
                    q => q.PriorityId,
                    p => p.Id,
                    (q, p) => new { q, p })
                .GroupBy(x => x.p.Name)
                .Select(g => new PriorityDto { Priority = g.Key, Count = g.Count() })
                .ToListAsync();

            // Engineer Report
            var engineerData = await ticketQuery
                .Where(x => x.AssignedTo != null)
                .Join(_context.User,
                    t => t.AssignedTo,
                    u => u.Id,
                    (t, u) => new { t, u })
                .GroupBy(x => x.u.Name)
                .Select(g => new EngineerTicketDto { EngineerName = g.Key, Count = g.Count() })
                .ToListAsync();

            return new TicketDashboardStatsDto
            {
                AllTickets = all,
                ActiveTickets = active,
                InProgressTickets = inProgress,
                ClosedTickets = closed,
                UnassignedTickets = unassigned,

                ActivePercentage = all == 0 ? 0 : (active * 100 / all),
                InProgressPercentage = all == 0 ? 0 : (inProgress * 100 / all),
                ClosedPercentage = all == 0 ? 0 : (closed * 100 / all),
                UnassignedPercentage = all == 0 ? 0 : (unassigned * 100 / all),

                AdminTickets = userTypeCounts.FirstOrDefault(x => x.UserTypeId == 1)?.Count ?? 0,
                CustomerTickets = userTypeCounts.FirstOrDefault(x => x.UserTypeId == 2)?.Count ?? 0,
                ServiceEngineerTickets = userTypeCounts.FirstOrDefault(x => x.UserTypeId == 3)?.Count ?? 0,
                SalesManTickets = userTypeCounts.FirstOrDefault(x => x.UserTypeId == 4)?.Count ?? 0,
                UserTickets = userTypeCounts.FirstOrDefault(x => x.UserTypeId == 5)?.Count ?? 0,

                DailyStatus = dailyStatus,
                TicketAge = ticketAge,
                PriorityData = priorityData,
                EngineerData = engineerData
            };
        }


        public async Task<List<TicketStatusChartDto>> GetTicketStatusAsync(DateTime fromDate, DateTime toDate)
        {
            var data = await _context.TicketStatusLog
                .Where(x => x.CreatedOn.Date >= fromDate.Date && x.CreatedOn.Date <= toDate.Date)
                .GroupBy(x => x.CreatedOn.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Active = g.Count(x => x.StatusId == 1),
                    InProgress = g.Count(x => x.StatusId == 2),
                    Closed = g.Count(x => x.StatusId == 3)
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            return data.Select(x => new TicketStatusChartDto
            {
                Date = x.Date.ToString("MM/dd"),
                Active = x.Active,
                InProgress = x.InProgress,
                Closed = x.Closed
            }).ToList();
        }


        public async Task<int> InsertTicketLogAsync(Cpl_TicketLog ticketLog)
        {
            using (var connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                SqlCommand command = new SqlCommand("Usp_InsertTicketLog", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TicketId", ticketLog.TicketId);
                command.Parameters.AddWithValue("@Code", ticketLog.Code ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@CommentAndReply", ticketLog.CommentAndReplay ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@CommentAndReolayInternal", ticketLog.CommentAndReolayInternal ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IsPrivate", ticketLog.IsPrivate);
                command.Parameters.AddWithValue("@CommentedBy", ticketLog.CommentedBy ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@UserId", ticketLog.UserId ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@CreatedBy", ticketLog.CreatedBy);
                command.Parameters.AddWithValue("@CreatedOn", ticketLog.CreatedOn);
                command.Parameters.AddWithValue("@ComplaintImageId", ticketLog.ComplaintImageId ?? (object)DBNull.Value);
                connection.Open();
                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
        }

        public List<TicketLog> GetTicketLogAsync(int ticketId, bool? isPrivate)
        {
            List<TicketLog> list = new List<TicketLog>();
            using (var connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                SqlCommand command = new SqlCommand("Usp_GetTicketLogDetails", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TicketId", ticketId);
                command.Parameters.AddWithValue("@IsPrivate", isPrivate.HasValue ? (object)isPrivate.Value : DBNull.Value);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new TicketLog
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Code = reader["Code"] == DBNull.Value ? "" : (string)reader["Code"],
                        TicketId = Convert.ToInt32(reader["TicketId"]),
                        CommentAndReolay = reader["CommentAndReplay"] == DBNull.Value ? "" : (string)reader["CommentAndReplay"],
                        CommentAndReolayInternal = reader["CommentAndReolayInternal"] == DBNull.Value ? "" : (string)reader["CommentAndReolayInternal"],
                        IsPrivate = reader["IsPrivate"] == DBNull.Value ? false : Convert.ToBoolean(reader["IsPrivate"]),
                        CommentedBy = reader["CommentedBy"] == DBNull.Value ? "" : (string)reader["CommentedBy"],
                        CreatedBy = Convert.ToInt32(reader["CreatedBy"]),
                        CreatedOn = Convert.ToDateTime(reader["CreatedOn"]),
                        ComplaintImageId = reader["ComplaintImageId"] == DBNull.Value ? "" : (string)reader["ComplaintImageId"],
                        UserId = reader["UserId"] == DBNull.Value ? "" : (string)reader["UserId"],
                        UserName = reader["UserName"] == DBNull.Value ? "" : (string)reader["UserName"],
                    });
                }
                reader.Close();
            }
            return list;
        }

        public string? GetComplaintImageIdAsync(int logId)
        {
            return _context.Cpl_TicketLog
                .Where(x => x.Id == logId)
                .Select(x => x.ComplaintImageId)
                .FirstOrDefault();
        }


        public async Task<Item> GetItemByIdAsync(int id)
        {
            var item = await _context.Item
                .Include(x => x.Department)
                .Include(x => x.Category)
                .Include(x => x.SubCategory)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (item != null)
            {
                item.DepartmentName = item.Department?.Name;
                item.CategoryName = item.Category?.Name;
                item.SubCategoryName = item.SubCategory?.Name;
            }

            return item;
        }

        // -------------------------------------------------------
        // 1. Pending Tickets — No date filter
        // -------------------------------------------------------
        // SP1 — Type wise list
        public async Task<List<PendingTicketByTypeDto>> GetPendingTicketsByTypeAsync()
        {
            List<PendingTicketByTypeDto> list = new List<PendingTicketByTypeDto>();

            using (var connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                SqlCommand command = new SqlCommand("Usp_GetPendingTicketsByType", connection);
                command.CommandType = CommandType.StoredProcedure;

                await connection.OpenAsync();
                SqlDataReader reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new PendingTicketByTypeDto
                    {
                        ComplainType = reader["ComplainType"] == DBNull.Value ? "" : (string)reader["ComplainType"],
                        NoOfTickets = Convert.ToInt32(reader["NoOfTickets"]),
                        AvgPendingHours = reader["AvgPendingHours"] == DBNull.Value ? "" : (string)reader["AvgPendingHours"]
                    });
                }

                reader.Close();
            }

            return list;
        }

        // SP2 — Department list by type (partial call)
        public async Task<List<PendingDepartmentByTypeDto>> GetPendingDepartmentsByTypeAsync(string complainType)
        {
            List<PendingDepartmentByTypeDto> list = new List<PendingDepartmentByTypeDto>();

            using (var connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                SqlCommand command = new SqlCommand("Usp_GetPendingDepartmentsByType", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ComplainType", complainType);

                await connection.OpenAsync();
                SqlDataReader reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new PendingDepartmentByTypeDto
                    {
                        TicketId = Convert.ToInt32(reader["TicketId"]),
                        DepartmentName = reader["DepartmentName"] == DBNull.Value ? "" : (string)reader["DepartmentName"],
                        MachineName = reader["MachineName"] == DBNull.Value ? "" : (string)reader["MachineName"],
                        PendingHours = reader["PendingHours"] == DBNull.Value ? "" : (string)reader["PendingHours"],
                        CreatedOn = Convert.ToDateTime(reader["CreatedOn"])
                    });
                }

                reader.Close();
            }

            return list;
        }

        // -------------------------------------------------------
        // 2. Top 5 Breakdowns — With date filter
        // -------------------------------------------------------
        public async Task<List<Top5BreakdownDto>> GetTop5BreakdownsAsync(DateTime fromDate, DateTime toDate)
        {
            List<Top5BreakdownDto> list = new List<Top5BreakdownDto>();

            using (var connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                SqlCommand command = new SqlCommand("Usp_GetTop5Breakdowns", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromDate", fromDate.Date);
                command.Parameters.AddWithValue("@ToDate", toDate.Date);

                await connection.OpenAsync();
                SqlDataReader reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new Top5BreakdownDto
                    {
                        BreakdownDescription = reader["BreakdownDescription"] == DBNull.Value ? "" : (string)reader["BreakdownDescription"],
                        Department = reader["Department"] == DBNull.Value ? "" : (string)reader["Department"],
                        NoOfOccurrence = Convert.ToInt32(reader["NoOfOccurrence"])
                    });
                }

                reader.Close();
            }

            return list;
        }

        // -------------------------------------------------------
        // 3. Machine Wise Downtime — With date filter
        // -------------------------------------------------------
        public async Task<List<MachineDowntimeDto>> GetMachineWiseDowntimeAsync(DateTime fromDate, DateTime toDate)
        {
            List<MachineDowntimeDto> list = new List<MachineDowntimeDto>();

            using (var connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                SqlCommand command = new SqlCommand("Usp_GetMachineWiseDowntime", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromDate", fromDate.Date);
                command.Parameters.AddWithValue("@ToDate", toDate.Date);

                await connection.OpenAsync();
                SqlDataReader reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new MachineDowntimeDto
                    {
                        MachineName = reader["MachineName"] == DBNull.Value ? "" : (string)reader["MachineName"],
                        Department = reader["Department"] == DBNull.Value ? "" : (string)reader["Department"],
                        DowntimeInHours = reader["DowntimeInHours"] == DBNull.Value ? "" : (string)reader["DowntimeInHours"]
                    });
                }

                reader.Close();
            }

            return list;
        }

        // -------------------------------------------------------
        // 4. Equipment Availability — With date filter
        // -------------------------------------------------------
        public async Task<List<EquipmentAvailabilityDto>> GetEquipmentAvailabilityAsync(DateTime fromDate, DateTime toDate)
        {
            List<EquipmentAvailabilityDto> list = new List<EquipmentAvailabilityDto>();

            using (var connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                SqlCommand command = new SqlCommand("Usp_GetEquipmentAvailability", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromDate", fromDate.Date);
                command.Parameters.AddWithValue("@ToDate", toDate.Date);

                await connection.OpenAsync();
                SqlDataReader reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new EquipmentAvailabilityDto
                    {
                        Department = reader["Department"] == DBNull.Value ? "" : (string)reader["Department"],
                        NoOfMachines = Convert.ToInt32(reader["NoOfMachines"]),
                        TotalHours = reader["TotalHours"] == DBNull.Value ? "" : (string)reader["TotalHours"],
                        AvailableHours = reader["AvailableHours"] == DBNull.Value ? 0 : Convert.ToInt32(reader["AvailableHours"]),
                        Percentage = reader["Percentage"] == DBNull.Value ? "" : (string)reader["Percentage"]
                    });
                }

                reader.Close();
            }

            return list;
        }

        public async Task<List<EngineerDto>> GetAllEngineers(int? leadEngineerId)
        {
            return await _context.User.Where(x => x.IsActive == true && x.IsDeleted == null && x.UserTypeId == 3 && x.ComplaintTypeId == 2 && x.Id != leadEngineerId).Select(x => new EngineerDto
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                PhoneNo = x.PhoneNumber,
            })
                .ToListAsync();
        }
        public async Task<List<EngineerDto>> GetAllMechanicalEngineers(int? leadEngineerId)
        {
            return await _context.User.Where(x => x.IsActive == true && x.IsDeleted == null && x.UserTypeId == 3 && x.ComplaintTypeId == 3 && x.Id != leadEngineerId).Select(x => new EngineerDto
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                PhoneNo = x.PhoneNumber,
            })
                .ToListAsync();
        }

        // ── Checklist ─────────────────────────────────────────────────────────────
        public async Task SaveChecklistItemsAsync(int ticketId, List<ChecklistItemSaveDto> items)
        {
            if (items == null || !items.Any()) return;

            var validItems = items.Where(x => x.Id > 0).ToList();
            if (!validItems.Any()) return;

            var ids = validItems.Select(x => x.Id).ToList();

            var existingRows = await _context.TicketDetailsCheckListItem
                .Where(x => x.TicketId == ticketId
                         && ids.Contains(x.Id)
                         && x.IsDeleted == null)
                .ToListAsync();

            foreach (var dto in validItems)
            {
                var row = existingRows.FirstOrDefault(x => x.Id == dto.Id);
                if (row == null) continue;
                row.IsDone = dto.IsDone;
                row.Remarks = dto.Remarks;
            }

            await _context.SaveChangesAsync();
        }

        // ── Electrical Engineers ──────────────────────────────────────────────────
        public async Task SaveElectricalEngineersAsync(int ticketId,
            List<SupportiveElectricalEngineerSaveDto> items)
        {
            if (items == null || !items.Any()) return;

            // DB se existing active rows fetch karo
            var existing = await _context.SupportiveElectricalEngineer
                .Where(x => x.TicketId == ticketId && x.IsDeleted == null)
                .ToListAsync();

            var incomingIds = items
                .Where(x => x.Id > 0)
                .Select(x => x.Id)
                .ToHashSet();

            // Jo grid se remove ho gaye unhe soft delete karo
            //foreach (var row in existing.Where(r => !incomingIds.Contains(r.Id)))
            //    row.IsDeleted = DateTime.Now;

            foreach (var dto in items)
            {
                if (dto.EngineerId <= 0) continue; // empty row skip karo

                if (dto.Id > 0)
                {
                    // Existing row update karo
                    var row = existing.FirstOrDefault(r => r.Id == dto.Id);
                    if (row == null) continue;
                    row.EngineerId = dto.EngineerId;
                    row.PhoneNo = dto.PhoneNo;
                    row.Email = dto.Email;
                    row.StatusId = dto.StatusId;
                }
                else
                {
                    // Naya row insert karo
                    _context.SupportiveElectricalEngineer.Add(new SupportiveElectricalEngineer
                    {
                        TicketId = ticketId,
                        EngineerId = dto.EngineerId,
                        PhoneNo = dto.PhoneNo,
                        Email = dto.Email,
                        StatusId = dto.StatusId,
                        //EngineerType = "Mechanical"
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        // ── Mechanical Engineers ──────────────────────────────────────────────────
        public async Task SaveMechanicalEngineersAsync(
            int ticketId,
            List<SupportiveElectricalEngineerSaveDto> items)
        {
            if (items == null || !items.Any()) return;

            var existing = await _context.SupportiveElectricalEngineer
                .Where(x => x.TicketId == ticketId && x.IsDeleted == null )
                .ToListAsync();

            var incomingIds = items
                .Where(x => x.Id > 0)
                .Select(x => x.Id)
                .ToHashSet();

            // Soft delete removed rows
            //foreach (var row in existing.Where(r => !incomingIds.Contains(r.Id)))
            //    row.IsDeleted = DateTime.Now;

            foreach (var dto in items)
            {
                if (dto.EngineerId <= 0) continue;

                if (dto.Id > 0)
                {
                    var row = existing.FirstOrDefault(r => r.Id == dto.Id);
                    if (row == null) continue;
                    row.EngineerId = dto.EngineerId;
                    row.PhoneNo = dto.PhoneNo;
                    row.Email = dto.Email;
                    row.StatusId = dto.StatusId;
                }
                else
                {
                    _context.SupportiveElectricalEngineer.Add(new SupportiveElectricalEngineer
                    {
                        TicketId = ticketId,
                        EngineerId = dto.EngineerId,
                        PhoneNo = dto.PhoneNo,
                        Email = dto.Email,
                        StatusId = dto.StatusId,
                    });
                }
            }

            await _context.SaveChangesAsync();
        }
        public async Task<List<int>> GetExistingSupportiveEngineerIds(int ticketId)
        {
            return await _context.SupportiveElectricalEngineer
                .Where(x =>
                    x.TicketId == ticketId
                    && x.IsDeleted == null)
                .Select(x => x.EngineerId)
                .Distinct()
                .ToListAsync();
        }


    }
}
