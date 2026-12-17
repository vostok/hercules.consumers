using JetBrains.Annotations;
using Vostok.Hercules.Client.Abstractions.Results;

namespace Vostok.Hercules.Consumers;

public readonly struct StreamBinaryWriteResult
{
    public readonly StreamBinaryWriteResultClass ResultClass;
    public readonly HerculesStatus HerculesStatus;
    [CanBeNull]
    public readonly string ErrorDetails;

    public StreamBinaryWriteResult(
        StreamBinaryWriteResultClass resultClass,
        HerculesStatus herculesStatus,
        [CanBeNull] string errorDetails
    )
    {
        ResultClass = resultClass;
        HerculesStatus = herculesStatus;
        ErrorDetails = errorDetails;
    }

    public override string ToString() =>
        $"{{ ResultClass = {ResultClass}, HerculesStatus = {HerculesStatus}, ErrorDetails = {ErrorDetails} }}";

    public static StreamBinaryWriteResult FromHerculesResult(HerculesResult herculesResult) =>
        new(herculesResult.Status switch
            {
                HerculesStatus.Success => StreamBinaryWriteResultClass.Ok,
                HerculesStatus.IncorrectRequest or
                    HerculesStatus.RequestTooLarge or
                    HerculesStatus.Unauthorized or
                    HerculesStatus.InsufficientPermissions or
                    HerculesStatus.StreamAlreadyExists or
                    HerculesStatus.TimelineAlreadyExists or
                    HerculesStatus.StreamNotFound or
                    HerculesStatus.TimelineNotFound => StreamBinaryWriteResultClass.NonRetryableError,
                _ => StreamBinaryWriteResultClass.RetryableError
            },
            herculesResult.Status,
            herculesResult.ErrorDetails
        );

    public static StreamBinaryWriteResult EmptyRequest =>
        new StreamBinaryWriteResult(StreamBinaryWriteResultClass.EmptyRequest, HerculesStatus.IncorrectRequest, null);

    public static StreamBinaryWriteResult Successful =>
        new StreamBinaryWriteResult(StreamBinaryWriteResultClass.Ok, HerculesStatus.Success, null);
}