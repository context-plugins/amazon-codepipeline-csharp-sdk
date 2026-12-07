using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// A category defines what kind of action can be taken in the stage, and constrains the provider type for the action. Valid categories are limited to one of the following values. Source Build Test Deploy Invoke Approval Compute
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Category>))]
public sealed class Category : OpenStringEnum<Category>
{
    private Category(string value) : base(value)
    {
    }

    public static readonly Category Source = new("Source");

    public static readonly Category Build = new("Build");

    public static readonly Category Deploy = new("Deploy");

    public static readonly Category Test = new("Test");

    public static readonly Category Invoke = new("Invoke");

    public static readonly Category Approval = new("Approval");

    public static readonly Category Compute = new("Compute");

    public TResult Match<TResult>(Func<TResult> onSource,
        Func<TResult> onBuild,
        Func<TResult> onDeploy,
        Func<TResult> onTest,
        Func<TResult> onInvoke,
        Func<TResult> onApproval,
        Func<TResult> onCompute,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Source => onSource(),
            _ when this == Build => onBuild(),
            _ when this == Deploy => onDeploy(),
            _ when this == Test => onTest(),
            _ when this == Invoke => onInvoke(),
            _ when this == Approval => onApproval(),
            _ when this == Compute => onCompute(),
            _ => otherwise(Value)
        };

    public void Match(Action onSource,
        Action onBuild,
        Action onDeploy,
        Action onTest,
        Action onInvoke,
        Action onApproval,
        Action onCompute,
        Action<string> otherwise)
    {
        if (this == Source) onSource();
        else if (this == Build) onBuild();
        else if (this == Deploy) onDeploy();
        else if (this == Test) onTest();
        else if (this == Invoke) onInvoke();
        else if (this == Approval) onApproval();
        else if (this == Compute) onCompute();
        else otherwise(Value);
    }
}
