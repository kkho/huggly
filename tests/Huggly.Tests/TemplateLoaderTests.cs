using Huggly.Core.Services;
using Scriban.Runtime;

namespace Huggly.Tests;

public class TemplateLoaderTests
{
  private const string Backend = "Templates.Files.";
  private readonly TemplateLoader _loader = new();

  [Fact]
  public async Task Local_backend_points_to_the_tfstate_folder()
  {
    // Arrange
    var model = new ScriptObject
    {
      ["state_backend"] = "local",
      ["system_name"] = "Conferenti",
      ["environment"] = "dev"
    };

    // Act
    var output = await _loader.RenderAsync(Backend, model);

    // Assert
    Assert.Contains("../../tfstate/conferenti/dev.tfstate", output);
    Assert.DoesNotContain("cloud {", output);
  }

  [Fact]
  public async Task Remote_backend_renders_the_cloud_block()
  {
    // Arrange
    var model = new ScriptObject
    {
      ["state_backend"] = "remote",
      ["system_name"] = "Conferenti",
      ["environment"] = "prod",
      ["terraform_cloud_organization"] = "my-org",
      ["terraform_cloud_workspace"] = "conferenti-prod",
    };

    // Act
    var output = await _loader.RenderAsync(Backend, model);

    // Assert
    Assert.Contains("cloud {", output);
    Assert.Contains("organization = \"my-org\"", output);
    Assert.Contains("name = \"conferenti-prod\"", output);
  }

  [Fact]
  public async Task Missing_variable_fails_and_names_the_template()
  {
    // Arrange
    var model = new ScriptObject
    {
      ["state_backend"] = "remote",
      ["system_name"] = "Conferenti",
      ["environment"] = "prod",
      ["terraform_cloud_organization"] = "my-org"
    };

    // Act
    var ex = await Assert.ThrowsAnyAsync<Exception>(() => _loader.RenderAsync(Backend, model));

    // Assert
    Assert.Contains("terraform_cloud_workspace", ex.Message);
    Assert.Contains("was not found", ex.Message);
    Assert.Contains("backend.tf.scriban", ex.Message);
  }


  


}