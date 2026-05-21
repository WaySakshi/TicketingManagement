using Microsoft.EntityFrameworkCore;
using TicketingData.Context;
using TicketingData.EntityModel.Holiday;

namespace TicketingData.HolidayRepository
{
    public class HolidayRepository : IHolidayRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public HolidayRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<HolidayMaster>> GetAllQueryable()
        {
            try
            {
                return await _dbContext.HolidayMaster
                   .Include(h => h.HolidayDepartments)
                    .OrderByDescending(h => h.StartDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while fetching all holidays.", ex);
            }
        }

        public async Task<HolidayMaster> GetByIdAsync(int id)
        {
            try
            {
                return await _dbContext.HolidayMaster.FindAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error occurred while fetching holiday with id {id}.", ex);
            }
        }

        public async Task<HolidayMaster> CreateAsync(HolidayMaster entity)
        {
            try
            {
                _dbContext.HolidayMaster.Add(entity);
                await _dbContext.SaveChangesAsync();
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Database error occurred while creating holiday.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error occurred while creating holiday.", ex);
            }
        }

        public async Task<HolidayMaster> UpdateAsync(HolidayMaster entity)
        {
            try
            {
                _dbContext.HolidayMaster.Update(entity);
                await _dbContext.SaveChangesAsync();
                return entity;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new Exception($"Concurrency conflict occurred while updating holiday with id {entity.Id}.", ex);
            }
            catch (DbUpdateException ex)
            {
                throw new Exception($"Database error occurred while updating holiday with id {entity.Id}.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error occurred while updating holiday with id {entity.Id}.", ex);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _dbContext.HolidayMaster.FindAsync(id);
                if (entity == null) return false;

                _dbContext.HolidayMaster.Remove(entity);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await _dbContext.HolidayMaster.AnyAsync(e => e.Id == id);
                if (!exists)
                    return false; // Already deleted, safe to ignore
                throw;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception($"Database error occurred while deleting holiday with id {id}.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error occurred while deleting holiday with id {id}.", ex);
            }
        }

        public async Task<List<HolidayDepartment>> GetDepartmentsByHolidayIdAsync(int holidayId)
        {
            return await _dbContext.HolidayDepartment
                .Where(x => x.HolidayId == holidayId)
                .ToListAsync();
        }

        public async Task SaveDepartmentsAsync(int holidayId, List<int> departmentIds)
        {
            var existing = _dbContext.HolidayDepartment
                .Where(x => x.HolidayId == holidayId);
            _dbContext.HolidayDepartment.RemoveRange(existing);

            if (departmentIds != null && departmentIds.Any())
            {
                var newEntries = departmentIds.Select(deptId => new HolidayDepartment
                {
                    HolidayId = holidayId,
                    DepartmentId = deptId
                });
                await _dbContext.HolidayDepartment.AddRangeAsync(newEntries);
            }

            await _dbContext.SaveChangesAsync();
        }
    }
}
