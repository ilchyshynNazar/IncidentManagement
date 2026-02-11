using IncidentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Infrastructure.Configuration;

internal class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
               .ValueGeneratedOnAdd(); 

        builder.Property(a => a.Name)
               .IsRequired()
               .HasMaxLength(200);

        builder.HasIndex(a => a.Name)
               .IsUnique();

        builder.HasMany(a => a.Incidents)
               .WithOne(i => i.Account)
               .HasForeignKey(i => i.AccountId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(a => a.AccountContacts)
               .WithOne(ac => ac.Account)
               .HasForeignKey(ac => ac.AccountId);
    }
}
