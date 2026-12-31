using Microsoft.AspNetCore.Authorization;

namespace labapp.Areas.Admin.Controllers;

[Authorize(Policy = "AdminOnly")]
public class DashboardController
{
    
}