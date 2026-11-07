using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Commons.Templates;

public class EmailVerificationTemplate
{
    public static string Build(string code, int expirationMinutes)
    {
        return $"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
            <title>Verify Your Email</title>
        </head>
        <body style="margin:0; padding:0; background-color:#f4f4f4;
                     font-family:Arial,sans-serif;">

            <div style="max-width:600px; margin:40px auto; padding:30px;
                        background-color:#ffffff; border-radius:10px;">

                <h1 style="text-align:center; color:#222222;">
                    Store
                </h1>

                <h2 style="color:#333333;">
                    Welcome to Store!
                </h2>

                <p style="color:#555555; font-size:15px;">
                    Thank you for creating an account.
                    Please use the verification code below to verify your email.
                </p>

                <div style="margin:30px 0; padding:20px;
                            background-color:#f1f5f9; text-align:center;
                            border-radius:8px;">

                    <span style="font-size:32px; font-weight:bold;
                                 letter-spacing:8px; color:#2563eb;">
                        {code}
                    </span>

                </div>

                <p style="color:#555555; text-align:center;">
                    This code expires in
                    <strong>{expirationMinutes} minutes</strong>.
                </p>

                <hr style="border:none; border-top:1px solid #eeeeee;
                           margin:30px 0;">

                <p style="color:#777777; font-size:13px;">
                    If you did not create this account, please ignore this email.
                    Do not share this verification code with anyone.
                </p>

                <p style="color:#999999; font-size:12px; text-align:center;">
                    © Store. All rights reserved.
                </p>

            </div>

        </body>
        </html>
        """;
    }
}
