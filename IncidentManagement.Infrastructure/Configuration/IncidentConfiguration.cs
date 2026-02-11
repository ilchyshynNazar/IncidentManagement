using IncidentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Infrastructure.Configuration;

internal class IncidentConfiguration : IEntityTypeConfiguration<Incident>
{
    public void Configure(EntityTypeBuilder<Incident> builder)
    {
        builder.HasKey(i => i.Name);

        builder.Property(i => i.Name)
               .IsRequired()
               .HasMaxLength(100); 

        builder.Property(i => i.Description)
               .IsRequired()
               .HasMaxLength(1000);

        builder.HasOne(i => i.Account)
               .WithMany(a => a.Incidents)
               .HasForeignKey(i => i.AccountId)
               .IsRequired() 
               .OnDelete(DeleteBehavior.Cascade);
    }
}
