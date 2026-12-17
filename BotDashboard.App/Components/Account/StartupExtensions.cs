using BotDashboard.App.Data;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BotDashboard.App.Components.Account;

public static class StartupExtensions
{
    public static void MapAccountServices(this IEndpointRouteBuilder app)
    {
        app
            .MapGet("/logout", async (HttpContext context, string returnUrl = "/") =>
            {
                await context.SignOutAsync(IdentityConstants.ApplicationScheme);
                context.Response.Redirect(returnUrl);
            })
            .RequireAuthorization();

        var passkeys = app.MapGroup("/account/passkey");

        // Registering a passkey happens from the signed-in Manage Passkeys page.
        passkeys.MapPost("/creation-options", async (
            HttpContext context,
            [FromServices] UserManager<BotHarborUser> userManager,
            [FromServices] SignInManager<BotHarborUser> signInManager,
            [FromServices] IAntiforgery antiforgery) =>
        {
            await antiforgery.ValidateRequestAsync(context);

            var user = await userManager.GetUserAsync(context.User);
            if (user is null)
            {
                return Results.NotFound();
            }

            var userId = await userManager.GetUserIdAsync(user);
            var userName = await userManager.GetUserNameAsync(user) ?? "Operator";
            var optionsJson = await signInManager.MakePasskeyCreationOptionsAsync(new()
            {
                Id = userId,
                Name = userName,
                DisplayName = userName
            });

            return TypedResults.Content(optionsJson, contentType: "application/json");
        }).RequireAuthorization();

        // Asserting a passkey happens before sign-in, so this one has to stay anonymous. It is
        // still antiforgery-validated, and the challenge it issues is bound to this browser.
        passkeys.MapPost("/request-options", async (
            HttpContext context,
            [FromServices] UserManager<BotHarborUser> userManager,
            [FromServices] SignInManager<BotHarborUser> signInManager,
            [FromServices] IAntiforgery antiforgery,
            [FromQuery] string username) =>
        {
            await antiforgery.ValidateRequestAsync(context);

            var user = string.IsNullOrEmpty(username) ? null : await userManager.FindByNameAsync(username);
            var optionsJson = await signInManager.MakePasskeyRequestOptionsAsync(user);

            return TypedResults.Content(optionsJson, contentType: "application/json");
        }).AllowAnonymous();
    }
}
