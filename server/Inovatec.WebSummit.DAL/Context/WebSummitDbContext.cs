
using Microsoft.EntityFrameworkCore;

namespace Inovatec.WebSummit.DAL.Context
{
    public partial class WebSummitDbContext : DbContext
    {
        public WebSummitDbContext(DbContextOptions<WebSummitDbContext> options)
        : base(options)
        {
        }
    }
}
