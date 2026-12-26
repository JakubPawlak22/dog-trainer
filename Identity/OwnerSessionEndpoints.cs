using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DogTrainer.Identity;

internal static class OwnerSessionEndpoints
{
    public static void MapOwnerSessionEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/login", SignInAsync).AllowAnonymous();
        endpoints.MapPost("/logout", SignOutAsync).RequireAuthorization();
    }

    private static async Task<IResult> SignInAsync(
        [FromForm] string? userName,
        [FromForm] string? password,
        SignInManager<IdentityUser> signInManager)
    {
        if (string.IsNullOrWhiteSpace(userName) || userName.Length > 256 || string.IsNullOrEmpty(password))
        {
            return Results.LocalRedirect("/login?failed=true");
        }

        var result = await signInManager.PasswordSignInAsync(
            userName.Trim(), password, isPersistent: false, lockoutOnFailure: true);

        return Results.LocalRedirect(result.Succeeded ? "/account" : "/login?failed=true");
    }

    private static async Task<IResult> SignOutAsync(
        IFormCollection form,
        SignInManager<IdentityUser> signInManager)
    {
        // Form binding requires an antiforgery token, even with no user input.
        await signInManager.SignOutAsync();
        return Results.LocalRedirect("/login");
    }
}
