namespace PresupuestoMaestro.Application.Common;

/// <summary>
/// Resultado tipado para que los casos de uso comuniquen fallas de negocio
/// sin lanzar excepciones por flujo normal.
/// </summary>
public class Result<T>
{
    public bool Success { get; private init; }
    public T? Value { get; private init; }
    public string? Error { get; private init; }

    public static Result<T> Ok(T value) => new() { Success = true, Value = value };
    public static Result<T> Fail(string error) => new() { Success = false, Error = error };
}
