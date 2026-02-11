using System;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IncidentManagement.Contracts.Requests;

namespace IncidentManagement.Application.DTOs.Requests;

public class CreateIncidentRequest : AccountContactRequestBase
{
    public string IncidentDescription { get; set; }
}

public class CreateIncidentRequestValidator
    : AccountContactBaseValidator<CreateIncidentRequest>
{
    public CreateIncidentRequestValidator()
    {
        RuleFor(x => x.IncidentDescription)
            .NotEmpty()
            .MaximumLength(1000);
    }
}