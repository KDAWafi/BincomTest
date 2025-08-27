using BincomTest.Models;
using Microsoft.AspNetCore.Mvc;

namespace BincomTest.Controllers
{
    public class UserController : Controller
    {
        private readonly Context _context;
        private readonly IWebHostEnvironment _env;

        public UserController(Context context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            var user = _context.User.ToList();
            return View(user);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(User user)
        {
            user.ImageFile = ProcessImage(user.ImageForm);
            _context.User.Add(user);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public string? ProcessImage(IFormFile imageFile)
        {

            var _uploadPath = Path.Combine(_env.WebRootPath, "uploads");

            if (imageFile == null || imageFile.Length == 0)
                return null;

            if (!Directory.Exists(_uploadPath))
                Directory.CreateDirectory(_uploadPath); var uniqueFileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(_uploadPath, uniqueFileName);

            using var stream = new FileStream(filePath, FileMode.Create);


            imageFile.CopyTo(stream);

            return uniqueFileName;
        }


        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var user = _context.User.Find(id);
            return View(user);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(User user)
        {
            user.ImageFile = ProcessImage(user.ImageForm);
            _context.User.Update(user);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var user = _context.User.Find(id);
            _context.User.Remove(user);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));

        }
    }
}
