using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cvsite.Services.Models
{
    public class PortfolioCacheEntry
    {
        public List<PortfolioRepository> Portfolio { get; set; } = new();

        public DateTimeOffset LastFetchedAt { get; set; }
    }
}
