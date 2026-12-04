using Ecommerce.Domain.Enums;
using Ecommerce.Domain.Exceptions;

namespace Ecommerce.Domain.Entities;

// One attempt to pay a purchase. A purchase may have several (expired PIX, refused card, another method)
public class Payment : BaseEntity, IAggregateRoot
{
    private Payment() { } // EF

    // The amount is frozen from the purchase total when the attempt starts
    public Payment(int purchaseId, EPaymentMethod method, decimal amount, DateTime createdAt)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(purchaseId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        PurchaseId = purchaseId;
        Method = method;
        Amount = amount;
        Status = EPaymentStatus.Pending;
        CreatedAt = createdAt;
    }

    public int PurchaseId { get; private set; }
    public EPaymentMethod Method { get; private set; }
    public decimal Amount { get; private set; }
    public EPaymentStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ConfirmedAt { get; private set; }

    // Id of the charge at the payment gateway, known only after the gateway creates it
    public string? ExternalId { get; private set; }

    public void AssignExternalId(string externalId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(externalId);

        if (ExternalId is not null)
            throw new InvalidOperationException($"Payment '{Id}' already has the external id '{ExternalId}'.");

        ExternalId = externalId;
    }

    public void Confirm(DateTime confirmedAt)
    {
        if (Status == EPaymentStatus.Confirmed)
            throw new DomainException(EDomainExceptionCode.PaymentAlreadyConfirmed, "Payment is already confirmed.");

        if (Status != EPaymentStatus.Pending)
            throw InvalidStatus("Only pending payments can be confirmed.");

        Status = EPaymentStatus.Confirmed;
        ConfirmedAt = confirmedAt;
    }

    public void Fail()
    {
        if (Status != EPaymentStatus.Pending)
            throw InvalidStatus("Only pending payments can fail.");

        Status = EPaymentStatus.Failed;
    }

    public void Expire()
    {
        if (Status != EPaymentStatus.Pending)
            throw InvalidStatus("Only pending payments can expire.");

        Status = EPaymentStatus.Expired;
    }

    public void Cancel()
    {
        if (Status == EPaymentStatus.Cancelled)
            throw new DomainException(EDomainExceptionCode.PaymentAlreadyCancelled, "Payment is already cancelled.");

        if (Status != EPaymentStatus.Pending)
            throw InvalidStatus("Only pending payments can be cancelled.");

        Status = EPaymentStatus.Cancelled;
    }

    // The current status goes in the details, so a single code still tells why the transition was refused
    private DomainException InvalidStatus(string message) =>
        new(EDomainExceptionCode.InvalidPaymentStatus, message, new { currentStatus = Status });
}
