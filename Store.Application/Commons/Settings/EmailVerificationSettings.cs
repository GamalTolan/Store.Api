using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Commons.Settings
{
    public class EmailVerificationSettings
    {
        public const string SectionName = "EmailVerification";

        public int CodeLength { get; set; } = 6;
        public int ExpirationMinutes { get; set; } = 15;
        public int MaxFailedAttempts { get; set; } = 5;
    }
}
