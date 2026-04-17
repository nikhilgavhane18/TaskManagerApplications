using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.General;
using TaskManagerApplications.Models;

namespace TaskManagerApplications.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options)
        {

        }
        public DbSet<Category> categories { get; set; }
        public DbSet<Tasks> tasks { get; set; }

    }
}
