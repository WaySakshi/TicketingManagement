using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using TicketingModel.AdditionalField;

namespace TicketingModel.Item
{
    public class ItemViewModel
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        [Required(ErrorMessage = "Please specify Machine name")]
        [RegularExpression(@"^(?!\s*$)(?=.*[a-zA-Z]).*$", ErrorMessage = "Only spaces are not allowed. Please enter valid characters.")]
        [MaxLength(50)]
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
        [Required(ErrorMessage = "Please specify department")]
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int? ItemOrder { get; set; }
        public string? ServiceType { get; set; }
        public string? StockAudit { get; set; }
        public decimal? Mrp { get; set; }
        public decimal? Sellprice { get; set; }
        public decimal? Costprice { get; set; }
        public decimal? STDPrice { get; set; } 
        public decimal? PCPrice { get; set; }
        [Range(0, 100, ErrorMessage = "Offer can be maximum 100")]
        public decimal? Offer { get; set; }
        public int? Reorderlevel { get; set; }
        public string? HsnCode { get; set; }
        public int? MaxQty { get; set; }
        public int? MinQty { get; set; }
        public int? BoxQty { get; set; }
        public int? MouId { get; set; }
        public int? SubMouId { get; set; }
        public int? DocumentId { get; set; }
        public IFormFile? ItemImage { get; set; }
        public string? ExistingImageUrl { get; set; }
        public string? Type { get; set; }
        public int? IsUnique { get; set; }
        public decimal? POQty { get; set; }
        public decimal? SOQty { get; set; }
        public decimal? ChallanQty { get; set; }
        public bool IsActive { get; set; }
        public List<AdditionalFieldViewModel>? AdditionalFieldsList { get; set; }
        public string? ItemAdditionalFieldsListJson { get; set; }
        public string? ItemTaxCategoryListJson { get; set; }
        public string? ItemGSTSlabListJson { get; set; }
        public string? ItemBreakDownListJson { get; set; }
        public List<ItemAdditionalFieldViewModel>? ItemAdditionalFieldsList { get; set; }
        public List<ItemTaxCategoryViewModel>? Item_TaxCategoryList { get; set; }
        public List<GSTSlabViewModel>? Item_GSTSlabList { get; set; }
        public List<BreakDownViewModel>? Item_BreakDownList { get; set; }
        [Required(ErrorMessage = "Please specify company")]
        public int? CompanyId { get; set; }
        [Required(ErrorMessage = "Please specify branch")]
        public int? BranchId { get; set; }
        public string? CategoryName { get; set; }
        public string? SubCategoryName { get; set; }
        public string? BrandName { get; set; }
        public string? ColorName { get; set; }
        public string? SizeName { get; set; }
        public string? QualityName { get; set; }
    }
}