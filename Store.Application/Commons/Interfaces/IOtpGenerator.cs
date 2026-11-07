using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Commons.Interfaces;

public interface IOtpGenerator
{
    string GenerateOtp();
}
