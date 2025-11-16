using Xunit.Abstractions;
using Xunit.Sdk;

namespace ELearningUI.UnitTest.TestUtils
{
    public class SequentialOrderer : ITestCaseOrderer
    {
        public IEnumerable<TTestCase> OrderTestCases<TTestCase>(IEnumerable<TTestCase> testCases)
            where TTestCase : ITestCase
        {
            // Order by method name, which matches "Test1_", "Test2_", etc.
            return testCases.OrderBy(tc => tc.TestMethod.Method.Name);
        }
    }
}
