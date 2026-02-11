using AutoMapper;
using IncidentManagement.Contracts.Requests;
using IncidentManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Application.Mappings;

public class AccountProfile : Profile
{
    public AccountProfile()
    {
        CreateMap<CreateAccountRequest, Contact>()
            .ForMember(d => d.FirstName, o => o.MapFrom(s => s.ContactFirstName))
            .ForMember(d => d.LastName, o => o.MapFrom(s => s.ContactLastName))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.ContactEmail));
    }
}
