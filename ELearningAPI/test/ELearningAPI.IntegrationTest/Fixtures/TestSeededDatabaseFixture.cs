namespace ELearningAPI.IntegrationTest.Fixtures
{
    public class TestSeededDatabaseFixture : BaseFixture
    {
        protected override string dbName => "ELearningDb_TestReadOnly";

        private static bool _isSeeded = false;
        private static readonly object _lock = new();
        public TestSeededDatabaseFixture()
        : base()
        {
            // Ensure seeding only runs once
            lock (_lock)
            {
                if (!_isSeeded)
                {
                    ExecuteSqlSeedScript(); // or SeedDbConte
                                            // xtData()
                    _isSeeded = true;
                }
            }
        }
    }
}
