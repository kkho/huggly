using Huggly.Core.Entities.Definitions.Compute;
using Huggly.Core.Entities.Definitions.Storage;

namespace Huggly.Core.Entities.Definitions.Extensions;

public static class LandingZoneExtensions
{
  public static AppServiceDefinition ResolveFor(this AppServiceDefinition app, string environment)
  {
    if (!app.LandingZones.TryGetValue(environment, out var zone))
      return app;

    var resolved = new Dictionary<string, string>(app.AppSettings);
    foreach (var (key, value) in zone.AppSettings)
      resolved[key] = value;

    return app with { AppSettings = resolved };
  }

  public static StorageAccountDefinition ResolveFor(this StorageAccountDefinition storageAccount, string environment)
  {
    if(!storageAccount.LandingZones.TryGetValue(environment, out var zone))
    {
      return storageAccount;
    }

    return storageAccount with
    {
      AccountReplicationType = zone.AccountReplicationType ?? storageAccount.AccountReplicationType,
      PublicNetworkAccessEnabled = zone.PublicNetworkAccessEnabled ?? storageAccount.PublicNetworkAccessEnabled
    };
  }
}