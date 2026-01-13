using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace UserManagement.Domain.Entities;

public partial class AspNetUser : IdentityUser
{
    public string RoleName { get; set; } = null!;
}
