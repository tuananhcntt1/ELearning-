using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.Common;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Common
{
    public class DataTimeHelperTests
    {
        [Theory]
        [InlineData(null, false)] // null DOB
        public void IsValidAge_ShouldReturnFalse_ForNull(DateTime? dob, bool expected)
        {
            // Act
            var result = dob.IsValidAge();

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void IsValidAge_ShouldReturnFalse_ForTooYoung()
        {
            var dob = DateTime.UtcNow.AddYears(-4); // Age: 4
            var result = ((DateTime?)dob).IsValidAge();
            Assert.False(result);
        }

        [Fact]
        public void IsValidAge_ShouldReturnFalse_ForTooOld()
        {
            var dob = DateTime.UtcNow.AddYears(-121); // Age: 121
            var result = ((DateTime?)dob).IsValidAge();
            Assert.False(result);
        }

        [Fact]
        public void IsValidAge_ShouldReturnTrue_ForMinAge()
        {
            var dob = DateTime.UtcNow.AddYears(-5); // Age: 5
            var result = ((DateTime?)dob).IsValidAge();
            Assert.True(result);
        }

        [Fact]
        public void IsValidAge_ShouldReturnTrue_ForMaxAge()
        {
            var dob = DateTime.UtcNow.AddYears(-120); // Age: 120
            var result = ((DateTime?)dob).IsValidAge();
            Assert.True(result);
        }

        [Fact]
        public void IsValidAge_ShouldAccountForBirthDateNotYetPassedThisYear()
        {
            var today = DateTime.UtcNow.Date;
            var dob = today.AddYears(-10).AddDays(1); // Birthday not yet reached this year

            var result = ((DateTime?)dob).IsValidAge();
            Assert.True(result); // Age will be 9, which is still >= 5
        }

        [Fact]
        public void GetAgeValidationMessage_ShouldReturnExpectedMessage()
        {
            var message = DateTimeHelper.GetAgeValidationMessage();
            Assert.Equal("Age must be between 5 and 120 years old.", message);
        }
    }
}
