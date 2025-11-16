using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.Areas.Admin.Controllers;
using WebApp.Interfaces;

namespace ELearningUI.UnitTest.AdminControllers.helpers
{
    public class TestableLessonMaterialController : LessonMaterialController
    {
        private readonly HttpClient _client;

        public TestableLessonMaterialController(
            IELearningApiClient api,
            IMapper mapper,
            HttpClient client
        ) : base(api, mapper)
        {
            _client = client;
        }

        public override async Task<IActionResult> OnGetDownloadFile(string fileUrl)
        {
            var response = await _client.GetAsync(fileUrl);
            response.EnsureSuccessStatusCode();

            var fileBytes = await response.Content.ReadAsByteArrayAsync();
            var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
            var fileName = Path.GetFileName(new Uri(fileUrl).AbsolutePath);

            return File(fileBytes, contentType, fileName);
        }
    }

}
