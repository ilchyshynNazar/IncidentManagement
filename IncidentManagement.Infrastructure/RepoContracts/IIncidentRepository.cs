using IncidentManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Infrastructure.RepoContracts;

public interface IIncidentRepository : IBaseRepository<Incident>
{
    Task<Incident?> GetWithAccountAndContactsAsync(string incidentName);
}


