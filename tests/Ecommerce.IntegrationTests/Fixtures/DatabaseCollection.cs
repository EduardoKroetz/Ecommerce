using System.Diagnostics.CodeAnalysis;

namespace Ecommerce.IntegrationTests.Fixtures;

// Every class in this collection shares the fixture and runs sequentially: the database is reset before each test
[CollectionDefinition(Name)]
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "xUnit names collection definitions with the Collection suffix")]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    public const string Name = "Database";
}
