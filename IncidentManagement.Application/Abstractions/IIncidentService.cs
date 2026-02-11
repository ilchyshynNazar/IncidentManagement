using IncidentManagement.Application.DTOs.Requests;
using IncidentManagement.Application.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Application.Abstractions;

public interface IIncidentService
{
    Task<CreateIncidentResponse> CreateIncidentAsync(CreateIncidentRequest request);
}
