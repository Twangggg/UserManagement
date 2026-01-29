using System;
using System.Collections.Generic;

namespace UserManagement.Domain.Entities;

public partial class UserProfile
{
    public int UserId { get; set; }

    public string? FullName { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public virtual User User { get; set; } = null!;
}
