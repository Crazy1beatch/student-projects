using System.Text.Json;
using CookApp.Domain.Recipes_Data;

namespace CookApp.Domain.Tests.Serialization;

public sealed class RecipeDataJsonTests
{
    [Fact]
    public void Photo_CanBeSerializedAndDeserialized()
    {
        var original = new Photo("https://example.com/photo.jpg");

        var json = JsonSerializer.Serialize(new[] { original });
        var restored = Assert.Single(JsonSerializer.Deserialize<List<Photo>>(json)!);

        Assert.Equal(original.Url, restored.Url);
    }

    [Fact]
    public void Link_CanBeSerializedAndDeserialized()
    {
        var original = new Link("https://example.com/recipe");

        var json = JsonSerializer.Serialize(new[] { original });
        var restored = Assert.Single(JsonSerializer.Deserialize<List<Link>>(json)!);

        Assert.Equal(original.Url, restored.Url);
    }
}
