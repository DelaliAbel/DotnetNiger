namespace DotnetNiger.Web.Authentication;

/// <summary>
/// Noms de schémas d'authentification et adresses techniques associées.
/// </summary>
public static class ExternalSchemes
{
    /// <summary>
    /// Schéma de connexion Google.
    /// </summary>
    public const string Google = "Google";

    /// <summary>
    /// Schéma de connexion GitHub.
    /// </summary>
    public const string GitHub = "GitHub";

    /// <summary>
    /// Renvoie le nom de schéma utilisé pour l'affichage d'un fournisseur.
    /// </summary>
    /// <param name="provider">Nom de configuration du fournisseur.</param>
    /// <returns>Nom de schéma.</returns>
    public static string ForProvider(string provider) => provider.ToUpperInvariant() switch
    {
        "GOOGLE" => Google,
        "GITHUB" => GitHub,
        _ => provider,
    };
}
