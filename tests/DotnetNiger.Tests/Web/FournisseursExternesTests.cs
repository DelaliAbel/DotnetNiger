using DotnetNiger.Web.Authentication;
using Microsoft.Extensions.Configuration;

namespace DotnetNiger.Tests.Web;

/// <summary>
/// Vérifie quels fournisseurs de connexion sont activés par la configuration.
/// </summary>
public sealed class FournisseursExternesTests
{
    [Theory]
    [InlineData(null, "secret", false)]
    [InlineData("", "secret", false)]
    [InlineData("?", "secret", false)]
    [InlineData("identifiant", "-", false)]
    [InlineData("identifiant", "secret", true)]
    public void IsConfigured_ExigeDeuxValeursExploitables(string? id, string? secret, bool attendu)
    {
        var options = new ExternalProviderOptions { ClientId = id, ClientSecret = secret };

        Assert.Equal(attendu, options.IsConfigured);
    }

    /// <summary>
    /// Des variables restées sur le serveur pour un fournisseur retiré sont sans effet.
    /// </summary>
    [Fact]
    public void EnabledProviders_IgnoreUnFournisseurNonPrisEnCharge()
    {
        var valeurs = new Dictionary<string, string?>();
        foreach (var nom in new[] { "Microsoft", "GitHub", "Google" })
        {
            valeurs[$"ExternalProviders:Providers:{nom}:ClientId"] = "identifiant";
            valeurs[$"ExternalProviders:Providers:{nom}:ClientSecret"] = "secret";
        }

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(valeurs).Build();

        Assert.Equal(
            ["google", "github"],
            ExternalProviderCatalog.EnabledProviders(configuration).Select(fournisseur => fournisseur.Key));
    }
}
