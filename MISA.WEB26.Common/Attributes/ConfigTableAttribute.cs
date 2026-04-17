using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.WEB26.Common.Attributes
{
    /// <summary>
    /// Cấu hình attribute để lấy tên bảng trong database
    /// </summary>
    public class ConfigTableAttribute : System.Attribute
    {
        /// <summary>
        /// Tên bảng trong database
        /// </summary>
        public string TableName { get; set; }
        
        public ConfigTableAttribute(string tableName)
        {
            this.TableName = tableName;
        }
    }
}
