using System.Security.Claims;
using DotnetNiger.Application.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace DotnetNiger.Infrastructure.Identity;

/// <summary>
/// Ajoute à la session d'un super administrateur les rôles que le sien englobe.
/// </summary>
/// <remarks>
/// Un compte ne porte en général qu'un rôle en base. Sans cet ajout, chaque contrôle du rôle
/// <c>Admin</c> ou <c>Member</c> devrait aussi citer <c>SuperAdmin</c>, et un seul oubli
/// fermerait une page au compte censé tout pouvoir faire.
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
    /// Complète l'identité si elle porte le rôle de super administrateur.
    /// </summary>
    /// <param name="identite">Identité à compléter.</param>
    public static void AjouterRolesEnglobes(ClaimsIdentity identite)
    {
        ArgumentNullException.ThrowIfNull(identite);

        if (!identite.HasClaim(identite.RoleClaimType, RoleNames.SuperAdmin))
        {
            return;
        }

        foreach (var role in new[] { RoleNames.Admin, RoleNames.Member })
        {
            if (!identite.HasClaim(identite.RoleClaimType, role))
            {
                identite.AddClaim(new Claim(identite.RoleClaimType, role));
            }
        }
    }
}
