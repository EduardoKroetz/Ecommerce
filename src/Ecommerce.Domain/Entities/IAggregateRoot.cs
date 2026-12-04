namespace Ecommerce.Domain.Entities;

// Marks the root of an aggregate: the only entity with a repository, referenced by id from other aggregates
// (domain-model.md, ADR 0018)
public interface IAggregateRoot;
