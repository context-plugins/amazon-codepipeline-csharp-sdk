using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// Defines what kind of action can be taken in the stage. The following are the valid values: Source Build Test Deploy Approval Invoke Compute
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CategoryGetActionTypeInput>))]
public sealed class CategoryGetActionTypeInput : OpenStringEnum<CategoryGetActionTypeInput>
{
    private CategoryGetActionTypeInput(string value) : base(value)
    {
    }

    public static readonly CategoryGetActionTypeInput Source = new("Source");

    public static readonly CategoryGetActionTypeInput Build = new("Build");

    public static readonly CategoryGetActionTypeInput Deploy = new("Deploy");

    public static readonly CategoryGetActionTypeInput Test = new("Test");

    public static readonly CategoryGetActionTypeInput Invoke = new("Invoke");

    public static readonly CategoryGetActionTypeInput Approval = new("Approval");

    public static readonly CategoryGetActionTypeInput Compute = new("Compute");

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
