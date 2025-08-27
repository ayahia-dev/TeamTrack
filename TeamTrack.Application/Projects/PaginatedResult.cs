using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamTrack.Application.Projects
{
    public class PaginatedResult<T>
    {
        public List<T> Data { get; set; }
        public int TotalCount { get; set; }

        public PaginatedResult(List<T> data, int totalCount)
        {
            Data = data;
            TotalCount = totalCount;
        }
    }
}

