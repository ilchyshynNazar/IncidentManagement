using IncidentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Infrastructure.Configuration;

internal class AccountContactConfiguration : IEntityTypeConfiguration<AccountContact>
{
    public void Configure(EntityTypeBuilder<AccountContact> builder)
    {
        builder.HasKey(ac => ac.Id);

        builder.HasOne(ac => ac.Account)
               .WithMany(a => a.AccountContacts)
               .HasForeignKey(ac => ac.AccountId);

        builder.HasOne(ac => ac.Contact)
               .WithMany(c => c.AccountContacts)
               .HasForeignKey(ac => ac.ContactId);
    }
}
