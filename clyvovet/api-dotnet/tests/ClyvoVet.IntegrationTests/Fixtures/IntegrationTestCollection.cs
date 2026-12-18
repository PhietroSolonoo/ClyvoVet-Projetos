namespace ClyvoVet.IntegrationTests.Fixtures;

/// <summary>Collection Fixture: compartilha uma única instância da API + banco InMemory entre todas as classes de teste de integração.</summary>
[CollectionDefinition("Integration Tests")]
public class IntegrationTestCollection : ICollectionFixture<CustomWebApplicationFactory>;
