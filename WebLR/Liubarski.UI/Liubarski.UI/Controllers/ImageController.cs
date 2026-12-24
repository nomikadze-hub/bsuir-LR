using Liubarski.UI.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Liubarski.UI.Controllers
{
    public class ImageController(UserManager<ApplicationUser> userManager) : Controller
    {
        public async Task<IActionResult> GetAvatar()
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            if (user.Avatar != null)
                return File(user.Avatar, "image/*");

            var imagePath = Path.Combine("Images", "default-profile-picture.png");
            return File(imagePath, "image/png");
        }
    }
}