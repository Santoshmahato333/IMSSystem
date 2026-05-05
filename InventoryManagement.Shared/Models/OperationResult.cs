namespace InventoryManagement.Shared.Models;

/// <summary>
/// Operation result for service layer operations
/// </summary>
public class OperationResult
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }
    
    public static OperationResult SuccessResult(string? message = null)
    {
        return new OperationResult { Success = true, Message = message };
    }
    
    public static OperationResult FailureResult(string message, List<string>? errors = null)
    {
        return new OperationResult { Success = false, Message = message, Errors = errors };
    }
}

/// <summary>
/// Operation result with data
/// </summary>
/// <typeparam name="T">Data type</typeparam>
public class OperationResult<T> : OperationResult
{
    public T? Data { get; set; }
    
    public static OperationResult<T> SuccessResult(T data, string? message = null)
    {
        return new OperationResult<T> { Success = true, Message = message, Data = data };
    }
    
    public new static OperationResult<T> FailureResult(string message, List<string>? errors = null)
    {
        return new OperationResult<T> { Success = false, Message = message, Errors = errors };
    }
}
