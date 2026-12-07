using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// CodePipeline provides the following pipeline types, which differ in characteristics and price, so that you can tailor your pipeline features and cost to the needs of your applications. V1 type pipelines have a JSON structure that contains standard pipeline, stage, and action-level parameters. V2 type pipelines have the same structure as a V1 type, along with additional parameters for release safety and trigger configuration. Including V2 parameters, such as triggers on Git tags, in the pipeline JSON when creating or updating a pipeline will result in the pipeline having the V2 type of pipeline
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PipelineType>))]
public sealed class PipelineType : OpenStringEnum<PipelineType>
{
    private PipelineType(string value) : base(value)
    {
    }

    public static readonly PipelineType V1 = new("V1");

    public static readonly PipelineType V2 = new("V2");

    public TResult Match<TResult>(Func<TResult> onV1, Func<TResult> onV2, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == V1 => onV1(),
            _ when this == V2 => onV2(),
            _ => otherwise(Value)
        };

    public void Match(Action onV1, Action onV2, Action<string> otherwise)
    {
        if (this == V1) onV1();
        else if (this == V2) onV2();
        else otherwise(Value);
    }
}
