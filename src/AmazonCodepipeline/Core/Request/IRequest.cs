using System.Net.Http;

namespace AmazonCodepipeline.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
