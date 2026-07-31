using Bank_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Management_System.Data.Configurations
{
    public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.FullName).IsRequired().HasMaxLength(100);
            builder.Property(m => m.Email).IsRequired().HasMaxLength(100);
            builder.Property(m => m.PhoneNumber).HasMaxLength(20);

            builder.HasData(
                new Manager { Id = 1, FullName = "Khaled Mostafa", Email = "khaled.mostafa@nationalbank.com", PhoneNumber = "01011112222", HireDate = new DateTime(2015, 3, 10) },
                new Manager { Id = 2, FullName = "Rana Youssef", Email = "rana.youssef@nationalbank.com", PhoneNumber = "01022223333", HireDate = new DateTime(2017, 7, 22) }
            );
        }
    }

}
