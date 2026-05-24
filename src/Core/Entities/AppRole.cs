namespace PruebaTecnica.Core.Entities;

using System;
using Microsoft.AspNetCore.Identity;

public class AppRole : IdentityRole<int>
{
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
