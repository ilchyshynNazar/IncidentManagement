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

public class AccountRepository : BaseRepository<Account>, IAccountRepository
{
    public AccountRepository(AppDbContext context) : base(context) { }

    public async Task<Account?> GetWithContactsAsync(string accountName)
    {
        return await _dbSet
            .Include(a => a.AccountContacts)
                .ThenInclude(ac => ac.Contact)
            .FirstOrDefaultAsync(a => a.Name == accountName);
    }
    public async Task<bool> IsExistsAsync(string accountName)
    {
        return await ExistsAsync(a => a.Name == accountName);
    }
}
