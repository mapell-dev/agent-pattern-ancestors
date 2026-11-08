using Routing;
using Shared;

namespace Routing.Tests;

// One test per claim the article makes about the two shapes.
public class RoutingTests
{
    static readonly string[] Teams = Enum.GetNames<Team>();

    [Fact]
    public async Task Shape1_label_outside_the_set_throws()
    {
        var model = new ScriptedChatClient(_ => "Billing team");
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Routers.ModelNamesTheRoute(model, Teams, "refund please"));
    }

    [Fact]
    public async Task Shape1_answer_without_a_label_throws()
    {
        var model = new ScriptedChatClient(_ => "I'm not sure.");
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Routers.ModelNamesTheRoute(model, Teams, "asdf"));
    }

    [Fact]
    public async Task Shape2_label_outside_the_set_falls_to_the_default()
    {
        var model = new ScriptedChatClient(_ => """{"data":"Refunds"}""");
        Assert.Equal(Team.Other, await Routers.ModelWritesTheField(model, "refund please", Team.Other));
    }

    [Fact]
    public async Task Shape2_unparsable_answer_falls_to_the_default()
    {
        var model = new ScriptedChatClient(_ => "I'm not sure.");
        Assert.Equal(Team.Other, await Routers.ModelWritesTheField(model, "asdf", Team.Other));
    }

    [Fact]
    public async Task Both_shapes_pass_a_wrong_label_inside_the_set_without_any_error()
    {
        // A refund question sent to Technical. Nothing throws; only a labeled test set can catch this.
        var shape1 = new ScriptedChatClient(_ => "Technical");
        var shape2 = new ScriptedChatClient(_ => """{"data":"Technical"}""");
        Assert.Equal("Technical", await Routers.ModelNamesTheRoute(shape1, Teams, "we want a refund"));
        Assert.Equal(Team.Technical, await Routers.ModelWritesTheField(shape2, "we want a refund", Team.Other));
    }

    [Fact]
    public async Task Shape2_sends_the_closed_set_to_the_model_as_a_json_schema_enum()
    {
        var model = new ScriptedChatClient(_ => """{"data":"Billing"}""");
        await Routers.ModelWritesTheField(model, "invoice", Team.Other);
        var schema = System.Text.Json.JsonSerializer.Serialize(
            (model.LastOptions?.ResponseFormat as Microsoft.Extensions.AI.ChatResponseFormatJson)?.Schema);
        Assert.Contains("\"enum\":[\"Billing\",\"Technical\",\"Account\",\"Other\"]", schema);
    }
}
