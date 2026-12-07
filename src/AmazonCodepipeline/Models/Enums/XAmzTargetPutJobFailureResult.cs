using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutJobFailureResult>))]
public sealed class XAmzTargetPutJobFailureResult : OpenStringEnum<XAmzTargetPutJobFailureResult>
{
    private XAmzTargetPutJobFailureResult(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutJobFailureResult CodePipeline20150709PutJobFailureResult = new(
        "CodePipeline_20150709.PutJobFailureResult");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709PutJobFailureResult,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709PutJobFailureResult => onCodePipeline20150709PutJobFailureResult(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709PutJobFailureResult, Action<string> otherwise)
    {
        if (this == CodePipeline20150709PutJobFailureResult) onCodePipeline20150709PutJobFailureResult();
        else otherwise(Value);
    }
}
