using System.Text.Json;
using JsonPathType = Bebop.JsonPath.JsonPath;

namespace Tests.Bebop.JsonPath;

public sealed class DescendantEvaluationTests
{
    [Fact]
    public void DescendantsApplySelectorsPerNodeAndPreserveRepeatedInputs()
    {
        using var document = JsonDocument.Parse("[[[10,11],[20,21]]]");

        var result = JsonPathType.Parse("$[0,0]..[0,1]").Evaluate(document.RootElement);

        Assert.Equal(
            ["[10,11]", "[20,21]", "10", "11", "20", "21",
             "[10,11]", "[20,21]", "10", "11", "20", "21"],
            result.Select(element => element.GetRawText()));
    }

    [Fact]
    public void DescendantFiltersUseOriginalRoot()
    {
        using var document = JsonDocument.Parse("""{"target":2,"items":[[{"v":1},{"v":2}],[{"v":2}]]}""");

        var result = JsonPathType.Parse("$.items..[?@.v == $.target].v").Evaluate(document.RootElement);

        Assert.Equal([2, 2], result.Select(element => element.GetInt32()));
    }

    [Fact]
    public void DescendantResultsAreAvailableToFollowingSegments()
    {
        using var document = JsonDocument.Parse("""[{"v":[1]},{"v":[2]}]""");

        var result = JsonPathType.Parse("$[0,0,1]..['v','v'][0]").Evaluate(document.RootElement);

        Assert.Equal([1, 1, 1, 1, 2, 2], result.Select(element => element.GetInt32()));
    }
}
