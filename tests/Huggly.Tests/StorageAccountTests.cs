using Huggly.CLI.Commands;
using Huggly.Core.Entities.Definitions.Extensions;
using Huggly.Core.Entities.Definitions.Storage;

namespace Huggly.Tests;

public class StorageAccountTests
{
  [Theory]
  [InlineData("conferentist", "dev")]
  [InlineData("st", "prod")]
  public void Valid_name_pass(string name, string environment) =>
    CompileCommand.ValidateStorageAccountName(name, environment);

  [Fact]
  public void Landing_zone_overrides_replication_only_where_set()
  {
    // Arrange
    var account = new StorageAccountDefinition
    {
      Name = "conferentist",
      LandingZones = new() { ["prod"] = new StorageAccountOverride { AccountReplicationType = "GRS" } }
    };

    // Assert
    Assert.Equal("GRS", account.ResolveFor("prod").AccountReplicationType);
    Assert.Equal("LRS", account.ResolveFor("dev").AccountReplicationType);
    Assert.True(account.ResolveFor("prod").PublicNetworkAccessEnabled);
  }
}