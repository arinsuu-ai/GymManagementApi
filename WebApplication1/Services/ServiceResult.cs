namespace GymManagementSystem.Api.Services;

public enum ServiceStatus { Ok, BadRequest, NotFound, Conflict }

public class ServiceResult<T>
{
    public ServiceStatus Status { get; private init; }
    public T? Data { get; private init; }
    public string? Message { get; private init; }

    public bool IsSuccess => Status == ServiceStatus.Ok;

    public static ServiceResult<T> Ok(T data) => new() { Status = ServiceStatus.Ok, Data = data };
    public static ServiceResult<T> BadRequest(string message) => new() { Status = ServiceStatus.BadRequest, Message = message };
    public static ServiceResult<T> NotFound(string message) => new() { Status = ServiceStatus.NotFound, Message = message };
    public static ServiceResult<T> Conflict(string message) => new() { Status = ServiceStatus.Conflict, Message = message };
}
