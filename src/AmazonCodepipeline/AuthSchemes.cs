using AmazonCodepipeline.Core;
using AmazonCodepipeline.Core.Authentication;
using AmazonCodepipeline.Core.Authentication.ApiKey;

namespace AmazonCodepipeline;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCodepipelineClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CODEPIPELINE_SIGV4"));
    }
}
