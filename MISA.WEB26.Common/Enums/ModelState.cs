using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.WEB26.Common.Enums
{
    /// <summary>
    /// Enum quản lý trạng thái của model
    /// </summary>
    public enum ModelState : int
    {
        /// <summary>
        /// không làm gì
        /// </summary>
        None = 0,
        /// <summary>
        /// 
        /// Thêm mới
        /// </summary>
        Insert = 1,
        /// <summary>
        /// Cập nhật
        /// </summary>
        Update = 2,
        /// <summary>
        /// Xoá
        /// </summary>
        Delete = 3,
    }
}
