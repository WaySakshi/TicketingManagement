using System.ComponentModel.DataAnnotations.Schema;

namespace TicketingData.EntityModel
{
    public class Item
    {
        public int Id { get; set; }
        public DateTime? IsDeleted { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? BarCode { get; set; }
        public string? SkuCode { get; set; }
        public string? SapCode { get; set; }
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public int? BrandId { get; set; }
        public int? SizeId { get; set; }
        public int? QualityId { get; set; }
        public int? ColorId { get; set; }
        public int? ItemTypeId { get; set; }
        public int? DepartmentId { get; set; }
        public int? ItemOrder { get; set; }
        public string? ServiceType { get; set; }
        public string? StockAudit { get; set; }
        public decimal? Mrp { get; set; }
        public decimal? Sellprice { get; set; }
        public decimal? Costprice { get; set; }
        public decimal? STDPrice { get; set; }
        public decimal? PCPrice { get; set; }
        public decimal? Offer { get; set; }
        public int? Reorderlevel { get; set; }
        public string? HsnCode { get; set; }
        public int? MaxQty { get; set; }
        public int? MinQty { get; set; }
        public int? BoxQty { get; set; }
        public int? MouId { get; set; }
        public int? SubMouId { get; set; }
        public int? DocumentId { get; set; }
        public string? Type { get; set; }
        public int? IsUnique { get; set; }
        public decimal? POQty { get; set; }
        public decimal? SOQty { get; set; }
        public decimal? ChallanQty { get; set; }
        public int CompanyId { get; set; }
        public int BranchId { get; set; }
        public bool IsActive { get; set; }
        public virtual ICollection<ItemAdditionalFields> ItemAdditionalFieldsList { get; set; }
        public virtual ICollection<Item_TaxCategory> Item_TaxCategoryList { get; set; }
        public virtual ICollection<Item_GSTSlab> Item_GSTSlabList { get; set; }
        public virtual ICollection<Item_BreakDown> Item_BreakDownList { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        [NotMapped]
        public string? CategoryName { get; set; }
        [NotMapped]
        public string? SubCategoryName { get; set; }
        [NotMapped]
        public string? BrandName { get; set; }
        [NotMapped]
        public string? ColorName { get; set; }
        [NotMapped]
        public string? SizeName { get; set; }
        [NotMapped]
        public string? QualityName { get; set; }
        [NotMapped]
        public string? DepartmentName { get; set; }
        public Category Category { get; set; }
        public SubCategory SubCategory { get; set; }
        public Brand Brand { get; set; }
        public Color Color { get; set; }
        public Size Size { get; set; }
        public Quality Quality { get; set; }
        public Department Department { get; set; }


    }
}