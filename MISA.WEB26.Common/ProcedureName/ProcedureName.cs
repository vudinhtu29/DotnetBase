using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.WEB26.Common.ProcedureName
{
    public static class ProcedureName
    {
        public static string GetAll = "Proc_{0}_GetAll";
        public static string GetByID = "Proc_{0}_GetById";
        public static string Insert = "Proc_{0}_Insert";
        public static string Update = "Proc_{0}_Update";
        public static string Delete = "Proc_{0}_Delete";
        public static string DeleteMultiple = "Proc_{0}_DeleteMultiple";
        public static string CheckDuplicate = "Proc_{0}_CheckDuplicate{1}";
        public static string SearchByEmployeeCode = "Proc_{0}_SearchBy{1}";
        public static string GetPaging = "Proc_{0}_GetPaging";
    }
}
