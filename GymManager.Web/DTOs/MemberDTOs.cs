namespace GymManager.Web.DTOs
{
    public record CreateMemberRequest(string FirstName, string LastName, string Email);

    public record MemberResponse(Guid Id, string FirstName, string LastName, string Email, DateTime RegistrationDate);

    public record ActivateSubscriptionRequest(string PlanType); 
}