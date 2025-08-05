using System;
using System.Collections.Generic;

namespace RSS.Models;

public partial class User
{
    public int UserId { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public DateTime? JoiningDate { get; set; }

    public DateTime? AccessKey { get; set; }

    public bool? IsValid { get; set; }
}
