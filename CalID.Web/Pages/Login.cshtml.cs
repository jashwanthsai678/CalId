using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CalID.Web.Services;

public class LoginModel : PageModel
{
    private readonly ApiService _api;

    public LoginModel(ApiService api)
    {
        _api = api;
    }

    [BindProperty] public string Email { get; set; }
    [BindProperty] public string Password { get; set; }
    public string Error { get; set; }

    public async Task<IActionResult> OnPost()
    {
        var response = await _api.PostAsync("/auth/login",
            new { Email, Password });

        if (!response.IsSuccessStatusCode)
        {
            Error = "Invalid login";
            return Page();
        }

        var json = await response.Content.ReadAsStringAsync();
        HttpContext.Session.SetString("token", json);

        return RedirectToPage("/Dashboard");
    }
}
