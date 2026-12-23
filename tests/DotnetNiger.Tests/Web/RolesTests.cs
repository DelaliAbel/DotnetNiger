using System.Reflection;
using System.Security.Claims;
using DotnetNiger.Application.Common;
using DotnetNiger.Infrastructure.Identity;
using DotnetNiger.Web.Components.Pages.Administration;
using DotnetNiger.Web.Controller;
using Microsoft.AspNetCore.Authorization;

namespace DotnetNiger.Tests.Web;

/// <summary>
/// Vérifie la hiérarchie des rôles et les écrans réservés au super administrateur.
/// </summary>
public sealed class RolesTests
{
    [Theory]
    [InlineData(new[] { "SuperAdmin" }, new[] { "Admin", "Member", "SuperAdmin" })]
    [InlineData(new[] { "SuperAdmin", "Admin" }, new[] { "Admin", "Member", "SuperAdmin" })]
    [InlineData(new[] { "Admin" }, new[] { "Admin", "Member" })]
    [InlineData(new[] { "Member" }, new[] { "Member" })]
    public void ChaqueRoleEnglobeLesRolesMoinsLarges(string[] portes, string[] attendus)
    {
        var identite = new ClaimsIdentity(portes.Select(role => new Claim(ClaimTypes.Role, role)), "test");

        RolesClaimsPrincipalFactory.AjouterRolesEnglobes(identite);

        Assert.Equal(attendus, identite.FindAll(ClaimTypes.Role).Select(role => role.Value).Order());
    }

    [Theory]
    [InlineData(new[] { "Admin", "Member", "SuperAdmin" }, "SuperAdmin")]
    [InlineData(new[] { "Member", "Admin" }, "Admin")]
    [InlineData(new string[0], "Member")]
    public void Principal_RetientLeRoleLePlusLarge(string[] roles, string attendu)
        => Assert.Equal(attendu, RoleNames.Principal(roles));

    [Theory]
    [InlineData(typeof(Membres), "SuperAdmin")]
    [InlineData(typeof(Parametres), "SuperAdmin")]
    [InlineData(typeof(AdminAccountsController), "SuperAdmin")]
    [InlineData(typeof(AdminSettingsController), "SuperAdmin")]
    [InlineData(typeof(TableauDeBord), "Admin")]
    [InlineData(typeof(Actualites), "Admin")]
    public void LesEcransExigentLeBonRole(Type ecran, string attendu)
        => Assert.Equal(attendu, ecran.GetCustomAttribute<AuthorizeAttribute>()!.Roles);
}
