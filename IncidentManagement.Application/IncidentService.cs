using AutoMapper;
using IncidentManagement.Application.Abstractions;
using IncidentManagement.Application.DTOs.Requests;
using IncidentManagement.Application.DTOs.Responses;
using IncidentManagement.Application.Errors;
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

public class IncidentService : IIncidentService
{
    private readonly IAccountRepository _accountRepo;
    private readonly IContactRepository _contactRepo;
    private readonly IIncidentRepository _incidentRepo;
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public IncidentService(
        IAccountRepository accountRepo,
        IContactRepository contactRepo,
        IIncidentRepository incidentRepo,
        AppDbContext context,
        IMapper mapper)
    {
        _accountRepo = accountRepo;
        _contactRepo = contactRepo;
        _incidentRepo = incidentRepo;
        _context = context;
        _mapper = mapper;
    }

    public async Task<CreateIncidentResponse> CreateIncidentAsync(CreateIncidentRequest request)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();

        var account = await _accountRepo
            .GetAsync(a => a.Name == request.AccountName);

        if (account == null)
        {
            throw new AppException($"Account '{request.AccountName}' not found", AppErrorCode.NotFound);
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

        account.AccountContacts ??= new List<AccountContact>();

        if (!account.AccountContacts.Any(ac => ac.ContactId == contact.Id))
        {
            account.AccountContacts.Add(new AccountContact
            {
                AccountId = account.Id,
                ContactId = contact.Id
            });

            await _accountRepo.UpdateAsync(account);
        }

        var incident = new Incident
        {
            Name = $"INC-{Guid.NewGuid():N}",
            Description = request.IncidentDescription,
            AccountId = account.Id
        };

        await _incidentRepo.AddAsync(incident);

        await tx.CommitAsync();

        var response = _mapper.Map<CreateIncidentResponse>(incident);
        response.ContactEmail = contact.Email;

        return response;
    }
}



