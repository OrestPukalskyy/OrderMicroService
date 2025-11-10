using Microsoft.EntityFrameworkCore;
using OrderMicroService.Data;

namespace OrderMicroService
{
    public class MigrationService
    {
        public static void RunMigration(IApplicationBuilder app) 
        {
        using var scope=app.ApplicationServices.CreateScope();
            scope.ServiceProvider.GetRequiredService<OrderDBContext>()!.Database.Migrate();
        }
    }
}
