using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Under_Inspection.Data;

public sealed class InspectionContextFactory : IDesignTimeDbContextFactory<InspectionContext>
{
    public InspectionContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<InspectionContext>();
        builder.UseSqlite("Data Source=under_inspection.db;Foreign Keys=True");

        return new InspectionContext(builder.Options);
    }
}
