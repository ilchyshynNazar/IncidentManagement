using AutoMapper;
using IncidentManagement.Application.Abstractions;
using IncidentManagement.Application.Errors;
using IncidentManagement.Contracts.Requests;
using IncidentManagement.Domain.Entities;
using IncidentManagement.Infrastructure.Persistence;
using IncidentManagement.Infrastructure.RepoContracts;
using IncidentManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidentManagement.Application;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepo;
    private readonly IContactRepository _contactRepo;
    private readonly IMapper _mapper;

    public AccountService(
        IAccountRepository accountRepo,
        IContactRepository contactRepo,
        IMapper mapper)
    {
        _accountRepo = accountRepo;
        _contactRepo = contactRepo;
        _mapper = mapper;
    }

    public async Task CreateAccountAsync(CreateAccountRequest request)
    {
        if (await _accountRepo.IsExistsAsync(request.AccountName))
        {
            throw new AppException($"Account '{request.AccountName}' already exists", AppErrorCode.AlreadyExists);
        }
            
        var contact = await _contactRepo
            .GetAsync(c => c.Email == request.ContactEmail);

        if (contact != null)
        {
            contact.FirstName = request.ContactFirstName;
            contact.LastName = request.ContactLastName;
            await _contactRepo.UpdateAsync(contact);
        }
        else
        {
            contact = _mapper.Map<Contact>(request);
            await _contactRepo.AddAsync(contact);
        }

        var account = new Account
        {
            Name = request.AccountName,
            AccountContacts = new List<AccountContact>
            {
                new AccountContact { ContactId = contact.Id }
            }
        };

        await _accountRepo.AddAsync(account);
    }
}


