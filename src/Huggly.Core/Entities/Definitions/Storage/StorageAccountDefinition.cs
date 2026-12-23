using YamlDotNet.Serialization;

namespace Huggly.Core.Entities.Definitions.Storage;

// azurerm_storage_account and azurerm_storage_container per container
public record StorageAccountDefinition
{
  // Azure name = name + environment: 3-24 lowercase letters and digits, unique across all of Azure.
  [YamlMember(Alias = "name")]
  public string Name { get; init; } = "";

  [YamlMember(Alias = "accountTier")]
  public string AccountTier { get; init; } = "Standard"; // Standard, Premium

[YamlMember(Alias = "accountReplicationType")]
  public string AccountReplicationType { get; init; } = "LRS"; // LRS, ZRS, GRS, RAGRS, GZRS, RAGZRS

  [YamlMember(Alias = "accountKind")]
  public string AccountKind { get; init; } = "StorageV2";

  [YamlMember(Alias = "accessTier")]
  public string AccessTier { get; init; } = "Hot"; // Hot, Cool

  [YamlMember(Alias = "httpsTrafficOnlyEnabled")]
  public bool HttpsTrafficOnlyEnabled { get; init; } = true;

  [YamlMember(Alias = "minTlsVersion")]
  public string MinTlsVersion { get; init; } = "TLS1_2";

  [YamlMember(Alias = "publicNetworkAccessEnabled")]
  public bool PublicNetworkAccessEnabled { get; init; } = true;

  [YamlMember(Alias = "networkRules")]
  public StorageNetworkRules? NetworkRules { get; init; }

  [YamlMember(Alias = "containers")]
  public List<StorageContainerDefinition> Containers { get; init; } = [];

  [YamlMember(Alias = "landing-zone")]
  public Dictionary<string, StorageAccountOverride> LandingZones { get; init; } = [];
}

public record StorageNetworkRules
{
  [YamlMember(Alias = "defaultAction")]
  public string DefaultAction { get; init; } = "Deny"; // Deny, Allow

    // null, not empty, when left out: the template's `if` must skip it.
  [YamlMember(Alias = "ipRules")]
  public List<string>? IpRules { get; init; }

  [YamlMember(Alias = "subnetIds")]
  public List<string>? SubnetIds { get; init; }
}

public record StorageContainerDefinition
{
  [YamlMember(Alias = "name")]
  public string Name { get; init; } = "";

  [YamlMember(Alias = "accessType")]
  public string AccessType { get; init; } = "private"; // private, blob, container
}

public record StorageAccountOverride
{
  [YamlMember(Alias = "accountReplicationType")]
  public string? AccountReplicationType { get; init; }

  [YamlMember(Alias = "publicNetworkAccessEnabled")]
  public bool? PublicNetworkAccessEnabled { get; init; }
}
