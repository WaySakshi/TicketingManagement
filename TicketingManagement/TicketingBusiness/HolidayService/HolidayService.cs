using Microsoft.AspNetCore.Http;
using System.Data.Entity;
using TicketingData.EntityModel.Holiday;
using TicketingData.HolidayRepository;
using TicketingModel.Holiday;

namespace TicketingBusiness.HolidayService
{
    public class HolidayService : IHolidayService
    {
        private readonly IHolidayRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HolidayService(IHolidayRepository repository,
                              IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IList<HolidaySchedulerViewModel>> GetAllForScheduler()
        {
            var context = _httpContextAccessor.HttpContext;

            var entities = await _repository.GetAllQueryable();

            var data = entities.Select(h => new HolidaySchedulerViewModel
            {
                Id = h.Id,
                Title = h.HolidayName,
                Start = DateTime.SpecifyKind(h.StartDate, DateTimeKind.Utc),
                End = DateTime.SpecifyKind(h.EndDate, DateTimeKind.Utc),
                Description = h.Category ?? h.Description,
                IsAllDay = h.IsAllDay,
                RecurrenceRule = h.RecurrenceRule,
                RecurrenceException = h.RecurrenceException,
                RecurrenceID = h.RecurrenceID,
                StartTimezone = h.StartTimezone,
                EndTimezone = h.EndTimezone,
                IsPaid = h.IsPaid,
                DepartmentIds = h.HolidayDepartments
                     .Select(d => d.DepartmentId)
                     .ToList()
            }).ToList();

            return data;
        }

        public async Task<HolidayMaster> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<HolidaySchedulerViewModel> CreateAsync(HolidaySchedulerViewModel model, int userId, string ip)
        {
            var entity = new HolidayMaster
            {
                HolidayName = model.Title,
                StartDate = model.Start,
                EndDate = model.End,
                Description = model.Description,
                RecurrenceRule = model.RecurrenceRule,
                RecurrenceException = model.RecurrenceException,
                IsAllDay = model.IsAllDay,

                CreatedBy = userId,
                CreatedOn = DateTime.Now,
                Workstation = ip
            };

            var result = await _repository.CreateAsync(entity);
            // ✅ Save Departments
            await _repository.SaveDepartmentsAsync(result.Id, model.DepartmentIds);

            return new HolidaySchedulerViewModel
            {
                Id = result.Id,
                Title = result.HolidayName,
                Start = result.StartDate,
                End = result.EndDate,
                Description = result.Description,
                IsAllDay = result.IsAllDay
            };
        }

        public async Task<HolidaySchedulerViewModel> UpdateAsync(HolidaySchedulerViewModel model, int userId, string ip)
        {
            var entity = await _repository.GetByIdAsync(model.Id);
            if (entity == null)
                throw new Exception("Holiday not found");

            entity.HolidayName = model.Title;
            entity.StartDate = model.Start;
            entity.EndDate = model.End;
            entity.Description = model.Description;
            entity.RecurrenceRule = model.RecurrenceRule;
            entity.RecurrenceException = model.RecurrenceException;

            entity.UpdatedBy = userId;
            entity.UpdatedOn = DateTime.Now;
            entity.Workstation = ip;

            var result = await _repository.UpdateAsync(entity);
            // ✅ Update Departments
            await _repository.SaveDepartmentsAsync(result.Id, model.DepartmentIds);

            return new HolidaySchedulerViewModel
            {
                Id = result.Id,
                Title = result.HolidayName,
                Start = result.StartDate,
                End = result.EndDate,
                Description = result.Description
            };
        }

        //public async Task<HolidaySchedulerViewModel> CreateAsync(
        //    HolidaySchedulerViewModel model, int userId, string ip)
        //{
        //    var entity = new HolidayMaster
        //    {
        //        HolidayName = model.Title,
        //        StartDate = model.Start,
        //        EndDate = model.End,
        //        Description = model.Description,
        //        RecurrenceRule = model.RecurrenceRule,
        //        RecurrenceException = model.RecurrenceException,
        //        IsAllDay = model.IsAllDay,
        //        IsPaid = model.IsPaid,
        //        CreatedBy = userId,
        //        CreatedOn = DateTime.Now,
        //        Workstation = ip
        //    };

        //    var result = await _repository.CreateAsync(entity);

        //     ✅ Departments save karo
        //    if (model.DepartmentIds != null && model.DepartmentIds.Any())
        //        await _repository.SaveDepartmentsAsync(result.Id, model.DepartmentIds);

        //    return new HolidaySchedulerViewModel
        //    {
        //        Id = result.Id,
        //        Title = result.HolidayName,
        //        Start = result.StartDate,
        //        End = result.EndDate,
        //        Description = result.Description,
        //        IsAllDay = result.IsAllDay,
        //        DepartmentIds = model.DepartmentIds
        //    };
        //}

        //public async Task<HolidaySchedulerViewModel> UpdateAsync(
        //    HolidaySchedulerViewModel model, int userId, string ip)
        //{
        //    var entity = await _repository.GetByIdAsync(model.Id);
        //    if (entity == null)
        //        throw new Exception("Holiday not found");

        //    entity.HolidayName = model.Title;
        //    entity.StartDate = model.Start;
        //    entity.EndDate = model.End;
        //    entity.Description = model.Description;
        //    entity.RecurrenceRule = model.RecurrenceRule;
        //    entity.RecurrenceException = model.RecurrenceException;
        //    entity.IsPaid = model.IsPaid;
        //    entity.UpdatedBy = userId;
        //    entity.UpdatedOn = DateTime.Now;
        //    entity.Workstation = ip;

        //    var result = await _repository.UpdateAsync(entity);

        //     ✅ Departments update karo(delete + re - insert)
        //    await _repository.SaveDepartmentsAsync(result.Id, model.DepartmentIds ?? new List<int>());

        //    return new HolidaySchedulerViewModel
        //    {
        //        Id = result.Id,
        //        Title = result.HolidayName,
        //        Start = result.StartDate,
        //        End = result.EndDate,
        //        Description = result.Description,
        //        DepartmentIds = model.DepartmentIds
        //    };
        //}

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<List<int>> GetDepartmentsByHolidayIdAsync(int holidayId)
        {
            var depts = await _repository.GetDepartmentsByHolidayIdAsync(holidayId);
            return depts.Select(x => x.DepartmentId).ToList();
        }
    }
}
