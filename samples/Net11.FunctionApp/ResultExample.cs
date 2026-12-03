using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using MonadicSharp.Azure.Functions;

namespace MonadicSharp.Azure.Samples;

public sealed class ResultExample
{
    [Function(nameof(ResultExample))]
    public Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "positive/{value:int}")] HttpRequestData request,
        int value)
    {
        var result = value > 0
            ? Result.Success(value)
            : Result.Failure<int>(Error.Validation("Expected a positive value."));

        return result.ToHttpResponseAsync(request, HttpStatusCode.OK);
    }
}
