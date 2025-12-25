using Microsoft.AspNetCore.Mvc.RazorPages;
using CalID.Web.Services;

public class BookingsModel : PageModel
{
    private readonly ApiService _api;

    public List<Booking> Bookings { get; set; }

    public BookingsModel(ApiService api)
    {
        _api = api;
    }

    public async Task OnGet()
    {
        Bookings = await _api.GetAsync<List<Booking>>("/bookings");
    }
}

public class Booking
{
    public string VisitorEmail { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}
