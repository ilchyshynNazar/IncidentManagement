using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Domain.Entities;

public class AccountContact
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public Account Account { get; set; }

    public int ContactId { get; set; }
    public Contact Contact { get; set; }
}
