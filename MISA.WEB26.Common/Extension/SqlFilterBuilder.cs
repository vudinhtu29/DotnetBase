using System.Text;
using Dapper;
using MISA.WEB26.Common.Extension;
using MISA.WEB26.Common.Model;

namespace MISA.WEB26.Common.QueryBuilder
{
    public static class SqlFilterBuilder
    {
        public static string BuildWhereClause<T>(FilterPagingRequest request, ref DynamicParameters parameters)
        {
            var type = typeof(T);
            var sqlWhere = new StringBuilder(" WHERE 1 = 1 ");
            int paramIndex = 0;

            // SearchTerm tìm trên toàn bộ cột string
            var stringColumns = type.GetStringColumns();
            if (!string.IsNullOrWhiteSpace(request.SearchTerm) && stringColumns.Any())
            {
                sqlWhere.Append(" AND (");
                for (int i = 0; i < stringColumns.Count; i++)
                {
                    var paramName = $"@SearchTerm_{i}";
                    sqlWhere.Append($"`{stringColumns[i]}` LIKE {paramName}");
                    if (i < stringColumns.Count - 1)
                    {
                        sqlWhere.Append(" OR ");
                    }
                    parameters.Add(paramName, $"%{request.SearchTerm.Trim()}%");
                }
                sqlWhere.Append(")");
            }
            // Filters theo từng cột
            if (request.Filters != null && request.Filters.Any())
            {
                foreach (var filter in request.Filters)
                {
                    if (string.IsNullOrWhiteSpace(filter.Property) || string.IsNullOrWhiteSpace(filter.Operator))
                        continue;

                    var prop = type.GetMappedProperty(filter.Property);
                    if (prop == null)
                        continue; 

                    var propertyName = prop.Name;
                    var propertyType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                    var op = NormalizeOperator(filter.Operator);

                    AppendFilterCondition(
                        sqlWhere,
                        parameters,
                        propertyName,
                        propertyType,
                        op,
                        filter.Value,
                        filter.ValueTo,
                        ref paramIndex);
                }
            }

            return sqlWhere.ToString();
        }

        public static string BuildOrderByClause<T>(FilterPagingRequest request)
        {
            var type = typeof(T);

            if (string.IsNullOrWhiteSpace(request.SortBy))
                return string.Empty;

            var prop = type.GetMappedProperty(request.SortBy);
            if (prop == null)
                return string.Empty;

            var direction = string.Equals(request.SortDirection, "DESC", StringComparison.OrdinalIgnoreCase)
                ? "DESC"
                : "ASC";

            return $" ORDER BY `{prop.Name}` {direction} ";
        }

        public static string BuildPagingClause(FilterPagingRequest request, ref DynamicParameters parameters)
        {
            if (request.Limit <= 0) request.Limit = 20;
            if (request.Offset < 0) request.Offset = 0;

            parameters.Add("@Limit", request.Limit);
            parameters.Add("@Offset", request.Offset);

            return " LIMIT @Offset, @Limit ";
        }

