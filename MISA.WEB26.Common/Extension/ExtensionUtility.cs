using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MISA.WEB26.Common.Attributes;

namespace MISA.WEB26.Common.Extension
{
    /// <summary>
    /// thư viện extension để lấy ra thông tin của model như tên bảng, tên cột, kiểu dữ liệu của cột phục vụ cho việc xây dựng câu query động trong BL
    /// </summary>
    public static class ExtensionUtility
    {
        public static string GetTableNameOnly(this Type type)
        {
            string tableName = ((ConfigTableAttribute)type.GetCustomAttributes(typeof(ConfigTableAttribute), true)?.FirstOrDefault())?.TableName;
            return tableName;
        }
        public static string GetPrimaryKeyType(this Type type)
        {
            string primaryKeyName = string.Empty;
            PropertyInfo[] prop = type.GetProperties();
            if(prop != null)
            {
                var propertyInforKey = prop.SingleOrDefault(p => p.GetCustomAttribute(typeof(KeyAttribute),true) != null);
                if(propertyInforKey != null)
                {
                    primaryKeyName = propertyInforKey.Name;
                }
            }
            return primaryKeyName;
            
        }

        /// <summary>
        /// Hàm lấy ra thông tin toàn bộ cột không bao gồm NotMap của model
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static List<string> GetAllColumns(this Type type)
        {
            List<string> columns = new List<string>();
            PropertyInfo[] prop = type.GetProperties();
            if (prop != null)
            {
                var propertyInforKey = prop.SingleOrDefault(p => p.GetCustomAttribute(typeof(KeyAttribute), true) != null);
                columns = prop.Where(p => p.GetCustomAttribute(typeof(NotMappedAttribute), true) == null).Select(p => p.Name).ToList(); 
                
            }
            return columns;

        }
        public static object Get(this Dictionary<string, object> dict, string key)
        {
            if(dict.ContainsKey(key))
            {
                return dict[key];
            }
            else
            {
                return null;
            }
        }
        public static List<string> GetStringColumns(this Type type)
        {
            var props = type.GetProperties();
            if(props == null || props.Length == 0)
            {
                return new List<string>();
            }

            return props.Where(x => x.GetCustomAttribute(typeof(NotMappedAttribute), true) == null && x.PropertyType == typeof(string)).Select(x=> x.Name).ToList();
        }
        public static Dictionary<string,object> ToDictionary(this object objEntity)
        {
            if(objEntity == null)
            {
                return new Dictionary<string, object>();
            }
            else
            {
                return (Dictionary<string, object>)objEntity;
            }
        }
        public static object GetValue(this object objEntity,string propertyName)
        {
            if (objEntity != null && !string.IsNullOrEmpty(propertyName))
            {
                if (objEntity.GetType() == typeof(Dictionary<string, object>))
                {
                    return (objEntity as Dictionary<string, object>).GetValue(propertyName);
                }
                else
                {
                    PropertyInfo info = objEntity.GetType().GetProperty(propertyName);
                    if (info != null)
                    {
                        return info.GetValue(objEntity);
                    }
                    else
                    {
                        return objEntity.ToDictionary().Get(propertyName);
                    }
                }
            }
            return null;
        }
        public static PropertyInfo? GetMappedProperty(this Type type, string propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName)) return null;
            return type.GetProperties()
                .FirstOrDefault(p =>
                    p.GetCustomAttribute(typeof(NotMappedAttribute), true) == null &&
                    string.Equals(p.Name, propertyName, StringComparison.OrdinalIgnoreCase));
        }

        public static object? ConvertToPropertyType(this Type targetType, object? value)
        {
            if (value == null) return null;
            var actualType = Nullable.GetUnderlyingType(targetType) ?? targetType;
            var stringValue = value.ToString();
            if (string.IsNullOrWhiteSpace(stringValue))
                return null;
            if (actualType == typeof(string)) return stringValue;
            if (actualType == typeof(int)) return int.Parse(stringValue);
            if (actualType == typeof(long)) return long.Parse(stringValue);
            if (actualType == typeof(decimal)) return decimal.Parse(stringValue, CultureInfo.InvariantCulture);
            if (actualType == typeof(double)) return double.Parse(stringValue, CultureInfo.InvariantCulture);
            if (actualType == typeof(float)) return float.Parse(stringValue, CultureInfo.InvariantCulture);
            if (actualType == typeof(bool))
            {
                if (stringValue == "1") return true;
                if (stringValue == "0") return false;
                return bool.Parse(stringValue);
            }
            if (actualType == typeof(DateTime)) return DateTime.Parse(stringValue);
            if (actualType == typeof(Guid)) return Guid.Parse(stringValue);

            if (actualType.IsEnum) return Enum.Parse(actualType, stringValue, true);

            return Convert.ChangeType(value, actualType);
        }
    }
    
}
