using Microsoft.EntityFrameworkCore;

namespace Raskol.Launcher.Client.Data;

public sealed class LocalStateDbContext(DbContextOptions<LocalStateDbContext> options)
    : DbContext(options)
{
}
