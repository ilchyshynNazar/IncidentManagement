using IncidentManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Infrastructure.RepoContracts;

public interface IAccountRepository : IBaseRepository<Account>
{
    Task<Account?> GetWithContactsAsync(string accountName);
    Task<bool> IsExistsAsync(string accountName);
}
