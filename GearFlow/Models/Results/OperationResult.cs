// Результат операции сервиса.
namespace GearFlow.Models.Results;
public class OperationResult
{
    public bool Success { get; init; }
    public string? Error { get; init; }
    public static OperationResult Ok() => new() { Success = true };
    public static OperationResult Fail(string error) => new() { Success = false, Error = error };
}
