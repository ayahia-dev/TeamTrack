using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamTrack.Application.Users
{
    public class GetUsersQuery
    {
        public string? Name { get; set; }
        public DateTime? CreatedFrom { get; set; }
        public DateTime? CreatedTo { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public GetUsersQuery(string? name, DateTime? createdFrom, DateTime? createdTo, int page, int pageSize)
        {
            Name = name;
            CreatedFrom = createdFrom;
            CreatedTo = createdTo;
            Page = page;
            PageSize = pageSize;
        }
    }
}
