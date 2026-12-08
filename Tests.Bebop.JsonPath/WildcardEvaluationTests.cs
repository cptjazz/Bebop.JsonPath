using System.Text.Json;
using JsonPathType = Bebop.JsonPath.JsonPath;

namespace Tests.Bebop.JsonPath;

public sealed class WildcardEvaluationTests
{
    [Theory]
    [InlineData("$[0,*,0]")]
    [InlineData("$[0,:,0]")]
    public void ArrayEnumerationPreservesSelectorOrderAndResults(string query)
    {
        using var document = JsonDocument.Parse($"[{string.Join(",", Enumerable.Range(0, 1000))}]");

        var result = JsonPathType.Parse(query).Evaluate(document.RootElement);

        Assert.Equal(Enumerable.Repeat(0, 1).Concat(Enumerable.Range(0, 1000)).Append(0),
            result.Select(element => element.GetInt32()));
    }

    [Fact]
    public void RepeatedObjectWildcardsPreserveValues()
    {
        using var document = JsonDocument.Parse("""{"a":null,"b":[1],"c":{"d":2}}""");

        var result = JsonPathType.Parse("$[*,*]").Evaluate(document.RootElement);

        Assert.Equal(["null", "[1]", """{"d":2}""", "null", "[1]", """{"d":2}"""],
            result.Select(element => element.GetRawText()));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("{}")]
    public void WildcardOnEmptyContainersSelectsNothing(string json)
    {
        using var document = JsonDocument.Parse(json);

        Assert.Empty(JsonPathType.Parse("$[*]").Evaluate(document.RootElement));
    }
}
