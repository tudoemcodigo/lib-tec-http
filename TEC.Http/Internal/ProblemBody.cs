using System.Text.Json.Serialization;

namespace TEC.Http.Internal;

/// <summary>
/// Corpo <c>application/problem+json</c> (RFC 9457) com as extensões do ecossistema TEC (<c>codigo</c>, <c>erros</c>,
/// <c>traceId</c>). O formato é idêntico ao dos demais componentes TEC: camelCase, nulos omitidos.
/// </summary>
internal sealed class ProblemBody
{
    public required string Type { get; init; }
    public required string Title { get; init; }
    public required int Status { get; init; }
    public required string Detail { get; init; }
    public string? Instance { get; init; }
    public required string Codigo { get; init; }
    public IReadOnlyList<ProblemItem>? Erros { get; init; }
    public string? TraceId { get; init; }
}

/// <summary>Item de <c>erros</c>.</summary>
internal sealed class ProblemItem
{
    public required string Codigo { get; init; }
    public required string Mensagem { get; init; }
    public string? Campo { get; init; }
}

/// <summary>Metadados JSON gerados em compilação do problem+json (compatível com Native AOT).</summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(ProblemBody))]
internal sealed partial class ProblemJsonContext : JsonSerializerContext;
