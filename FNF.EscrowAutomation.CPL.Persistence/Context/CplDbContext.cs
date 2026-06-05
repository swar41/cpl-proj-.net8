using Microsoft.EntityFrameworkCore;
using FNF.EscrowAutomation.CPL.Persistence.Entities;

namespace FNF.EscrowAutomation.CPL.Persistence.Context
{

    public class CplDbContext : DbContext
    {
        public CplDbContext(DbContextOptions<CplDbContext> options)
            : base(options)
        {
        }

        public DbSet<ValidationRecord> ValidationRecords { get; set; }

        //public DbSet<DataVerificationRecord> DataVerificationRecords { get; set; }
    }
}