        private static void AppendFilterCondition(StringBuilder sqlWhere, DynamicParameters parameters, string propertyName, Type propertyType, string op, object? value, object? valueTo, ref int paramIndex)
        {
            string paramName = $"@p_{propertyName}_{paramIndex}";
            string paramNameTo = $"@p_{propertyName}_{paramIndex}_to";
            // string
            if (propertyType == typeof(string))
            {
                BuildStringCondition(sqlWhere, parameters, propertyName, op, value, paramName);
                paramIndex++;
                return;
            }
            // bool
            if (propertyType == typeof(bool))
            {
                var converted = propertyType.ConvertToPropertyType(value);
                sqlWhere.Append($" AND `{propertyName}` {MapBasicOperator(op)} {paramName} ");
                parameters.Add(paramName, converted);
                paramIndex++;
                return;
            }
            // date
            if (propertyType == typeof(DateTime))
            {
                if (op == "between")
                {
                    var fromValue = propertyType.ConvertToPropertyType(value);
                    var toValue = propertyType.ConvertToPropertyType(valueTo);

                    sqlWhere.Append($" AND `{propertyName}` BETWEEN {paramName} AND {paramNameTo} ");
                    parameters.Add(paramName, fromValue);
                    parameters.Add(paramNameTo, toValue);
                }
                else if (op == "date_equals")
                {
                    sqlWhere.Append($" AND DATE(`{propertyName}`) = DATE({paramName}) ");
                    parameters.Add(paramName, propertyType.ConvertToPropertyType(value));
                }
                else
                {
                    sqlWhere.Append($" AND `{propertyName}` {MapBasicOperator(op)} {paramName} ");
                    parameters.Add(paramName, propertyType.ConvertToPropertyType(value));
                }
                paramIndex++;
                return;
            }
            // guid
            if (propertyType == typeof(Guid))
            {
                sqlWhere.Append($" AND `{propertyName}` {MapBasicOperator(op)} {paramName} ");
                parameters.Add(paramName, propertyType.ConvertToPropertyType(value));
                paramIndex++;
                return;
            }
            // số: int, long, decimal, double, float
            if (IsNumericType(propertyType))
            {
                if (op == "between")
                {
                    sqlWhere.Append($" AND `{propertyName}` BETWEEN {paramName} AND {paramNameTo} ");
                    parameters.Add(paramName, propertyType.ConvertToPropertyType(value));
                    parameters.Add(paramNameTo, propertyType.ConvertToPropertyType(valueTo));
                }
                else
                {
                    sqlWhere.Append($" AND `{propertyName}` {MapBasicOperator(op)} {paramName} ");
                    parameters.Add(paramName, propertyType.ConvertToPropertyType(value));
                }
                paramIndex++;
                return;
            }
            sqlWhere.Append($" AND `{propertyName}` {MapBasicOperator(op)} {paramName} ");
            parameters.Add(paramName, value);
            paramIndex++;
        }

        private static void BuildStringCondition(
            StringBuilder sqlWhere,
            DynamicParameters parameters,
            string propertyName,
            string op,
            object? value,
            string paramName)
        {
            var stringValue = value?.ToString() ?? string.Empty;

            switch (op)
            {
                case "contains":
                    sqlWhere.Append($" AND `{propertyName}` LIKE {paramName} ");
                    parameters.Add(paramName, $"%{stringValue}%");
                    break;

                case "not_contains":
                    sqlWhere.Append($" AND `{propertyName}` NOT LIKE {paramName} ");
                    parameters.Add(paramName, $"%{stringValue}%");
                    break;

                case "starts_with":
                    sqlWhere.Append($" AND `{propertyName}` LIKE {paramName} ");
                    parameters.Add(paramName, $"{stringValue}%");
                    break;

                case "ends_with":
                    sqlWhere.Append($" AND `{propertyName}` LIKE {paramName} ");
                    parameters.Add(paramName, $"%{stringValue}");
                    break;

                case "equals":
                case "=":
                    sqlWhere.Append($" AND `{propertyName}` = {paramName} ");
                    parameters.Add(paramName, stringValue);
                    break;

                case "not_equals":
                case "!=":
                case "<>":
                    sqlWhere.Append($" AND `{propertyName}` <> {paramName} ");
                    parameters.Add(paramName, stringValue);
                    break;

                case "is_null":
                    sqlWhere.Append($" AND `{propertyName}` IS NULL ");
                    break;

                case "is_not_null":
                    sqlWhere.Append($" AND `{propertyName}` IS NOT NULL ");
                    break;

                case "is_null_or_empty":
                    sqlWhere.Append($" AND (`{propertyName}` IS NULL OR `{propertyName}` = '') ");
                    break;

                case "is_not_null_or_empty":
                    sqlWhere.Append($" AND (`{propertyName}` IS NOT NULL AND `{propertyName}` <> '') ");
                    break;
                default:
                    throw new Exception($"Operator '{op}' không hỗ trợ cho string.");
            }
        }
        private static string NormalizeOperator(string op)
        {
            return op?.Trim().ToLower() ?? string.Empty;
        }
        private static string MapBasicOperator(string op)
        {
            return op switch
            {
                "=" or "equals" => "=",
                "!=" or "<>" or "not_equals" => "<>",
                ">" => ">",
                ">=" => ">=",
                "<" => "<",
                "<=" => "<=",
                _ => throw new Exception($"Operator '{op}' không hợp lệ.")
            };
        }
        private static bool IsNumericType(Type type)
        {
            return type == typeof(int)|| type == typeof(long) || type == typeof(decimal) || type == typeof(double)
                || type == typeof(float) || type == typeof(byte);

        }
    }
}