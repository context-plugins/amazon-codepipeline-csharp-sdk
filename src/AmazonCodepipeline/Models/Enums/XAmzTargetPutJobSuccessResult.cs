using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutJobSuccessResult>))]
public sealed class XAmzTargetPutJobSuccessResult : OpenStringEnum<XAmzTargetPutJobSuccessResult>
{
    private XAmzTargetPutJobSuccessResult(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutJobSuccessResult CodePipeline20150709PutJobSuccessResult = new(
        "CodePipeline_20150709.PutJobSuccessResult");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709PutJobSuccessResult,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709PutJobSuccessResult => onCodePipeline20150709PutJobSuccessResult(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709PutJobSuccessResult, Action<string> otherwise)
    {
        if (this == CodePipeline20150709PutJobSuccessResult) onCodePipeline20150709PutJobSuccessResult();
        else otherwise(Value);
    }
}
