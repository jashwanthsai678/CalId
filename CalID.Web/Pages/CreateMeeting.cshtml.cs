using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CalID.Web.Services;

public class CreateMeetingModel : PageModel
{
    private readonly ApiService _api;

    public CreateMeetingModel(ApiService api)
    {
        _api = api;
    }

    [BindProperty] public string Name { get; set; }
    [BindProperty] public int Duration { get; set; }
    [BindProperty] public int Buffer { get; set; }

    public async Task<IActionResult> OnPost()
    {
        var token = HttpContext.Session.GetString("token");

        await _api.PostAsync("/meeting-types",
            new
            {
                Name,
                DurationMinutes = Duration,
                BufferMinutes = Buffer,
                UserId = 1
            }, token);

        return RedirectToPage("/Dashboard");
    }
}
