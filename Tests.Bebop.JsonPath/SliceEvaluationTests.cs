using System.Text.Json;
using JsonPathType = Bebop.JsonPath.JsonPath;

namespace Tests.Bebop.JsonPath;

public sealed class SliceEvaluationTests
{
    [Theory]
    [InlineData("$[10:990:3]", 10, 990, 3)]
    [InlineData("$[-990:990:3]", 10, 990, 3)]
    [InlineData("$[10:-10:3]", 10, 990, 3)]
    [InlineData("$[-990:-10:3]", 10, 990, 3)]
    [InlineData("$[::128]", 0, 1000, 128)]
    [InlineData("$[::9007199254740991]", 0, 1000, 9007199254740991)]
    public void ForwardSlicesSelectStructuredValues(string query, int start, int end, long step)
    {
        using var document = CreateDocument();

        var actual = JsonPathType.Parse(query).Evaluate(document.RootElement)
            .Select(element => element.GetProperty("value").GetInt32());
        var expected = Enumerable.Range(start, end - start).Where(i => (i - start) % step == 0);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("$[::-1]", 999, -1, 1)]
    [InlineData("$[998:9:-3]", 998, 9, 3)]
    [InlineData("$[-2:-991:-3]", 998, 9, 3)]
    [InlineData("$[997::-128]", 997, -1, 128)]
    public void ReverseSlicesSelectStructuredValues(string query, int start, int end, int step)
    {
        using var document = CreateDocument();

        var actual = JsonPathType.Parse(query).Evaluate(document.RootElement)
            .Select(element => element.GetProperty("value").GetInt32());
        var expected = Enumerable.Range(end + 1, start - end).Reverse().Where(i => (start - i) % step == 0);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ReverseSlicePreservesOtherSelectorResults()
    {
        using var document = JsonDocument.Parse("[0,1,2,3,4]");

        var result = JsonPathType.Parse("$[0,::-1,1]").Evaluate(document.RootElement);

        Assert.Equal([0, 4, 3, 2, 1, 0, 1], result.Select(element => element.GetInt32()));
    }

    [Theory]
    [InlineData("$[::-1]", new int[] { 4, 3, 2, 1, 0 })]
    [InlineData("$[::-2]", new int[] { 4, 2, 0 })]
    [InlineData("$[3::-2]", new int[] { 3, 1 })]
    [InlineData("$[4:0:-3]", new int[] { 4, 1 })]
    [InlineData("$[1:0:-1]", new int[] { 1 })]
    [InlineData("$[99::-2]", new int[] { 4, 2, 0 })]
    [InlineData("$[:-99:-1]", new int[] { 4, 3, 2, 1, 0 })]
    [InlineData("$[:-1:-1]", new int[] { })]
    [InlineData("$[-99::-1]", new int[] { })]
    [InlineData("$[1:1:-1]", new int[] { })]
    [InlineData("$[::-9007199254740991]", new int[] { 4 })]
    [InlineData("$[0,3::-2,4,::-2]", new int[] { 0, 3, 1, 4, 4, 2, 0 })]
    public void ReverseSliceHandlesBoundsStepsAndSelectorOrdering(string query, int[] expected)
    {
        using var document = JsonDocument.Parse("[0,1,2,3,4]");

        var result = JsonPathType.Parse(query).Evaluate(document.RootElement);

        Assert.Equal(expected, result.Select(element => element.GetInt32()));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("42")]
    [InlineData("{}")]
    public void ReverseSliceOnEmptyOrNonArrayValueSelectsNothing(string json)
    {
        using var document = JsonDocument.Parse(json);

        var result = JsonPathType.Parse("$[::-2]").Evaluate(document.RootElement);

        Assert.Empty(result);
    }

    [Theory]
    [InlineData("$[0,1:99:2,::-2,4]", new int[] { 0, 1, 3, 4, 2, 0, 4 })]
    [InlineData("$[9007199254740991:9007199254740991]", new int[] { })]
    [InlineData("$[1:9007199254740991:9007199254740991]", new int[] { 1 })]
    [InlineData("$[-9007199254740991:9007199254740991:2]", new int[] { 0, 2, 4 })]
    [InlineData("$[2:2,2:2:-1,1]", new int[] { 1 })]
    public void SlicesReserveOnlyActualResults(string query, int[] expected)
    {
        using var document = JsonDocument.Parse("[0,1,2,3,4]");

        var result = JsonPathType.Parse(query).Evaluate(document.RootElement);

        Assert.Equal(expected, result.Select(element => element.GetInt32()));
    }

    [Fact]
    public void SlicesPreserveResultsAcrossMultipleInputNodes()
    {
        using var document = JsonDocument.Parse("[[0,1,2,3,4],[5,6],[7,8,9]]");

        var forward = JsonPathType.Parse("$[*][0,1:99:2]").Evaluate(document.RootElement);
        var reverse = JsonPathType.Parse("$[*][0,::-2]").Evaluate(document.RootElement);

        Assert.Equal([0, 1, 3, 5, 6, 7, 8], forward.Select(element => element.GetInt32()));
        Assert.Equal([0, 4, 2, 0, 5, 6, 7, 9, 7], reverse.Select(element => element.GetInt32()));
    }

    [Fact]
    public void SliceReservationsPreserveResultsWhenCollectorGrows()
    {
        using var document = CreateDocument();

        var result = JsonPathType.Parse("$[0,10:40:2,40:10:-2,1]")
            .Evaluate(document.RootElement)
            .Select(element => element.GetProperty("value").GetInt32());
        var expected = new[] { 0 }
            .Concat(Enumerable.Range(0, 15).Select(i => 10 + 2 * i))
            .Concat(Enumerable.Range(0, 15).Select(i => 40 - 2 * i))
            .Append(1);

        Assert.Equal(expected, result);
    }

    private static JsonDocument CreateDocument()
    {
        var values = Enumerable.Range(0, 1000).Select(i => $"{{\"value\":{i}}}");
        return JsonDocument.Parse($"[{string.Join(",", values)}]");
    }
}
