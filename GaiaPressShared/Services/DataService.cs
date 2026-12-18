// GaiaPressShared/Services/DataService.cs
using GaiaPressShared.Interfaces;

namespace GaiaPressShared.Services;

public class DataService
{
    private readonly IGaiaPressDbContext _context;

    public DataService(IGaiaPressDbContext context)
    {
        _context = context;
    }
}