using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTOs.Contact;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;

namespace WebApp.Controllers
{
    public class ContactsController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;

        public ContactsController(IELearningApiClient eLearningApiClient, IMapper _mapper)
            : base(_mapper)
        {
            _eLearningApiClient = eLearningApiClient;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(ContactDto contact)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", contact);
            }
            try
            {
                await _eLearningApiClient.SubmitContact(contact);
                NotifySuccess("Submit successfully.");
            }
            catch (ApiBadRequestException exception)
            {
                NotifyError(exception.Message);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
