using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MISA.WEB26.Common.Attributes;
using MISA.WEB26.Common.Base;

namespace MISA.WEB26.Common.Model
{
    [ConfigTable("employee")]//tên bảng trong database
    public class Employee : BaseEntity
    {
        [Key]
        public Guid EmployeeID { get; set; }
        [CheckDuplicateAttribute("Tên nhân viên đã bị trùng")]
        public string? EmployeeName { get; set; }
        [CheckDuplicateAttribute("Mã nhân viên đã bị trùng")]
        public string? EmployeeCode { get; set; }
        public int Gender { get; set; }
    }
}
