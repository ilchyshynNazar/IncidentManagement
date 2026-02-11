using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Contracts.Requests;

public abstract class AccountContactRequestBase
{
    public string AccountName { get; set; } 
    public string ContactFirstName { get; set; }
    public string ContactLastName { get; set; }
    public string ContactEmail { get; set; }
}

public abstract class AccountContactBaseValidator<T>
    : AbstractValidator<T>
    where T : AccountContactRequestBase
{
    protected AccountContactBaseValidator()
    {
        RuleFor(x => x.AccountName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.ContactFirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.ContactLastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.ContactEmail)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(150);
    }
}
