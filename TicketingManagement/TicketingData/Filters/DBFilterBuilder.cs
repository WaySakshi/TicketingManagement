//using System.Data;
//using System.Linq.Expressions;

//namespace BarcodeData.Filters
//{
//    public static class QueryableExtensions
//    {
//        public static IQueryable<T> ApplyFilters<T>(
//         this IQueryable<T> query,
//    Dictionary<string, (string value, string @operator)> filters)
//        {
//            if (filters == null || !filters.Any())
//                return query;

//            var parameter = Expression.Parameter(typeof(T), "x");

//            foreach (var filter in filters)
//            {
//                string propertyName = filter.Key;
//                string value = filter.Value.value;
//                string op = filter.Value.@operator;

//                if (string.IsNullOrWhiteSpace(propertyName) || string.IsNullOrWhiteSpace(op))
//                    continue;

//                // Check if property exists
//                var propertyInfo = typeof(T).GetProperty(propertyName);
//                if (propertyInfo == null)
//                    continue; // skip if property does not exist

//                var property = Expression.Property(parameter, propertyInfo);

//                object typedValue;
//                try
//                {
//                    typedValue = Convert.ChangeType(value, Nullable.GetUnderlyingType(property.Type) ?? property.Type);
//                }
//                catch
//                {
//                    continue; // skip if cannot convert type
//                }

//                var constant = Expression.Constant(typedValue, property.Type);
//                Expression body;

//                switch (op.ToLower())
//                {
//                    case "=":
//                        body = Expression.Equal(property, constant);
//                        break;
//                    case "!=":
//                        body = Expression.NotEqual(property, constant);
//                        break;
//                    case ">":
//                        body = Expression.GreaterThan(property, constant);
//                        break;
//                    case ">=":
//                        body = Expression.GreaterThanOrEqual(property, constant);
//                        break;
//                    case "<":
//                        body = Expression.LessThan(property, constant);
//                        break;
//                    case "<=":
//                        body = Expression.LessThanOrEqual(property, constant);
//                        break;
//                    case "contains":
//                        body = Expression.Call(property, typeof(string).GetMethod("Contains", new[] { typeof(string) }), constant);
//                        break;
//                    case "startswith":
//                        body = Expression.Call(property, typeof(string).GetMethod("StartsWith", new[] { typeof(string) }), constant);
//                        break;
//                    case "endswith":
//                        body = Expression.Call(property, typeof(string).GetMethod("EndsWith", new[] { typeof(string) }), constant);
//                        break;
//                    default:
//                        continue; // skip unsupported operators
//                }

//                var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);
//                query = query.Where(lambda);
//            }

//            return query;
//        }

//        public static IQueryable<T> ApplyPaging<T>(
//            this IQueryable<T> query,
//            int page = 1,
//            int pageSize = 50)
//        {
//            if (page < 1) page = 1;
//            if (pageSize < 1) pageSize = 50;

//            int skip = (page - 1) * pageSize;
//            return query.Skip(skip).Take(pageSize);
//        }

//        public static (int page, int pageSize) ExtractPaging(this Dictionary<string, (string value, string op)> filters)
//        {
//            int page = 1;
//            int pageSize = 50;

//            if (filters.TryGetValue("page", out var p))
//            {
//                int.TryParse(p.value, out page);
//                filters.Remove("page");
//            }

//            if (filters.TryGetValue("pageSize", out var ps))
//            {
//                int.TryParse(ps.value, out pageSize);
//                filters.Remove("pageSize");
//            }

//            return (page, pageSize);
//        }

//    }
//}

