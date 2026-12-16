namespace Vostok.Hercules.Consumers;

public enum StreamBinaryWriteResultClass
{
    EmptyRequest,
    Ok,
    RetryableError,
    NonRetryableError
}