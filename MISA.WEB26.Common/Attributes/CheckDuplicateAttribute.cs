using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.WEB26.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class CheckDuplicateAttribute : System.Attribute
    {
        public string ErrorMessage { get; set; }

        //... Các thuộc tính khác nếu cần
        public CheckDuplicateAttribute(string error) 
        {
            ErrorMessage = error;
        }
    }
}
