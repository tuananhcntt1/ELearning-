using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.Exceptions.ApiClient;

namespace WebApp.Controllers
{
    /// <summary>
    /// Base class for all controllers in this app.
    /// </summary>
    public abstract class CustomController : Controller
    {
        protected IMapper _mapper;

        public CustomController(IMapper mapper)
        {
            _mapper = mapper;
        }

        /// <summary>
        /// Display success message toast.
        /// </summary>
        /// <param name="message">Message content</param>
        protected void NotifySuccess(string message)
        {
            TempData["Success"] = message;
        }

        /// <summary>
        /// Display error message toast.
        /// </summary>
        /// <param name="message">Message content</param>
        protected void NotifyError(string message)
        {
            TempData["Error"] = message;
        }

        /// <summary>
        /// Display ApiHttpException's message and errors as toast and model validation errors.
        /// </summary>
        /// <param name="exception">Exception</param>
        /// <param name="toastPrefix">Prefix for the toast message (e.g. explaining which operation has failed)</param>
        protected void NotifyError(ApiHttpException exception, string? toastPrefix = null)
        {
            string toastMessage = toastPrefix is not null ? $"{toastPrefix} {exception.Message}" : exception.Message;

            NotifyError(exception.Errors, toastMessage);
        }

        /// <summary>
        /// Display error message toast and model validation errors.
        /// </summary>
        /// <param name="modelErrors">Model validation errors</param>
        /// <param name="toastMessage">Toast message content</param>
        protected void NotifyError(IDictionary<string, List<string>> modelErrors, string toastMessage)
        {
            NotifyError(toastMessage);

            foreach (string field in modelErrors.Keys)
            {
                DisplayModelFieldError(field, modelErrors[field]);
            }
        }

        /// <summary>
        /// Display validation errors for a model field.
        /// </summary>
        /// <param name="field">Model field name</param>
        /// <param name="errors">Validation errors</param>
        protected void DisplayModelFieldError(string field, IEnumerable<string> errors)
        {
            var fieldErrorMessageBuilder = new StringBuilder();

            foreach (string errorMessage in errors)
            {
                fieldErrorMessageBuilder.AppendLine(errorMessage);
            }

            string fieldErrorMessage = fieldErrorMessageBuilder.ToString();
            ModelState.AddModelError(field, fieldErrorMessage);
        }
    }
}
