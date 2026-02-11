using AutoMapper;
using IncidentManagement.Application.DTOs.Requests;
using IncidentManagement.Application.DTOs.Responses;
using IncidentManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IncidentManagement.Application.Mappings;

public class IncidentProfile : Profile
{
    public IncidentProfile()
    {
        CreateMap<CreateIncidentRequest, Contact>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.ContactFirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.ContactLastName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.ContactEmail));

        CreateMap<Incident, CreateIncidentResponse>()
            .ForMember(dest => dest.IncidentName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.AccountName, opt => opt.MapFrom(src => src.Account.Name));
    }
}
