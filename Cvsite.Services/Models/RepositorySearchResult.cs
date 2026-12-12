using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cvsite.Services.Models
{
    public class RepositorySearchResult
    {
        public string Name { get; set; } = string.Empty;

        public string Owner { get; set; } = string.Empty;

        public string? Language { get; set; }

        public string? Description { get; set; }

        public int Stars { get; set; }

        public string RepositoryUrl { get; set; } = string.Empty;
    }
}
