namespace Contracts;

public abstract record IntegrationEvent(Guid MessageId, Guid CorrelationId, DateTime OccurredUtc);

public sealed record OrderCreatedEvent(
  Guid MessageId,
  Guid CorrelationId,
  DateTime OccurredUtc,
  Guid OrderId,
  Guid CustomerId,
  decimal TotalAmount
) : IntegrationEvent(MessageId, CorrelationId, OccurredUtc);

public sealed record StockReserveRequestedEvent(
  Guid MessageId,
  Guid CorrelationId,
  DateTime OccurredUtc,
  Guid OrderId,
  IReadOnlyList<StockItem> Items
) : IntegrationEvent(MessageId, CorrelationId, OccurredUtc);

public sealed record StockReservedEvent(
  Guid MessageId,
  Guid CorrelationId,
  DateTime OccurredUtc,
  Guid OrderId
) : IntegrationEvent(MessageId, CorrelationId, OccurredUtc);

public sealed record StockReservationFailedEvent(
  Guid MessageId,
  Guid CorrelationId,
  DateTime OccurredUtc,
  Guid OrderId,
  string Reason
) : IntegrationEvent(MessageId, CorrelationId, OccurredUtc);

public sealed record PaymentRequestedEvent(
  Guid MessageId,
  Guid CorrelationId,
  DateTime OccurredUtc,
  Guid OrderId,
  Guid CustomerId,
  decimal Amount
) : IntegrationEvent(MessageId, CorrelationId, OccurredUtc);

public sealed record PaymentSucceededEvent(
  Guid MessageId,
  Guid CorrelationId,
  DateTime OccurredUtc,
  Guid OrderId,
  string PaymentReference
) : IntegrationEvent(MessageId, CorrelationId, OccurredUtc);

public sealed record PaymentFailedEvent(
  Guid MessageId,
  Guid CorrelationId,
  DateTime OccurredUtc,
  Guid OrderId,
  string Reason
) : IntegrationEvent(MessageId, CorrelationId, OccurredUtc);

public sealed record ReleaseStockRequestedEvent(
  Guid MessageId,
  Guid CorrelationId,
  DateTime OccurredUtc,
  Guid OrderId,
  IReadOnlyList<StockItem> Items
) : IntegrationEvent(MessageId, CorrelationId, OccurredUtc);

public sealed record StockReleasedEvent(
  Guid MessageId,
  Guid CorrelationId,
  DateTime OccurredUtc,
  Guid OrderId
) : IntegrationEvent(MessageId, CorrelationId, OccurredUtc);

public sealed record OrderCompletedEvent(
  Guid MessageId,
  Guid CorrelationId,
  DateTime OccurredUtc,
  Guid OrderId
) : IntegrationEvent(MessageId, CorrelationId, OccurredUtc);

public sealed record StockItem(Guid ProductId, int Quantity);
