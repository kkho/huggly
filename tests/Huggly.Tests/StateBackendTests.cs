using Huggly.CLI.Commands;
using Scriban.Runtime;

namespace Huggly.Tests;

public class StateBackendTests
{
  private static void Validate(ScriptObject model) =>
    CompileCommand.ValidateStateBackend("Conferenti", "dev", model);

  [Fact]
  public void Local_is_valid()
  {
    Validate(new ScriptObject { ["state_backend"] = "local" });
  }

  [Fact]
  public void Remote_with_organization_and_workspace_is_valid()
  {
    // Arrange
    Validate(new ScriptObject
    {
      ["state_backend"] = "remote",
      ["terraform_cloud_organization"] = "my-org",
      ["terraform_cloud_workspace"] = "conferenti-dev",
    });
  }

  [Theory]
  [InlineData("terraform_cloud_organization")]
  [InlineData("terraform_cloud_workspace")]
  public void Remote_without_a_required_key_names_the_key(string missing)
  {
    // Arrange
    var model = new ScriptObject
    {
      ["state_backend"] = "remote",
      ["terraform_cloud_organization"] = "my-org",
      ["terraform_cloud_workspace"] = "conferenti-dev"
    };

    model.Remove(missing);

    // Act
    var ex = Assert.Throws<InvalidOperationException>(() => Validate(model));

    // Assert
    Assert.Contains($"needs '{missing}'", ex.Message);
  }

  [Fact]
  public void Unknown_backend_is_not_valid()
  {
    // Arrange
    var ex = Assert.Throws<InvalidOperationException>(() => 
      Validate(new ScriptObject { ["state_backend"] = "s3"}));

    // Assert
    Assert.Equal(
      "System 'Conferenti', environment 'dev': state_backend 's3' is not valid. Use 'local' or 'remote'.",
      ex.Message);
  }
}