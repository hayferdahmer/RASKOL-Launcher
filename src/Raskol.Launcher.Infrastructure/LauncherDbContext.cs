using Microsoft.EntityFrameworkCore;

namespace Raskol.Launcher.Infrastructure;

public sealed class LauncherDbContext(DbContextOptions<LauncherDbContext> options)
    : DbContext(options)
{
}
