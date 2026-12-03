namespace GymManagementSystem.Services;

// Thrown by services; controllers turn them into 404 / 409 responses.
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}
