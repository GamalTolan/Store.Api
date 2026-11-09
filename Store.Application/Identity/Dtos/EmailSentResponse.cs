using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Identity.Dtos;

public sealed record EmailSentResponse(
string Email,
bool VerificationCodeResent,
string Message);
