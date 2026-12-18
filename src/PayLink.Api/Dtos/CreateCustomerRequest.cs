namespace PayLink.Api.Dtos;

// What the caller sends us to create a customer.
// We do not let them set Id, IsBlocked or BlockedUntil - that is not their decision to make.
public class CreateCustomerRequest
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
}
