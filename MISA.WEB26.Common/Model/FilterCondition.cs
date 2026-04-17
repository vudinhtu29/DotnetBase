using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.WEB26.Common.Model
{
    public class FilterCondition
    {
        public string DataType { get; set; } // string, int, date, bool
        public string Operator { get; set; } // =, >, <, contains...
        public string Property { get; set; } // column name
        public object Value { get; set; }
        public object? ValueTo { get; set; }
    }
    public class FilterPagingRequest
    {
        public string? SearchTerm { get; set; }
        public List<FilterCondition>? Filters { get; set; }
        public int Limit { get; set; } = 20;
        public int Offset { get; set; } = 0;
        public string? SortBy { get; set; }
        public string? SortDirection { get; set; } = "ASC";
    }
}
