using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Infrastructure.Data
{
    public class ChatDbContextFactory : IDesignTimeDbContextFactory<ChatDbContext>
    {
        public ChatDbContext CreateDbContext(string[] args)
        {
            // بنحدد مسار مشروع الـ WebAPI علشان نقرأ منه appsettings.json
            //var basePath = Path.Combine(Directory.GetCurrentDirectory(), "../ChatingApp.WebAPI");

            //var configuration = new ConfigurationBuilder()
            //    .SetBasePath(basePath)
            //    .AddJsonFile("appsettings.json", optional: false)
            //    .Build();

            var optionsBuilder = new DbContextOptionsBuilder<ChatDbContext>();
            optionsBuilder.UseSqlServer("Server=.;Database=ChatAppDb;Trusted_Connection=true;Encrypt=false");

            return new ChatDbContext(optionsBuilder.Options);
        }
    }


}
