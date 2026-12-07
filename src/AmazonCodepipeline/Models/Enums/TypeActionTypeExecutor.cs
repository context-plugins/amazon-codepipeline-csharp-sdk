using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The integration model used to create and update the action type, Lambda or JobWorker.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeActionTypeExecutor>))]
public sealed class TypeActionTypeExecutor : OpenStringEnum<TypeActionTypeExecutor>
{
    private TypeActionTypeExecutor(string value) : base(value)
    {
    }

    public static readonly TypeActionTypeExecutor JobWorker = new("JobWorker");

    public static readonly TypeActionTypeExecutor Lambda = new("Lambda");

    public TResult Match<TResult>(Func<TResult> onJobWorker, Func<TResult> onLambda, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == JobWorker => onJobWorker(),
            _ when this == Lambda => onLambda(),
            _ => otherwise(Value)
        };

    public void Match(Action onJobWorker, Action onLambda, Action<string> otherwise)
    {
        if (this == JobWorker) onJobWorker();
        else if (this == Lambda) onLambda();
        else otherwise(Value);
    }
}
