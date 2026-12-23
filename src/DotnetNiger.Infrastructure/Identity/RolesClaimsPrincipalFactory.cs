using System.Security.Claims;
using DotnetNiger.Application.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace DotnetNiger.Infrastructure.Identity;

/// <summary>
/// Ajoute à la session les rôles englobés par celui du compte : SuperAdmin, puis Admin, puis Member.
/// </summary>
/// <remarks>
/// Un compte ne porte en général qu'un rôle en base. Sans cet ajout, chaque contrôle du rôle
/// <c>Admin</c> ou <c>Member</c> devrait citer aussi les rôles plus larges, et un seul oubli
/// ferait perdre des droits à un membre promu.
/// </remarks>
public sealed class RolesClaimsPrincipalFactory(
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    IOptions<IdentityOptions> options)
    : UserClaimsPrincipalFactory<ApplicationUser, ApplicationRole>(userManager, roleManager, options)
{
    /// <inheritdoc />
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identite = await base.GenerateClaimsAsync(user);

        AjouterRolesEnglobes(identite);

        return identite;
    }

    /// <summary>
    /// Complète l'identité avec les rôles moins larges que le sien.
    /// </summary>
    /// <param name="identite">Identité à compléter.</param>
    public static void AjouterRolesEnglobes(ClaimsIdentity identite)
    {
        ArgumentNullException.ThrowIfNull(identite);

        Englober(identite, RoleNames.SuperAdmin, RoleNames.Admin);
        Englober(identite, RoleNames.Admin, RoleNames.Member);
    }

    private static void Englober(ClaimsIdentity identite, string porte, string englobe)
    {
        if (identite.HasClaim(identite.RoleClaimType, porte)
            && !identite.HasClaim(identite.RoleClaimType, englobe))
        {
            identite.AddClaim(new Claim(identite.RoleClaimType, englobe));
        }
    }
}
