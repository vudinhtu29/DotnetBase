using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MISA.WEB26.Common.Enums;

namespace MISA.WEB26.Common.Base
{
    public class BaseEntity
    {
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }

        [NotMapped]
        public ModelState? State { get; set; }//không lưu về db để notmapped
    }
}
