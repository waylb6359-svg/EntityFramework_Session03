using Microsoft.EntityFrameworkCore;

namespace EntityFramework_Session03;

public class DbInitializer
{
    public static void DataSeed(AppDbContext context)
    {
        context.Database.Migrate();
    }
}