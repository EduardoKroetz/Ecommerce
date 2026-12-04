namespace Ecommerce.Domain.Exceptions;

public class DomainException(EDomainExceptionCode code, string message, object? details = null) : Exception(message)
{
    public EDomainExceptionCode Code { get; set; } = code;
    public object? Details { get; set; } = details;
}

public enum EDomainExceptionCode
{
    CartNotFound,
    CartEmpty,
    InsufficientStock,
    OrderNotFound,
    OrderAlreadyCancelled,
    InvalidOrderStatus,
    PurchaseAlreadyCancelled,
    PurchaseAlreadyPaid,
    InvalidPurchaseStatus,
    CartItemQuantityExceeded,
    InvalidCartItemQuantity,
    CartItemNotFound,
    OrderWithoutItems,
    PurchaseWithoutOrders,
    PurchaseDuplicateSellerOrders,
    PurchaseWithOrderNotAwaitingPayment,
    ProductNameInvalid,
    ProductDescriptionTooLong,
    ProductPriceInvalid,
    ProductStockInvalid,
    ProductCategoryNotAssociated,
    InvalidOrderItemQuantity,
    OrderWithDuplicatedItems,
    PaymentAlreadyConfirmed,
    PaymentAlreadyCancelled,
    InvalidPaymentStatus
}
