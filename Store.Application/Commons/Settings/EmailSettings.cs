using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Commons.Settings;
public sealed class EmailSettings
{
    public const string SectionName = "Email";

    public string FromEmail { get; set; } = null!;
    public string FromName { get; set; } = "Store";

    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;

    public string? Username { get; set; }
    public string? Password { get; set; }
}
