// Services/InvalidAttendanceException.cs  (new file)
namespace GymManagementSystem.Services;

public class InvalidAttendanceException(string message) : Exception(message);   // 400