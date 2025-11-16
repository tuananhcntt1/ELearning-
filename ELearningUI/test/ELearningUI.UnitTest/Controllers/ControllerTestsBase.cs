using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc;
using WebApp;
using System.ComponentModel.DataAnnotations;

namespace ELearningUI.UnitTest.Controllers
{
    public abstract class ControllerTestBase<TController> where TController : Controller
    {
        protected TController Controller { get; set; }

        protected IMapper Mapper { get; private set; }

        protected ControllerTestBase(Func<IMapper, TController> controllerFactory)
        {
            // Set up AutoMapper (you can customize this)
            var config = new MapperConfiguration(cfg => {
                cfg.AddMaps(typeof(Program).Assembly); // Replace with your mapping profile assembly
            });
            Mapper = config.CreateMapper();

            // Create controller
            Controller = controllerFactory(Mapper);

            // Assign TempData
            var tempData = new TempDataDictionary(
                new DefaultHttpContext(),
                Mock.Of<ITempDataProvider>()
            );

            Controller.TempData = tempData;
        }

        protected void ValidateModel(object model)
        {
            var context = new ValidationContext(model, null, null);
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(model, context, results, true);

            foreach (var validationResult in results)
            {
                foreach (var memberName in validationResult.MemberNames)
                {
                    if (!string.IsNullOrEmpty(memberName))
                    {
                        (Controller as Controller)?.ModelState.AddModelError(memberName, validationResult.ErrorMessage!);
                    }
                }
            }
        }
    }
}
