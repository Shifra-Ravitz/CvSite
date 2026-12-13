using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cvsite.Services.Models;

namespace CvSite.Api.Decorators
{
    public class PortfolioCacheEntry
    {
        public List<PortfolioRepository> Portfolio { get; set; } = new();

        public DateTimeOffset LastFetchedAt { get; set; }
    }
}
