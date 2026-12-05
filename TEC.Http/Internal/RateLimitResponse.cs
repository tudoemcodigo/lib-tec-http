using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Http;
using TEC.Core.Common.Results;
using TEC.Core.Common.Serialization;
using TEC.Core.Responses;

namespace TEC.Http.Internal;

/// <summary>Metadados JSON gerados em compilação do envelope de erro (compatível com Native AOT).</summary>
[JsonSerializable(typeof(ApiResponse))]
internal sealed partial class HttpJsonContext : JsonSerializerContext;

/// <summary>
/// Resposta 429 com <c>Retry-After</c> e <c>traceId</c>. Por padrão <c>application/problem+json</c> (RFC 9457); com
/// <see cref="TecErrorFormat.ApiResponse"/> (opt-in), o envelope <see cref="ApiResponse"/> do TEC.Core. O corpo nunca
/// inclui a chave de partição, o IP nem a identidade do cliente.
/// </summary>
internal static class RateLimitResponse
{
    internal const string ErrorCode = "http.rate_limit_exceeded";
    internal const string ProblemCode = "LIMITE_DE_REQUISICOES";
    internal const string ProblemType = "urn:tec:problema:limite-de-requisicoes";
    private const string ProblemTitle = "Muitas requisições";
    private const string ProblemContentType = "application/problem+json; charset=utf-8";
    private const string Message = "Limite de requisições excedido. Tente novamente mais tarde.";

    private static readonly JsonSerializerOptions JsonOptions = CreateOptions();

    public static Task WriteAsync(HttpContext context, RateLimitLease lease, int windowSeconds, TecErrorFormat format)
    {
        var response = context.Response;
        response.StatusCode = StatusCodes.Status429TooManyRequests;
        response.Headers.CacheControl = "no-store";

        // Sem a estimativa do limiter, a janela inteira é um valor seguro (nunca 0, que convidaria a repetir já)
        int retryAfter = lease.TryGetMetadata(MetadataName.RetryAfter, out TimeSpan wait)
            ? Math.Clamp((int)Math.Ceiling(wait.TotalSeconds), 1, windowSeconds)
            : windowSeconds;
        response.Headers.RetryAfter = retryAfter.ToString(CultureInfo.InvariantCulture);

        string traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;

        if (format == TecErrorFormat.ApiResponse)
        {
            var error = Error.TooManyRequests(ErrorCode, Message);
            var envelope = ApiResponse.Fail(StatusCodes.Status429TooManyRequests, Message, ApiError.FromError(error)) with
            {
                TraceId = traceId
            };

            var typeInfo = (JsonTypeInfo<ApiResponse>)JsonOptions.GetTypeInfo(typeof(ApiResponse));
            return response.WriteAsJsonAsync(envelope, typeInfo, "application/json; charset=utf-8", context.RequestAborted);
        }

        var problem = new ProblemBody
        {
            Type = ProblemType,
            Title = ProblemTitle,
            Status = StatusCodes.Status429TooManyRequests,
            Detail = Message,
            // Só o caminho (PathBase + Path): a query pode carregar dados do cliente e nunca é devolvida
            Instance = context.Request.PathBase.Add(context.Request.Path).Value,
            Codigo = ProblemCode,
            Erros = [new ProblemItem { Codigo = ProblemCode, Mensagem = Message }],
            TraceId = traceId
        };

        return response.WriteAsJsonAsync(problem, ProblemJsonContext.Default.ProblemBody, ProblemContentType, context.RequestAborted);
    }

    private static JsonSerializerOptions CreateOptions()
    {
        var options = JsonDefaults.CreateOptions(HttpJsonContext.Default);
        options.MakeReadOnly();
        return options;
    }
}
