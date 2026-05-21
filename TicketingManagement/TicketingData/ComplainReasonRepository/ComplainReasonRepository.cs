using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel.ComplainReason;
using TicketingData.Filters;
using TicketingModel.ComplainReason;

namespace TicketingData.ComplainReasonRepository
{
    public class ComplainReasonRepository : IComplainReasonRepository
    {
        private readonly ApplicationDbContext _context;
        public ComplainReasonRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        //public async Task<(List<ComplainReason>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        //{
        //    var query = _context.ComplainReason
        //        .Where(e => e.IsDeleted == null)
        //        .OrderByDescending(e => e.CreatedOn)
        //        .AsNoTracking();

        //    query = QueryableExtensions.CreateLinqQueryWithApplyFilters(
        //        query, filters, out int totalCount);

        //    var data = await query.ToListAsync();
        //    return (data, totalCount);
        //}

        public async Task<(List<ComplainReasonViewModel>, int TotalCount)> GetAllAsync(Dictionary<string, (string, string)> filters)
        {
            var query =
                from cr in _context.ComplainReason
                join d in _context.Department
                    on cr.DepartmentId equals d.Id
                where cr.IsDeleted == null
                orderby cr.CreatedOn descending
                select new ComplainReasonViewModel
                {
                    Id = cr.Id,
                    Code = cr.Code,
                    Desription = cr.Desription,
                    StandardTimeHrs = cr.StandardTimeHrs,
                    IsActive = cr.IsActive,

                    CompanyId = cr.CompanyId,
                    DepartmentId = cr.DepartmentId,
                    BranchId = cr.BranchId,
                    ComplaintTypeId = cr.ComplaintTypeId,

                    DepartmentName = d.Name,
                    CreatedOn = cr.CreatedOn
                };


            query = QueryableExtensions.CreateLinqQueryWithApplyFilters(
                query, filters, out int totalCount);

            var data = await query.AsNoTracking().ToListAsync();
            return (data, totalCount);
        }

        public async Task<ComplainReason?> GetByIdAsync(int id)
        {
            return await _context.ComplainReason.FindAsync(id);
        }
        public async Task<ComplainReason?> GetByCodeAsync(string code)
        {
            return await _context.ComplainReason
                .FirstOrDefaultAsync(r => r.Code == code && r.IsDeleted == null);
        }
        public async Task AddAsync(ComplainReason complainReason)
        {
            await _context.ComplainReason.AddAsync(complainReason);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(ComplainReason complainReason)
        {
            _context.ComplainReason.Update(complainReason);
            await _context.SaveChangesAsync();
        }
        public async Task<int> DeleteAsync(int id)
        {
            var complainReason = await _context.ComplainReason.FindAsync(id);
            if (complainReason == null)
                return 0;

            complainReason.IsDeleted = DateTime.Now;
            _context.ComplainReason.Update(complainReason);

            return await _context.SaveChangesAsync() > 0 ? 1 : 0;
        }
        public async Task<bool> ExistsAsync(string code, int idToExclude)
        {
            if (string.IsNullOrWhiteSpace(code))
                return false;

            code = code.Trim().ToLower();

            return await _context.ComplainReason
                .AnyAsync(r => r.Code != null &&
                               r.Code.ToLower() == code &&
                               r.Id != idToExclude &&
                               r.IsDeleted == null);
        }
        //public async Task<string?> GetLastCodeAsync()
        //{
        //    return await _context.ComplainReason
        //        .OrderByDescending(x => x.Id)
        //        .Select(x => x.Code)
        //        .FirstOrDefaultAsync();
        //}
        public async Task<string?> GetLastCodeByComplaintTypeAsync(int complaintTypeId)
        {
            return await _context.ComplainReason
                .Where(x => x.ComplaintTypeId == complaintTypeId && x.IsDeleted == null)
                .OrderByDescending(x => x.Code)
                .Select(x => x.Code)
                .FirstOrDefaultAsync();
        }


        public async Task<(List<ComplainReason>, int TotalCount)> GetComplainReasonsDropdown(Dictionary<string, (string, string)> filters, int complaintypeid, int machineId)
        {

            //var query = _context.ComplainReason.Where(e => e.IsDeleted == null && e.ComplaintTypeId == complaintypeid)
            //    .OrderByDescending(e => e.CreatedOn)
            //    .AsNoTracking();
            //var data = await query.ToListAsync();
            //return (data, query.Count());

            // 1️⃣ Get DepartmentId from Item table using machineId
            var departmentId = await _context.Item
                .Where(i => i.Id == machineId)
                .Select(i => i.DepartmentId)
                .FirstOrDefaultAsync();

            // Safety check (optional but recommended)
            if (departmentId == 0)
                return (new List<ComplainReason>(), 0);

            // 2️⃣ Match DepartmentId with ComplainReason
            var query = _context.ComplainReason
                .Where(cr =>
                    cr.IsDeleted == null &&
                    cr.ComplaintTypeId == complaintypeid &&
                    cr.DepartmentId == departmentId)
                .OrderByDescending(cr => cr.CreatedOn)
                .AsNoTracking();

            var data = await query.ToListAsync();
            var totalCount = await query.CountAsync();

            return (data, totalCount);
        }

        // Excel Validation Code
        public async Task<int?> GetCompanyIdByNameAsync(string name)
        {
            return await _context.Company
                .Where(x => x.CompanyName.ToLower() == name.ToLower())
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetBranchIdByNameAsync(string name)
        {
            return await _context.Branch
                .Where(x => x.Name.ToLower() == name.ToLower())
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetDepartmentIdByNameAsync(string name)
        {
            return await _context.Department
                .Where(x => x.Name.ToLower() == name.ToLower())
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetComplaintTypeIdByNameAsync(string name)
        {
            return await _context.ComplaintType
                .Where(x => x.Name.ToLower() == name.ToLower())
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task AddRangeAsync(List<ComplainReason> entities)
        {
            await _context.ComplainReason.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsComplainReasonExistsAsync(int companyId,int branchId,int departmentId,int complaintTypeId,string description,decimal standardTimeHrs)
        {
            return await _context.ComplainReason.AnyAsync(x =>
                x.CompanyId == companyId &&
                x.BranchId == branchId &&
                x.DepartmentId == departmentId &&
                x.ComplaintTypeId == complaintTypeId &&
                x.Desription == description &&
                x.StandardTimeHrs == standardTimeHrs &&
                x.IsDeleted == null
            );
        }

    }
}
