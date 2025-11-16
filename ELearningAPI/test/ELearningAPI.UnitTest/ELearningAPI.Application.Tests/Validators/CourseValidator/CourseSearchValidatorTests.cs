using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Validators;
using FluentValidation.TestHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Validators.CourseValidator;

public class CourseSearchValidatorTests
{
    private readonly CourseSearchValidator _validator;

    public CourseSearchValidatorTests()
    {
        _validator = new CourseSearchValidator();
    }

    private CourseSearchDto GetValidDto() => new CourseSearchDto
    {
        PageSize = 10,
        CurrentPage = 1
    };

    [Fact]
    public void SearchValidator_ValidSearch_NoError()
    {
        var dto = GetValidDto();

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void SearchValidator_PageSize0_PageSizeError()
    {
        var dto = GetValidDto();
        dto.PageSize = 0;

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.PageSize)
              .WithErrorMessage("PageSize must be greater than 0.");
    }

    [Fact]
    public void SearchValidator_NegativePageSize_PageSizeError()
    {
        var dto = GetValidDto();
        dto.PageSize = -5;

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.PageSize)
              .WithErrorMessage("PageSize must be greater than 0.");
    }

    [Fact]
    public void SearchValidator_CurrentPage0_CurrentPageError()
    {
        var dto = GetValidDto();
        dto.CurrentPage = 0;

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.CurrentPage)
              .WithErrorMessage("CurrentPage must be greater than 0.");
    }

    [Fact]
    public void SearchValidator_NegativeCurrentPage_CurrentPageError()
    {
        var dto = GetValidDto();
        dto.CurrentPage = -1;

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.CurrentPage)
              .WithErrorMessage("CurrentPage must be greater than 0.");
    }

}
