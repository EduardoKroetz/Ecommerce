namespace Ecommerce.UnitTests.TestData;

public static class PaymentTestData
{
    public static Payment Create(
        int purchaseId = 10,
        EPaymentMethod method = EPaymentMethod.PIX,
        decimal amount = 100.0m,
        DateTime createdAt = default) =>
        new(purchaseId, method, amount, createdAt);

    // Reaches the status through the public transitions
    public static Payment CreateWithStatus(EPaymentStatus status)
    {
        var payment = Create();

        switch (status)
        {
            case EPaymentStatus.Pending:
                break;
            case EPaymentStatus.Confirmed:
                payment.Confirm(default);
                break;
            case EPaymentStatus.Failed:
                payment.Fail();
                break;
            case EPaymentStatus.Expired:
                payment.Expire();
                break;
            case EPaymentStatus.Cancelled:
                payment.Cancel();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(status), status, null);
        }

        return payment;
    }
}
