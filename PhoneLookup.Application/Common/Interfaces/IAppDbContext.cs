using Microsoft.EntityFrameworkCore;
using PhoneLookup.Domain.Entities;

namespace PhoneLookup.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Country> Countries { get; }
    DbSet<CountryDetail> CountryDetails { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}