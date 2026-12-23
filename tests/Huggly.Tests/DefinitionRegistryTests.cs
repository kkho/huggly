using Huggly.Core.Services;

namespace Huggly.Tests;

public class DefinitionRegistryTests
{
  private const string System = """
    kind: System
    name: Conferenti
  """;

  private static string Plan(string system = "Conferenti") => $"""
    kind: AppServicePlan
    system: {system}
    name: conferneti-plan
    sku: B1
    osType: LInux
  """;

  private static DefinitionRegistry LoadAll(params (string Yaml, string Source)[] files)
  {
    var registry = new DefinitionRegistry();
    foreach(var (yaml, source) in files)
    {
      registry.Load(yaml, source);
    }

    registry.Resolve();
    return registry;
  }

  [Fact]
  public void Plan_loaded_before_its_system_is_still_attached()
  {
    var registry = LoadAll((Plan(), "plan.yaml"), (System, "system.yaml"));
    Assert.Single(registry.Systems["Conferenti"].AppServicePlans);
  }

  [Fact]
  public void Unknown_system_names_the_file_and_the_system()
  {
    var ex = Assert.Throws<InvalidOperationException>(() => 
      LoadAll((System, "system.yaml"), (Plan("None"), "plan.yaml")));

      Assert.StartsWith("plan.yaml:", ex.Message);
      Assert.Contains("refer to system 'Nope'", ex.Message);
      Assert.Contains("Known systems: Conferenti", ex.Message);
  }

  [Fact]
  public void System_name_is_case_sensitive()
  {
    Assert.Throws<InvalidOperationException>(() =>
      LoadAll((System, "system.yaml"), (Plan("conferenti"), "plan.yaml")));
  }

  [Fact]
  public void Kind_without_a_handler_is_not_supported_yet()
  {
    const string aks = """
      kind: AksCluster
      system: Conferenti
      name: aks
    """;

    var ex = Assert.Throws<InvalidOperationException>(() =>
      LoadAll((System, "system.yaml"), (aks, "aks.yaml")));
  }

  [Fact]
  public void Misspelled_kind_names_the_file()
  {
    const string typo = """
      kind: AppServicePlan
      system: Conferenti
      name: p
    """;

    var ex = Assert.Throws<InvalidOperationException>(() =>
      LoadAll((typo, "typo.yaml")));

    Assert.StartsWith("typo.yaml:", ex.Message);
  }

  [Theory]
  [InlineData("kind: System")]
  [InlineData("name: Conferenti")]
  public void Missing_kind_or_name_fails(string yaml)
  {
    var ex = Assert.Throws<InvalidOperationException>(() =>
      LoadAll((yaml, "bad.yaml")));

    Assert.Contains("missing 'kind:'", ex.Message);
  }

  [Theory]
  [InlineData("")]
  [InlineData("---")]
  public void Empty_file_is_skipped(string yaml)
  {
    var registry = LoadAll((yaml, "empty.yaml"));
    Assert.Empty(registry.Systems);
  }

  [Fact]
  public void Storage_account_is_attached_with_its_containers()
  {
    // Arrange

    const string storage = """
      kind: StorageAccount
      system: Conferenti
      name: conferentist
      containers:
        - name: uploads
    """;

    // Act
    var registry = LoadAll((System, "system.yaml"), (storage, "storage.yaml"));
    
    // Assert
    var account = Assert.Single(registry.Systems["Conferenti"].StorageAccounts);
    Assert.Equal("uploads", Assert.Single(account.Containers).Name);
    Assert.Null(account.NetworkRules);
  }
}