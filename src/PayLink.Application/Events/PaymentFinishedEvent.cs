namespace PayLink.Application.Events;

// Raised whenever a payment reaches an end state that customers are
// notified about. Carries just the id + status - whatever handles it
// loads the rest from the database, same as a real message would.
public record PaymentFinishedEvent(long PaymentId, string Status);
