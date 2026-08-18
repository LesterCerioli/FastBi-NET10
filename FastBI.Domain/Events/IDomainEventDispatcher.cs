using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace FastBI.Domain.Events;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(DomainEvent domainEvent, CancellationToken cancellationToken = default);
    Task DispatchAsync(IEnumerable<DomainEvent> domainEvents, CancellationToken cancellationToken = default);
}