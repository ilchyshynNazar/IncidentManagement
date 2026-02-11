using IncidentManagement.Contracts.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Application.Abstractions;

public interface IAccountService
{
    Task CreateAccountAsync(CreateAccountRequest request);
}
