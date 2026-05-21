using Kendo.Mvc;
using Kendo.Mvc.UI;

namespace Barcode.Filters
{
    public static class FilterBuilder
    {
        public static List<IFilterDescriptor> FlattenFilters(IEnumerable<IFilterDescriptor> filters)
        {
            var result = new List<IFilterDescriptor>();

            foreach (var filter in filters)
            {
                if (filter is CompositeFilterDescriptor composite)
                {
                    result.AddRange(FlattenFilters(composite.FilterDescriptors));
                }
                else
                {
                    result.Add(filter);
                }
            }
            return result;
        }

        private static string GetLogicOperator(IList<IFilterDescriptor> filters)
        {
            foreach (var filter in filters)
            {
                if (filter is CompositeFilterDescriptor composite)
                {
                    return composite.LogicalOperator.ToString();
                }
            }
            return "AND";
        }

        public static Dictionary<string, (string, string)> PrepareFilters([DataSourceRequest] DataSourceRequest request)
        {
            // var itemMasterViews = _itemMasterDataStoreService.GetAllItem();
            Int32 pageSize = request.PageSize == 0 ? 20 : request.PageSize;
            Dictionary<string, (string value, string oprator)> filters = new Dictionary<string, (string value, string oprator)>();
            filters.Add("page", (request.Page.ToString(), ""));
            filters.Add("pageSize", (pageSize.ToString(), ""));
            
            // For Sorting
            if (request.Sorts != null && request.Sorts.Count > 0)
            {
                var sort = request.Sorts.First();
                filters.Add("sortField", (sort.Member, ""));
                filters.Add("sortDir", (sort.SortDirection == ListSortDirection.Ascending ? "asc" : "desc", ""));
            }

            if (request.Filters != null && request.Filters.Count > 0)
            {
                // Optional: Parse recursively
                string logicOperator = GetLogicOperator(request.Filters);
                filters.Add("logicOperator", (logicOperator, ""));

                var flatFilters = FlattenFilters(request.Filters);

                foreach (var filter in flatFilters)
                {
                    var descriptor = filter as FilterDescriptor;
                    if (descriptor != null)
                    {
                        string field = descriptor.Member;
                        string value = descriptor.Value?.ToString() ?? "";

                        string op = descriptor.Operator.ToString();

                        switch (op)
                        {
                            case "IsEqualTo": op = "="; break;
                            case "IsNotEqualTo": op = "!="; break;
                            case "IsGreaterThan": op = ">"; break;
                            case "IsGreaterThanOrEqualTo": op = ">="; break;
                            case "IsLessThan": op = "<"; break;
                            case "IsLessThanOrEqualTo": op = "<="; break;
                            case "StartsWith": op = "StartsWith"; break;
                            case "EndsWith": op = "EndsWith"; break;
                            case "Contains": op = "Contains"; break;
                            default: break;
                        }

                        //filters.Add(field, (value, op));
                        if (!filters.ContainsKey(field))
                            filters[field] = (value, op);
                        else
                            filters[field + "_2"] = (value, op);
                    }
                }

            }
            return filters;
        }

    }
}
