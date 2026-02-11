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

public class IncidentRepository : BaseRepository<Incident>, IIncidentRepository
{
    public IncidentRepository(AppDbContext context) : base(context) { }

    public async Task<Incident?> GetWithAccountAndContactsAsync(string incidentName)
    {
        return await _dbSet
            .Include(i => i.Account)
                .ThenInclude(a => a.AccountContacts)
                    .ThenInclude(ac => ac.Contact)
            .FirstOrDefaultAsync(i => i.Name == incidentName);
    }
}
