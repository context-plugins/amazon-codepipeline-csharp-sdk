using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The category of the custom action, such as a build action or a test action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CategoryCreateCustomActionTypeInput>))]
public sealed class CategoryCreateCustomActionTypeInput : OpenStringEnum<CategoryCreateCustomActionTypeInput>
{
    private CategoryCreateCustomActionTypeInput(string value) : base(value)
    {
    }

    public static readonly CategoryCreateCustomActionTypeInput Source = new("Source");

    public static readonly CategoryCreateCustomActionTypeInput Build = new("Build");

    public static readonly CategoryCreateCustomActionTypeInput Deploy = new("Deploy");

    public static readonly CategoryCreateCustomActionTypeInput Test = new("Test");

    public static readonly CategoryCreateCustomActionTypeInput Invoke = new("Invoke");

    public static readonly CategoryCreateCustomActionTypeInput Approval = new("Approval");

    public static readonly CategoryCreateCustomActionTypeInput Compute = new("Compute");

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
