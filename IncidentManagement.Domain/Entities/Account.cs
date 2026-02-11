using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Domain.Entities;

public class Account
{
    public int Id { get; set; }                  
    public string Name { get; set; }

    public ICollection<AccountContact> AccountContacts { get; set; }
    public ICollection<Incident> Incidents { get; set; }
}
