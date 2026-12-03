// Exceptions/TrainerExceptions.cs
namespace GymManagementSystem.Exceptions;

public class TrainerNotFoundException(string message) : Exception(message);   // 404
public class TrainerConflictException(string message) : Exception(message);   // 409