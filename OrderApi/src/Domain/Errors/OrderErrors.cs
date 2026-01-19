using Domain.Common;

namespace Domain.Errors;

/// <summary>
/// Domain errors related to Order aggregate.
/// Centralizes all error definitions for better maintainability.
/// </summary>
public static class OrderErrors
{
    public static readonly Error NotFound = new(
        "Order.NotFound",
        "Order was not found");

    public static readonly Error InvalidCustomerId = new(
        "Order.InvalidCustomerId",
        "Customer ID cannot be empty");

    public static readonly Error InvalidQuantity = new(
        "Order.InvalidQuantity",
        "Quantity must be greater than zero");

    public static readonly Error ItemNotFound = new(
        "Order.ItemNotFound",
        "Order item was not found");

    public static readonly Error CannotModifyNonPendingOrder = new(
        "Order.CannotModifyNonPendingOrder",
        "Cannot modify an order that is not in pending status");

    public static readonly Error CannotConfirmNonPendingOrder = new(
        "Order.CannotConfirmNonPendingOrder",
        "Only pending orders can be confirmed");

    public static readonly Error CannotConfirmEmptyOrder = new(
        "Order.CannotConfirmEmptyOrder",
        "Cannot confirm an order without items");

    public static readonly Error CannotCancelShippedOrder = new(
        "Order.CannotCancelShippedOrder",
        "Cannot cancel an order that has already been shipped");

    public static readonly Error OrderAlreadyCancelled = new(
        "Order.AlreadyCancelled",
        "Order has already been cancelled");

    public static readonly Error CannotShipUnconfirmedOrder = new(
        "Order.CannotShipUnconfirmedOrder",
        "Only confirmed orders can be shipped");
}
