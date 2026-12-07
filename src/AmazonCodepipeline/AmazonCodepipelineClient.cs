using System.Net.Http;
using AmazonCodepipeline.Api;
using AmazonCodepipeline.Core;
using AmazonCodepipeline.Core.Configuration;
using AmazonCodepipeline.Core.Logging;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline;

/// <summary>
/// Generated from AWS's published Smithy model for AWS CodePipeline. 39 operation(s).
/// </summary>
public sealed class AmazonCodepipelineClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCodepipelineClient(HttpClient httpClient, AmazonCodepipelineClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCodepipelineClient/2015-07-09 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2015-07-09"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CODEPIPELINE_LOG"),
            "AmazonCodepipelineClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AwsCodepipeline AwsCodepipeline => field ??= new AwsCodepipeline(_rawClient, _server, _auth);

    public Executions Executions => field ??= new Executions(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Pipelines Pipelines => field ??= new Pipelines(_rawClient, _server, _auth);
}
