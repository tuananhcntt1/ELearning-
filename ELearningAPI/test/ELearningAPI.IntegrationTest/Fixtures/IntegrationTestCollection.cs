using ELearningAPI.IntegrationTest.Fixtures;

[CollectionDefinition("Seeded DB Collection", DisableParallelization = true)]
public class SeededDbCollection : ICollectionFixture<TestDatabaseFixture>
{
    // This class has no code, and is never created. Its purpose is just
    // to be the anchor for [CollectionDefinition] so multiple test classes
    // can share the same fixture.
}

[CollectionDefinition("ReadOnly DB Collection", DisableParallelization = false)]
public class UnseededDbCollection : ICollectionFixture<TestSeededDatabaseFixture>
{
    // This class has no code, and is never created. Its purpose is just
    // to be the anchor for [CollectionDefinition] so multiple test classes
    // can share the same fixture.
}

