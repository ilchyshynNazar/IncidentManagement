using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Domain.Entities;

public class Incident
{            
    public string Name { get; set; } 
    public string Description { get; set; } 

    public int AccountId { get; set; }
    public Account Account { get; set; }
}
