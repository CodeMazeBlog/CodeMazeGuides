using CompanyEmployees.Entities.DataTransferObjects;
using CompanyEmployees.Entities.Models;
using CompanyEmployees.JwtFeatures;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace CompanyEmployees.Tests;

// Holds the content of the ID token that the next login sends; null stands for an invalid token.
public class FakeGoogle
{
    public GoogleJsonWebSignature.Payload? Payload { get; set; }
}

// Everything is ours, only the question to Google is answered here.
public class FakeGoogleJwtHandler : JwtHandler
{
    private readonly FakeGoogle _google;

    public FakeGoogleJwtHandler(IConfiguration configuration, UserManager<User> userManager, FakeGoogle google)
        : base(configuration, userManager)
    {
        _google = google;
    }

    public override Task<GoogleJsonWebSignature.Payload?> VerifyGoogleToken(ExternalAuthDto externalAuth) =>
        Task.FromResult(_google.Payload);
}
