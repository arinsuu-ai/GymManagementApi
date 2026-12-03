// Exceptions/MembershipPlanExceptions.cs
namespace GymManagementSystem.Exceptions;

public class PlanValidationException(string message) : Exception(message);   // 400
public class PlanNotFoundException(string message) : Exception(message);     // 404
public class PlanConflictException(string message) : Exception(message);     // 409 