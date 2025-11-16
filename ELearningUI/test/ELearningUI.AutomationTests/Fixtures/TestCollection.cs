namespace ELearningUI.AutomationTests.Fixtures;
[CollectionDefinition("Visitor Tests")]
public class VisitorTestCollection : ICollectionFixture<BaseUserFixture> { }

[CollectionDefinition("Registered User Tests")]
public class RegisteredUserTestCollection : ICollectionFixture<RegisteredUserFixture> { }

[CollectionDefinition("Logged In User Tests")]
public class LoggedInUserTestCollection : ICollectionFixture<LoggedInUserFixture> { }

[CollectionDefinition("Admin Tests")]
public class AdminTestCollection : ICollectionFixture<AdminFixture> { }