using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace TicketingData.Filters
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> CreateLinqQueryWithApplyFilters<T>(IQueryable<T> query,Dictionary<string, (string value, string oprator)> filters, out int totalCount)
        {
            try
            {
                int pageNumber = 1;
                int pageSize = 100000;
                string logicOperator = "AND";

                if (filters != null && filters.Count > 0)
                {
                    // Extract pagination and logic operator
                    if (filters.TryGetValue("page", out var pNo))
                        int.TryParse(pNo.value, out pageNumber);

                    if (filters.TryGetValue("pageSize", out var pSize))
                        int.TryParse(pSize.value, out pageSize);

                    if (filters.TryGetValue("logicOperator", out var logicOp))
                        logicOperator = logicOp.value?.Trim().ToUpper() ?? "AND";

                    // Build predicate
                    var parameter = Expression.Parameter(typeof(T), "x");
                    Expression? searchPredicate = null;
                    Expression? strictPredicate = null;

                    foreach (var kv in filters.ToList())
                    {
                        if (kv.Value == default) continue;

                        var propName = kv.Key;
                        var rawValue = kv.Value.value;
                        var operatorType = kv.Value.oprator?.Trim().ToLower();

                        // Skip reserved keys
                        if (propName.Equals("page", StringComparison.OrdinalIgnoreCase) ||
                            propName.Equals("pageSize", StringComparison.OrdinalIgnoreCase) ||
                            propName.Equals("logicOperator", StringComparison.OrdinalIgnoreCase))
                            continue;

                        var propInfo = typeof(T).GetProperty(propName);
                        if (propInfo == null) continue;

                        var propertyExpr = Expression.Property(parameter, propInfo);
                        var targetType = Nullable.GetUnderlyingType(propInfo.PropertyType) ?? propInfo.PropertyType;

                        // Convert value to the correct type
                        object typedValue;
                        try
                        {
                            typedValue = Convert.ChangeType(rawValue, targetType);
                        }
                        catch
                        {
                            continue;
                        }

                        var constant = Expression.Constant(typedValue, propertyExpr.Type);
                        Expression predicate;

                        // Apply operator
                        switch (operatorType)
                        {
                            case "contains":
                                predicate = Expression.Call(
                                    propertyExpr,
                                    typeof(string).GetMethod("Contains", new[] { typeof(string) })!,
                                    Expression.Constant(rawValue)
                                );
                                break;

                            case "=":
                            case "equals":
                                predicate = Expression.Equal(propertyExpr, constant);
                                break;

                            case "!=":
                            case "notequals":
                                predicate = Expression.NotEqual(propertyExpr, constant);
                                break;

                            case ">":
                                predicate = Expression.GreaterThan(propertyExpr, constant);
                                break;

                            case "<":
                                predicate = Expression.LessThan(propertyExpr, constant);
                                break;

                            case ">=":
                                predicate = Expression.GreaterThanOrEqual(propertyExpr, constant);
                                break;

                            case "<=":
                                predicate = Expression.LessThanOrEqual(propertyExpr, constant);
                                break;

                            default:
                                predicate = Expression.Equal(propertyExpr, constant);
                                break;
                        }

                        // Combine conditions
                        if (logicOperator == "OR")
                        {
                            searchPredicate = searchPredicate == null
                                ? predicate
                                : Expression.OrElse(searchPredicate, predicate);
                        }
                        else // AND
                        {
                            strictPredicate = strictPredicate == null
                                ? predicate
                                : Expression.AndAlso(strictPredicate, predicate);
                        }
                    }

                    // Build final predicate
                    Expression? finalPredicate = null;

                    if (searchPredicate != null && strictPredicate != null)
                        finalPredicate = Expression.AndAlso(searchPredicate, strictPredicate);
                    else
                        finalPredicate = searchPredicate ?? strictPredicate;

                    // Apply filter
                    if (finalPredicate != null)
                    {
                        var lambda = Expression.Lambda<Func<T, bool>>(finalPredicate, parameter);
                        query = query.Where(lambda);
                    }
                }
                else
                {
                    // Default filter when no filters exist
                    var parameter = Expression.Parameter(typeof(T), "x");
                    var nameProp = typeof(T).GetProperty("Name");

                    if (nameProp != null)
                    {
                        var nameExpr = Expression.Property(parameter, nameProp);
                        var notNullCheck = Expression.NotEqual(nameExpr, Expression.Constant(null, typeof(string)));
                        var notEmptyCheck = Expression.NotEqual(nameExpr, Expression.Constant(string.Empty, typeof(string)));
                        var nameCondition = Expression.AndAlso(notNullCheck, notEmptyCheck);

                        var lambda = Expression.Lambda<Func<T, bool>>(nameCondition, parameter);
                        query = query.Where(lambda);
                    }
                }

                // Sorting
                string sortField = "Id";       // default
                string sortDir = "desc";       // default

                if (filters != null)
                {
                    if (filters.TryGetValue("sortField", out var sf) && !string.IsNullOrEmpty(sf.value))
                        sortField = sf.value;

                    if (filters.TryGetValue("sortDir", out var sd) && !string.IsNullOrEmpty(sd.value))
                        sortDir = sd.value;
                }

                // Dynamic property sort
                var sortParam = Expression.Parameter(typeof(T), "x");
                var sortProp = typeof(T).GetProperty(sortField);

                if (sortProp != null)
                {
                    var sortExpr = Expression.Lambda<Func<T, object>>(
                        Expression.Convert(Expression.Property(sortParam, sortProp), typeof(object)),
                        sortParam
                    );

                    query = sortDir == "asc"
                        ? query.OrderBy(sortExpr)
                        : query.OrderByDescending(sortExpr);
                }
                else
                {
                    // fallback
                    query = query.OrderByDescending(x => EF.Property<object>(x, "Id"));
                }

                // Count before paging
                totalCount = query.Count();

                // Apply paging
                if (filters != null && (filters.ContainsKey("page") || filters.ContainsKey("pageSize")))
                {
                    pageNumber = Math.Max(1, pageNumber);
                    pageSize = Math.Max(1, pageSize);

                    query = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
                }

                return query;
            }
            catch
            {
                throw;
            }
        }

        public static IQueryable<T> ApplyFilters<T>( IQueryable<T> query,Dictionary<string, (string value, string @operator)> filters)
        {
            if (filters == null || filters.Count == 0)
                return query;

            var parameter = Expression.Parameter(typeof(T), "x");

            foreach (var filter in filters)
            {
                string propertyName = filter.Key;
                string value = filter.Value.value;
                string op = filter.Value.@operator?.ToLower();

                if (string.IsNullOrWhiteSpace(propertyName) || string.IsNullOrWhiteSpace(op))
                    continue;

                // Skip paging keys
                if (propertyName == "page" || propertyName == "pageSize")
                    continue;

                // Check property existence
                var propertyInfo = typeof(T).GetProperty(propertyName);
                if (propertyInfo == null)
                    continue;

                var property = Expression.Property(parameter, propertyInfo);

                // Convert string value to correct type (including nullable<DateTime>, nullable<int>, etc.)
                object typedValue;
                try
                {
                    var targetType = Nullable.GetUnderlyingType(property.Type) ?? property.Type;

                    // Special date parsing fix
                    if (targetType == typeof(DateTime))
                    {
                        typedValue = DateTime.Parse(value);
                    }
                    else
                    {
                        typedValue = Convert.ChangeType(value, targetType);
                    }
                }
                catch
                {
                    continue; // Skip invalid values
                }

                var constant = Expression.Constant(typedValue, property.Type);

                Expression body = null;

                switch (op)
                {
                    case "=":
                        body = Expression.Equal(property, constant);
                        break;

                    case "!=":
                        body = Expression.NotEqual(property, constant);
                        break;

                    case ">":
                        body = Expression.GreaterThan(property, constant);
                        break;

                    case ">=":
                        body = Expression.GreaterThanOrEqual(property, constant);
                        break;

                    case "<":
                        body = Expression.LessThan(property, constant);
                        break;

                    case "<=":
                        body = Expression.LessThanOrEqual(property, constant);
                        break;

                    case "contains":
                        body = Expression.Call(property,
                            typeof(string).GetMethod("Contains", new[] { typeof(string) }),
                            constant);
                        break;

                    case "startswith":
                        body = Expression.Call(property,
                            typeof(string).GetMethod("StartsWith", new[] { typeof(string) }),
                            constant);
                        break;

                    case "endswith":
                        body = Expression.Call(property,
                            typeof(string).GetMethod("EndsWith", new[] { typeof(string) }),
                            constant);
                        break;

                    default:
                        continue; // skip unsupported operator
                }

                var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);
                query = query.Where(lambda);
            }

            return query;
        }

        // ---------------------------------------------------------
        //  APPLY PAGING
        // ---------------------------------------------------------
        public static IQueryable<T> ApplyPaging<T>(this IQueryable<T> query,int page = 1,int pageSize = 50)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 50;

            return query.Skip((page - 1) * pageSize).Take(pageSize);
        }

        // ---------------------------------------------------------
        //  EXTRACT PAGING FROM FILTER DICTIONARY
        // ---------------------------------------------------------
        public static (int page, int pageSize) ExtractPaging(this Dictionary<string, (string value, string op)> filters)
        {
            int page = 1;
            int pageSize = 50;

            if (filters.TryGetValue("page", out var p))
            {
                int.TryParse(p.value, out page);
                filters.Remove("page");
            }

            if (filters.TryGetValue("pageSize", out var ps))
            {
                int.TryParse(ps.value, out pageSize);
                filters.Remove("pageSize");
            }

            return (page, pageSize);
        }
    }
}
