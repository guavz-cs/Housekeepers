using Housekeepers.Data;
using Housekeepers.DTOs;
using Housekeepers.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Housekeepers.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        private const long MaxFileSize = 5 * 1024 * 1024; //5MB
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" }; //allowed file extensions


        public HomeController(ILogger<HomeController> logger, AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _logger = logger;
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            ViewBag.RegisterDto = new HousekeeperRegistrationDto();
            return View();
        }

        //POST: Home/Index
        [HttpPost]
        public IActionResult Index(string serviceType, string location, string available)
        {
            return RedirectToAction("Browse", new
            {
                serviceType = serviceType,
                search = location,
                isAvailable = available
            });
        }

        // GET: Home/Browse
        public async Task<IActionResult> Browse(string search, string serviceType, string isAvailable)
        {
            var query = _context.Housekeepers.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(h => h.Location.ToLower().Contains(search.ToLower()));
                ViewBag.SearchTerm = search;
            }

            if (!string.IsNullOrEmpty(serviceType))
            {
                query = query.Where(h => h.ServiceType == serviceType);
                ViewBag.ServiceType = serviceType;
            }

            if (!string.IsNullOrEmpty(isAvailable))
            {
                bool available = isAvailable.ToLower() == "true";
                query = query.Where(h => h.IsAvailable == available);
                ViewBag.IsAvailable = isAvailable;
            }


            var housekeepers = await query.OrderByDescending(h => h.CreatedAt).ToListAsync();

            return View(housekeepers);
        }

        //GET: Home/Register
        public IActionResult Register()
        {
            return View(new HousekeeperRegistrationDto());
        }

        //POST: Home/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(HousekeeperRegistrationDto model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ShowModal"] = true;
                TempData["ValidationErrors"] = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));

                ViewBag.RegisterDto = model;
                return View("Index");
            }

            if (model.ProfilePhoto == null || model.ProfilePhoto.Length == 0)
            {
                TempData["ShowModal"] = true;
                TempData["ValidationErrors"] = "Profile photo is required.";
                ViewBag.RegisterDto = model;
                return View("Index");
            }

            try
            {
                var profilePhotoUrl = await UploadProfilePhotoAsync(model.ProfilePhoto, model.FullName);

                if (string.IsNullOrEmpty(profilePhotoUrl))
                {
                    TempData["ShowModal"] = true;
                    TempData["ValidationErrors"] = "Failed to upload profile photo. Please try again.";
                    ViewBag.RegisterDto = model;
                    return View("Index");
                }

                var housekeeper = new Housekeeper
                {
                    FullName = model.FullName,
                    Age = model.Age,
                    Gender = model.Gender,
                    PhoneNumber = model.PhoneNumber,
                    OnWhatsApp = model.OnWhatsApp,
                    Location = model.Location,
                    ServiceType = model.ServiceType,
                    IsAvailable = model.IsAvailable,
                    Description = model.Description.Trim(),
                    ProfilePhotoUrl = profilePhotoUrl,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Housekeepers.Add(housekeeper);
                await _context.SaveChangesAsync();

                _logger.LogInformation("New housekeeper registered: {HousekeeperId} - {FullName}",
                    housekeeper.HousekeeperID, housekeeper.FullName);

                TempData["SuccessMessage"] = "Registration successful! Your profile is now live.";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during housekeeper registration");
                TempData["ShowModal"] = true;
                TempData["ValidationErrors"] = "An error occurred while processing your registration. Please try again.";
                ViewBag.RegisterDto = model;
                return View("Index");
            }
        }

        private async Task<string> UploadProfilePhotoAsync(IFormFile file, string housekeeperName)
        {
            try
            {
                var timeStamp = DateTime.Now.ToString("yyyMMddHHmmss");
                var uniqueId = Guid.NewGuid().ToString().Substring(0, 8);
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                var safeFileName = $"{SanitizeFileName(housekeeperName)}_{timeStamp}_{uniqueId}{extension}";

                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "profiles");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, safeFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                _logger.LogInformation("Profile photo uploaded: {FileName}", safeFileName);

                return $"/uploads/profiles/{safeFileName}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading profile photo");
                return string.Empty;
            }
        }

        private string SanitizeFileName(string fileName)
        {
            var invalids = Path.GetInvalidFileNameChars();
            var sanitized = string.Join("_", fileName.Split(invalids, StringSplitOptions.RemoveEmptyEntries)).TrimEnd('.');
            return sanitized.Replace(" ", "_");
        }
    }
}
