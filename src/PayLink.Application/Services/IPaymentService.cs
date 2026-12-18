using PayLink.Domain.Entities;

namespace PayLink.Application.Services;

public interface IPaymentService
{
    Task<Payment> PayAsync(int customerId, int serviceId, decimal amountDue, int? agentId, string idempotencyKey, string billerInput);

    // For billers that confirm later by callback instead of in the same request
    // (TopUpNet - FR per section 2.4). A duplicate callback on an already
    // finished payment is ignored, not reprocessed (hard case 6).
    Task<Payment> HandleCallbackAsync(long paymentId, bool success, string? reference, string? reason);

    // FR-27: refund a payment that already completed.
    Task<Payment> RefundCompletedPaymentAsync(long paymentId, string reason);

    // FR-13: re-query the biller for a payment stuck as Unknown after a
    // timeout. Gives up and fails/refunds after 3 attempts.
    Task<Payment> RetryUnknownPaymentAsync(long paymentId);
}
