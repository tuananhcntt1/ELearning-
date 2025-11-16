using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.Common;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Common
{
    public class FilterHelperTests
    {
        private readonly List<TestEntity> _data = new()
    {
        new TestEntity { Id = 1, Name = "B" },
        new TestEntity { Id = 2, Name = "A" },
        new TestEntity { Id = 3, Name = "C" }
    };

        private IQueryable<TestEntity> GetQueryableData() => _data.AsQueryable();

        // --- ApplySorting Tests ---

        [Fact]
        public void ApplySorting_Should_Return_Original_When_OrderBy_Is_Null()
        {
            var query = GetQueryableData();
            var result = query.ApplySorting(null, false);
            Assert.Equal(query, result);
        }

        [Fact]
        public void ApplySorting_Should_Return_Original_When_OrderBy_Is_Whitespace()
        {
            var query = GetQueryableData();
            var result = query.ApplySorting("   ", true);
            Assert.Equal(query, result);
        }

        [Fact]
        public void ApplySorting_Should_Return_Original_When_Property_Not_Found()
        {
            var query = GetQueryableData();
            var result = query.ApplySorting("NonExistentProperty", false);
            Assert.Equal(query, result);
        }

        [Fact]
        public void ApplySorting_Should_Sort_By_Name_Ascending()
        {
            var query = GetQueryableData();
            var result = query.ApplySorting("Name", false).ToList();
            var expected = _data.OrderBy(x => x.Name).ToList();

            Assert.Equal(expected.Select(x => x.Name), result.Select(x => x.Name));
        }

        [Fact]
        public void ApplySorting_Should_Sort_By_Id_Descending()
        {
            var query = GetQueryableData();
            var result = query.ApplySorting("Id", true).ToList();
            var expected = _data.OrderByDescending(x => x.Id).ToList();

            Assert.Equal(expected.Select(x => x.Id), result.Select(x => x.Id));
        }

        // --- ApplyPagination Tests ---

        [Fact]
        public void ApplyPagination_Should_Skip_0_And_Take_PageSize()
        {
            var query = GetQueryableData();
            var result = query.ApplyPagination(1, 2).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal(_data.Take(2).Select(x => x.Id), result.Select(x => x.Id));
        }

        [Fact]
        public void ApplyPagination_Should_Skip_And_Take_Correct_Page()
        {
            var query = GetQueryableData();
            var result = query.ApplyPagination(2, 2).ToList();

            Assert.Single(result);
            Assert.Equal(3, result.First().Id);
        }
    }

    public class TestEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
    }
}
