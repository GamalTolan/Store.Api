using Microsoft.Extensions.Options;
using Store.Application.Commons.Interfaces;
using Store.Application.Commons.Settings;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Store.Infrastructure.Identity.Email
{
    public class OtpGenerator(IOptions<EmailVerificationSettings> options) : IOtpGenerator
    {
        private readonly EmailVerificationSettings _settings = options.Value;
        public string GenerateOtp()
        {
            var length = _settings.CodeLength;

            if (length <= 0 || length > 9)
                throw new InvalidOperationException(
                    "OTP CodeLength must be between 1 and 9.");

            var maxValue = (int)Math.Pow(10, length);

            var code = RandomNumberGenerator.GetInt32(0, maxValue);

            return code.ToString($"D{length}");
        }
    }
}
