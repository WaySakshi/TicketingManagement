using AutoMapper;
using TicketingData.ComplainReasonRepository;
using TicketingData.ComplaintTypeRepository;
using TicketingData.EntityModel.ComplainReason;
using TicketingModel.ComplainReason;

namespace TicketingBusiness.ComplainReasonService
{
    public class ComplainReasonService : IComplainReasonService
    {
        private readonly IComplainReasonRepository _complainReasonRepository;
        private readonly IComplaintTypeRepository _conplaintTypeRepository;
        private readonly IMapper _mapper;

        public ComplainReasonService(
            IComplainReasonRepository complainReasonRepository,
            IComplaintTypeRepository complaintTypeRepository,
            IMapper mapper)
        {
            _complainReasonRepository = complainReasonRepository;
            _conplaintTypeRepository = complaintTypeRepository;
            _mapper = mapper;
        }

        public async Task<(List<ComplainReasonViewModel>, int TotalCount)> GetAllAsync(
            Dictionary<string, (string, string)> filters)
        {
            var (data, totalCount) = await _complainReasonRepository.GetAllAsync(filters);

            var result = _mapper.Map<List<ComplainReasonViewModel>>(data);

            return (result, totalCount);
        }

        public async Task<ComplainReason?> GetByIdAsync(int id)
        {
            return await _complainReasonRepository.GetByIdAsync(id);
        }

        public async Task<ComplainReason?> GetByCodeAsync(string code)
        {
            return await _complainReasonRepository.GetByCodeAsync(code);
        }

        public async Task AddAsync(ComplainReason complainReason)
        {
            await _complainReasonRepository.AddAsync(complainReason);
        }

        public async Task UpdateAsync(ComplainReason complainReason)
        {
            await _complainReasonRepository.UpdateAsync(complainReason);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _complainReasonRepository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(string code, int id)
        {
            return await _complainReasonRepository.ExistsAsync(code, id);
        }

        //// Generate ComplainReason Code
        //public async Task<string> GenerateCodeAsync()
        //{
        //    var lastCode = await _complainReasonRepository.GetLastCodeAsync();

        //    if (string.IsNullOrEmpty(lastCode))
        //        return "R001";

        //    int number = int.Parse(lastCode.Substring(1)); // Remove 'R'
        //    number++;

        //    return $"R{number:D3}";
        //}

        // Generate Complain Reason Code 

        public async Task<string> GenerateComplainReasonCodeAsync(int complaintTypeId)
        {
            // Get complaint type
            var complaintType = await _conplaintTypeRepository.GetByIdAsync(complaintTypeId);

            if (complaintType == null || string.IsNullOrEmpty(complaintType.Name))
                throw new Exception("Invalid Complaint Type");

            string firstChar = complaintType.Name.Substring(0, 1).ToUpper();
            string prefix = $"BR{firstChar}";

            var lastCode = await _complainReasonRepository
                                .GetLastCodeByComplaintTypeAsync(complaintTypeId);

            int nextNumber = 1;

            if (!string.IsNullOrEmpty(lastCode))
            {
                nextNumber = int.Parse(lastCode.Substring(3)) + 1;
            }

            return $"{prefix}{nextNumber:D3}";
        }
        public async Task<(List<ComplainReasonViewModel>, int TotalCount)> GetComplainReasonsDropdown(Dictionary<string, (string, string)> filters, int complaintypeid, int machineId)
        {
            var (data, totalCount) = await _complainReasonRepository.GetComplainReasonsDropdown(filters, complaintypeid, machineId);
            var result = _mapper.Map<List<ComplainReasonViewModel>>(data);
            return (result, totalCount);
        }

        // Excel Upload Code

        public async Task UploadExcelAsync(List<ComplainReasonExcelVM> data, int userId, string companyName)
        {
            var list = new List<ComplainReason>();           
            var companyId = await _complainReasonRepository.GetCompanyIdByNameAsync(companyName);

            int rowNumber = 1;

            // Cache for code counters per ComplaintType
            Dictionary<int, int> codeCounters = new Dictionary<int, int>();

            foreach (var row in data)
            {
                rowNumber++;
                var branchId = await _complainReasonRepository.GetBranchIdByNameAsync(row.BranchName);
                var departmentId = await _complainReasonRepository.GetDepartmentIdByNameAsync(row.DepartmentName);
                var complaintTypeId = await _complainReasonRepository.GetComplaintTypeIdByNameAsync(row.ComplaintTypeName);

                if (companyId == null || branchId == null || departmentId == null)
                    continue;

                //  DB DUPLICATE CHECK 
                bool exists = await _complainReasonRepository.IsComplainReasonExistsAsync(
                    companyId.Value,
                    branchId.Value,
                    departmentId.Value,
                    complaintTypeId.Value,
                    row.Description,
                    row.StandardTimeHrs
                );

                if (exists)
                {
                    throw new Exception(
                        $"Record already exists in database (Excel Row {rowNumber})."
                    );
                }

                // Initialize counter for this ComplaintType (once)
                if (!codeCounters.ContainsKey(complaintTypeId.Value))
                {
                    var lastCode = await _complainReasonRepository
                        .GetLastCodeByComplaintTypeAsync(complaintTypeId.Value);

                    int lastNumber = 0;

                    if (!string.IsNullOrEmpty(lastCode))
                    {
                        lastNumber = int.Parse(lastCode.Substring(3)); // BR{X}###
                    }

                    codeCounters[complaintTypeId.Value] = lastNumber;
                }

                // Increment for this row
                codeCounters[complaintTypeId.Value]++;
                int nextNumber = codeCounters[complaintTypeId.Value];

                string prefix = $"BR{row.ComplaintTypeName.Substring(0, 1).ToUpper()}";
                string code = $"{prefix}{nextNumber:D3}";

                list.Add(new ComplainReason
                {
                    CompanyId = companyId,
                    BranchId = branchId,
                    DepartmentId = departmentId,
                    ComplaintTypeId = complaintTypeId,
                    Desription = row.Description,
                    StandardTimeHrs = row.StandardTimeHrs,
                    IsActive = true,
                    CreatedBy = userId,
                    CreatedOn = DateTime.Now,
                    Code = code
                });
            }

            await _complainReasonRepository.AddRangeAsync(list);
        }

    }
}
