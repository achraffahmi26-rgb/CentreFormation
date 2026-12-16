using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Pages.Account;

public class AccessDeniedModel : PageModel
{
    public void OnGet()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
    }
}
