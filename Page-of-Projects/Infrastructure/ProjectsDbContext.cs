// --Copyright (c) 2026 Robert A. Howell

using Azure;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.EntityFrameworkCore;
using ProjectsPage.Domain;

namespace ProjectsPage.Infrastructure;

internal sealed class ProjectsDbContext : DbContext
{
    private readonly string? _connectionString;

    public ProjectsDbContext()
    {
    }

    private ProjectsDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    private ProjectsDbContext(DbContextOptions<ProjectsDbContext> options, string connectionString) : base(options)
    {
        _connectionString = connectionString;
    }

    public DbSet<ProjectPage> projects { get; set; }
    public DbSet<Heartbeat> Heartbeat { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseMySQL(_connectionString ??
                                    throw new ArgumentNullException(nameof(_connectionString)));
    }

    public static ProjectsDbContext GetContext(string connectionString)
    {
        //LOGLEAF
        return CreateContext(connectionString);
    }

    private static ProjectsDbContext CreateContext(string connectionString) => new (
                                            DbConnectionString.GetDbConnectionString(connectionString)
                                                ?? throw new ArgumentNullException(nameof(connectionString)));
};

internal sealed class DbConnectionString
{
    public static string GetDbConnectionString(string connectionStringKeyName)
    {
        string? cs = string.Empty;
        var connectionStringKey = $"ConnectionStrings:{connectionStringKeyName}";

        var configBuilder = new ConfigurationBuilder().AddEnvironmentVariables();

#if DEBUG || LOOPBACK
        configBuilder.AddUserSecrets(System.Reflection.Assembly.GetExecutingAssembly());
#endif
        var iConfig = configBuilder.Build();

        // Azure Key Vault primary.
        var keyVaultUri = iConfig["KeyVault:Uri"];
        if (!string.IsNullOrWhiteSpace(keyVaultUri))
        {
            // Configured secret stored as "ConnectionStrings--<name>".
            var secretName = $"ConnectionStrings--{connectionStringKeyName}";
            var secret = GetAzKeyVaultConnectionString(
                                                       keyVaultUri: keyVaultUri,
                                                       secretName: secretName);

            if (!string.IsNullOrWhiteSpace(secret))
            {
                configBuilder.AddInMemoryCollection(new Dictionary<string, string?>
                                                    {
                                                            [connectionStringKey] = secret
                                                    });
                iConfig = configBuilder.Build();
            }
        }

        if (string.IsNullOrWhiteSpace(cs)) //Fallback: try environment "ConnectionStrings:<name>"
            cs = iConfig.GetConnectionString(connectionStringKeyName) ?? iConfig[connectionStringKey];

        return cs ?? throw new InvalidOperationException("Connection string is empty.");
    }

    private static string? GetAzKeyVaultConnectionString(string keyVaultUri, string secretName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(keyVaultUri);
        ArgumentException.ThrowIfNullOrWhiteSpace(secretName);

        try
        {
            var secretClient = new SecretClient(new Uri(keyVaultUri), new DefaultAzureCredential());
            var secret = secretClient.GetSecret(secretName);

            return secret.Value.Value;
        }
        catch (RequestFailedException e) when (e.ErrorCode == "SecretNotFound")
        { //Exception message from Azure for when secret is not found
            WriteLine($"WARN: Client username key not found in Key Vault");
            return null;
        }
        catch (Exception e) when (e is FormatException or AuthenticationFailedException)
        {
            System.Diagnostics.Trace.TraceError(
                                                $"Failed to read Key Vault secret '{secretName}': {e}");

            return null;
        }
        catch (Exception e)
        {
            throw new InvalidOperationException($"Failed to retrieve secret from Azure Key Vault: {e.Message}", e);
        }
    }
};

