using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace WebApp.Controllers;

[Authorize]
public class RoomController : CustomController
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    
    public RoomController(IMapper mapper, IConfiguration config) : base(mapper)
    { 
        var baseUrl = config["Daily:BaseUrl"];
        _apiKey = config["Daily:ApiKey"];

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl)
        };
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _apiKey);
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Start()
    {
        try
        {
            var roomBody = new
            {
                name = "e-learning-" + Guid.NewGuid().ToString("N"),
                properties = new
                {
                    enable_chat = true,
                    enable_screenshare = true,
                    enable_recording = "local"
                }
            };

            var json = JsonSerializer.Serialize(roomBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("rooms", content);
            
            if (!response.IsSuccessStatusCode)
            {
                NotifyError("Failed to create meeting room. Please try again.");
                return RedirectToAction("Index");
            }

            var result = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(result);
            var roomUrl = doc.RootElement.GetProperty("url").GetString();

            return RedirectToAction("Join", new { roomUrl });
        }
        catch (Exception)
        {
            NotifyError("An error occurred while creating the meeting room.");
            return RedirectToAction("Index");
        }
    }
    
    public IActionResult Join(string roomUrl)
    {
        if (string.IsNullOrEmpty(roomUrl))
        {
            NotifyError("Invalid meeting room URL.");
            return RedirectToAction("Index");
        }

        ViewBag.RoomUrl = roomUrl;
        return View();
    }
}