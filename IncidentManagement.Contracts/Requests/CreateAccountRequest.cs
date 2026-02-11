using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Contracts.Requests;

public class CreateAccountRequest : AccountContactRequestBase
{
}

public class CreateAccountRequestValidator
    : AccountContactBaseValidator<CreateAccountRequest>
{
}
