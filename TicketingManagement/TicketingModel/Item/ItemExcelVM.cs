namespace TicketingModel.Item
{
    public class ItemExcelVM
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string CategoryName { get; set; }
        public string BrandName { get; set; }
        public string ColorName { get; set; }
        public string SizeName { get; set; }
        public string SapCode { get; set; }
        public string SkuCode { get; set; }
        public string BarCode { get; set; }
        public string DepartmentName { get; set; }
        public string MOUName { get; set; }
        public int MouId { get; set; }
        public int IsUnique { get; set; }
        public string  BranchName { get; set; }
        public int  CompanyId { get; set; }
        public int RowNumber { get; set; }

        // CHILD
        public string BreakDownName { get; set; }
        public string? BreakDownDescription { get; set; }
    }
}
