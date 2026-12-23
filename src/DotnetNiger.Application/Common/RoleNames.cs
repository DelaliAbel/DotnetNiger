namespace DotnetNiger.Application.Common;

/// <summary>
/// Noms des rôles ASP.NET Identity utilisés par DotnetNiger.
/// </summary>
/// <remarks>
/// Il existe trois rôles, du plus large au plus restreint. L'appartenance à l'équipe est un booléen porté par le
/// membre, pas un rôle. Le traitement des signalements est réservé aux administrateurs.
/// </remarks>
public static class RoleNames
{
    /// <summary>
    /// Rôle super administrateur : accès à tout, y compris aux comptes et aux paramètres du site.
    /// Il englobe <see cref="Admin"/> et <see cref="Member"/>, ajoutés à l'ouverture de session.
    /// </summary>
    public const string SuperAdmin = "SuperAdmin";

    /// <summary>
    /// Rôle administrateur : contenus et modération, sans les membres ni les paramètres.
    /// </summary>
    public const string Admin = "Admin";

    /// <summary>
    /// Rôle par défaut attribué à toute inscription validée.
    /// </summary>
    public const string Member = "Member";

    /// <summary>
    /// Rôle le plus large d'un compte, qui peut en porter plusieurs.
    /// </summary>
    /// <param name="roles">Rôles du compte.</param>
    /// <returns>Le rôle le plus large, ou <see cref="Member"/> si aucun n'est connu.</returns>
    public static string Principal(IEnumerable<string> roles)
    {
        var portes = roles.ToHashSet(StringComparer.OrdinalIgnoreCase);

        return portes.Contains(SuperAdmin) ? SuperAdmin
            : portes.Contains(Admin) ? Admin
            : Member;
    }
}
