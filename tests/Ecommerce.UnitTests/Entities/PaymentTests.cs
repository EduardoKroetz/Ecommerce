using Ecommerce.Domain.Exceptions;

namespace Ecommerce.UnitTests.Entities;

public class PaymentTests
{
    [Fact]
    public void Create_StartsPending()
    {
        var payment = PaymentTestData.Create();

        Assert.Equal(EPaymentStatus.Pending, payment.Status);
    }

    [Fact]
    public void Create_KeepsPurchaseIdMethodAmountAndCreatedAt()
    {
        var createdAt = new DateTime(2026, 1, 15, 10, 30, 0, DateTimeKind.Utc);

        var payment = PaymentTestData.Create(purchaseId: 7, method: EPaymentMethod.Boleto, amount: 59.9m, createdAt: createdAt);

        Assert.Equal(7, payment.PurchaseId);
        Assert.Equal(EPaymentMethod.Boleto, payment.Method);
        Assert.Equal(59.9m, payment.Amount);
        Assert.Equal(createdAt, payment.CreatedAt);
    }

    [Fact]
    public void Create_StartsWithoutExternalIdAndConfirmationDate()
    {
        var payment = PaymentTestData.Create();

        Assert.Null(payment.ExternalId);
        Assert.Null(payment.ConfirmedAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WithInvalidPurchaseId_Throws(int purchaseId) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PaymentTestData.Create(purchaseId: purchaseId));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WithNonPositiveAmount_Throws(decimal amount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PaymentTestData.Create(amount: amount));

    [Fact]
    public void AssignExternalId_KeepsTheId()
    {
        var payment = PaymentTestData.Create();

        payment.AssignExternalId("pay_123");

        Assert.Equal("pay_123", payment.ExternalId);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void AssignExternalId_WithBlankId_Throws(string externalId)
    {
        var payment = PaymentTestData.Create();

        Assert.Throws<ArgumentException>(() => payment.AssignExternalId(externalId));
        Assert.Null(payment.ExternalId);
    }

    [Fact]
    public void AssignExternalId_WhenAlreadyAssigned_Throws()
    {
        var payment = PaymentTestData.Create();
        payment.AssignExternalId("pay_123");

        Assert.Throws<InvalidOperationException>(() => payment.AssignExternalId("pay_456"));
        Assert.Equal("pay_123", payment.ExternalId);
    }

    [Fact]
    public void Confirm_WhenPending_MovesToConfirmed()
    {
        var payment = PaymentTestData.Create();

        payment.Confirm(default);

        Assert.Equal(EPaymentStatus.Confirmed, payment.Status);
    }

    [Fact]
    public void Confirm_KeepsConfirmationDate()
    {
        var payment = PaymentTestData.Create();
        var confirmedAt = new DateTime(2026, 1, 15, 10, 30, 0, DateTimeKind.Utc);

        payment.Confirm(confirmedAt);

        Assert.Equal(confirmedAt, payment.ConfirmedAt);
    }

    [Fact]
    public void Confirm_WhenAlreadyConfirmed_IsRejected()
    {
        var payment = PaymentTestData.CreateWithStatus(EPaymentStatus.Confirmed);

        var exception = Assert.Throws<DomainException>(() => payment.Confirm(default));
        Assert.Equal(EDomainExceptionCode.PaymentAlreadyConfirmed, exception.Code);
        Assert.Equal(EPaymentStatus.Confirmed, payment.Status);
    }

    [Theory]
    [InlineData(EPaymentStatus.Failed)]
    [InlineData(EPaymentStatus.Expired)]
    [InlineData(EPaymentStatus.Cancelled)]
    public void Confirm_WhenNotPending_IsRejected(EPaymentStatus status)
    {
        var payment = PaymentTestData.CreateWithStatus(status);

        var exception = Assert.Throws<DomainException>(() => payment.Confirm(default));
        Assert.Equal(EDomainExceptionCode.InvalidPaymentStatus, exception.Code);
        Assert.Equivalent(new { currentStatus = status }, exception.Details);
        Assert.Equal(status, payment.Status);
    }

    [Fact]
    public void Fail_WhenPending_MovesToFailed()
    {
        var payment = PaymentTestData.Create();

        payment.Fail();

        Assert.Equal(EPaymentStatus.Failed, payment.Status);
    }

    [Theory]
    [InlineData(EPaymentStatus.Confirmed)]
    [InlineData(EPaymentStatus.Failed)]
    [InlineData(EPaymentStatus.Expired)]
    [InlineData(EPaymentStatus.Cancelled)]
    public void Fail_WhenNotPending_IsRejected(EPaymentStatus status)
    {
        var payment = PaymentTestData.CreateWithStatus(status);

        var exception = Assert.Throws<DomainException>(payment.Fail);
        Assert.Equal(EDomainExceptionCode.InvalidPaymentStatus, exception.Code);
        Assert.Equivalent(new { currentStatus = status }, exception.Details);
        Assert.Equal(status, payment.Status);
    }

    [Fact]
    public void Expire_WhenPending_MovesToExpired()
    {
        var payment = PaymentTestData.Create();

        payment.Expire();

        Assert.Equal(EPaymentStatus.Expired, payment.Status);
    }

    [Theory]
    [InlineData(EPaymentStatus.Confirmed)]
    [InlineData(EPaymentStatus.Failed)]
    [InlineData(EPaymentStatus.Expired)]
    [InlineData(EPaymentStatus.Cancelled)]
    public void Expire_WhenNotPending_IsRejected(EPaymentStatus status)
    {
        var payment = PaymentTestData.CreateWithStatus(status);

        var exception = Assert.Throws<DomainException>(payment.Expire);
        Assert.Equal(EDomainExceptionCode.InvalidPaymentStatus, exception.Code);
        Assert.Equivalent(new { currentStatus = status }, exception.Details);
        Assert.Equal(status, payment.Status);
    }

    [Fact]
    public void Cancel_WhenPending_MovesToCancelled()
    {
        var payment = PaymentTestData.Create();

        payment.Cancel();

        Assert.Equal(EPaymentStatus.Cancelled, payment.Status);
    }

    [Fact]
    public void Cancel_WhenAlreadyCancelled_IsRejected()
    {
        var payment = PaymentTestData.CreateWithStatus(EPaymentStatus.Cancelled);

        var exception = Assert.Throws<DomainException>(payment.Cancel);
        Assert.Equal(EDomainExceptionCode.PaymentAlreadyCancelled, exception.Code);
        Assert.Equal(EPaymentStatus.Cancelled, payment.Status);
    }

    [Theory]
    [InlineData(EPaymentStatus.Confirmed)]
    [InlineData(EPaymentStatus.Failed)]
    [InlineData(EPaymentStatus.Expired)]
    public void Cancel_WhenNotPending_IsRejected(EPaymentStatus status)
    {
        var payment = PaymentTestData.CreateWithStatus(status);

        var exception = Assert.Throws<DomainException>(payment.Cancel);
        Assert.Equal(EDomainExceptionCode.InvalidPaymentStatus, exception.Code);
        Assert.Equivalent(new { currentStatus = status }, exception.Details);
        Assert.Equal(status, payment.Status);
    }
}
