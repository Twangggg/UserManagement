using System;
using System.Collections.Generic;

namespace UserManagement.Domain.Entities;

public partial class AuditLog
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string? Action { get; set; }

    public string? Entity { get; set; }

    public string? EntityId { get; set; }

    public DateTime? CreatedAt { get; set; }
}
