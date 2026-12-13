using Serilog.Formatting;
using Serilog.Templates;

namespace MovnyiMist.Api.Logging;

public static class JsonLog
{
    // Один рядок JSON на подію: час (UTC), рівень, повідомлення, traceId, виняток зі стеком викликів і всі властивості.
    private const string Json =
        "{ {timestamp: UtcDateTime(@t), level: @l, message: @m, traceId: @tr, spanId: @sp, exception: @x, ..rest()} }";

    /// <summary>
    /// У Development рядки WARN підсвічуються жовтим, ERROR/FATAL — червоним, щоб їх було видно в терміналі.
    /// У Production (Docker, хостинг) виводиться чистий JSON без кольорових кодів.
    /// </summary>
    public static ITextFormatter Create(bool colorByLevel) => colorByLevel
        ? new ExpressionTemplate(
            "{#if @l = 'Error' or @l = 'Fatal'}\u001b[1;31m{#else if @l = 'Warning'}\u001b[33m{#end}" + Json + "\u001b[0m\n")
        : new ExpressionTemplate(Json + "\n");
}
