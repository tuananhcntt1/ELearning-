using ELearningUI.UnitTest.TestUtils;

[CollectionDefinition("WireMock Collection")]
public class WireMockTestCollection : ICollectionFixture<WireMockFixture>
{
    // This class has no code, and is never created. Its purpose is just
    // to be the anchor for [CollectionDefinition] so multiple test classes
    // can share the same fixture.
}