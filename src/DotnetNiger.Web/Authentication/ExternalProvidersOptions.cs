namespace DotnetNiger.Web.Authentication;

/// <summary>
/// Paramètres d'un fournisseur d'identité externe.
/// </summary>
public sealed class ExternalProviderOptions
{
    /// <summary>
    /// Identifiant client, fourni par le fournisseur.
    /// </summary>
    public string? ClientId { get; set; }

    /// <summary>
    /// Secret client. À fournir par un secret du serveur, jamais dans un fichier versionné.
    /// </summary>
    public string? ClientSecret { get; set; }

    /// <summary>
    /// Vrai si l'identifiant et le secret sont tous deux présents.
    /// </summary>
    /// <remarks>
    /// Certains panneaux d'hébergement refusent une valeur vide : on y saisit alors « ? » ou
    /// « - ». Pris pour un identifiant, ce caractère ferait apparaître un bouton qui échoue.
    /// </remarks>
    public bool IsConfigured => EstRenseigne(ClientId) && EstRenseigne(ClientSecret);

    private static bool EstRenseigne(string? valeur) =>
        valeur is not null && valeur.Any(char.IsLetterOrDigit);
}

/// <summary>
/// Racine de la configuration des fournisseurs d'identité externe.
/// </summary>
public sealed class ExternalProvidersOptions
{
    /// <summary>
    /// Nom de la section de configuration.
    /// </summary>
    public const string SectionName = "ExternalProviders";

    /// <summary>
    /// Fournisseurs activés, avec leur nom lisible et la clé de configuration associée.
    /// </summary>
    public Dictionary<string, ExternalProviderOptions> Providers { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Fournisseurs prêts à l'emploi, dans l'ordre d'affichage.
    /// </summary>
    public static IReadOnlyDictionary<string, string> KnownProviders { get; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Google"] = "Google",
            ["GitHub"] = "GitHub",
        };
}
