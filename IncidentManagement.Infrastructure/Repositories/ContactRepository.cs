using IncidentManagement.Domain.Entities;
using IncidentManagement.Infrastructure.Persistence;
using IncidentManagement.Infrastructure.RepoContracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Infrastructure.Repositories;

public class ContactRepository : BaseRepository<Contact>, IContactRepository
{
    public ContactRepository(AppDbContext context) : base(context) { }

    public async Task<Contact?> GetByEmailWithAccountsAsync(string email)
    {
        return await _dbSet
            .Include(c => c.AccountContacts)
                .ThenInclude(ac => ac.Account)
            .FirstOrDefaultAsync(c => c.Email == email);
    }
}
