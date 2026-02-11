using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Application.DTOs.Responses;

public class CreateIncidentResponse
{
    public string IncidentName { get; set; } 
    public string AccountName { get; set; } 
    public string? ContactEmail { get; set; } 
}

