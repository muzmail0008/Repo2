using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyWebApplication.Data;
using MyWebApplication.Interfaces;
using MyWebApplication.Models.DomainModels;
using MyWebApplication.Types;

namespace MyWebApplication.Controllers
{
    public class AdminController : Controller
    {
        private readonly SqlDbContext dbContext;    // encapsulated feilds
        private readonly ITokenService tokenService;
        private readonly IClouldinaryService cloudinaryService;

        public AdminController(ITokenService tokenService, SqlDbContext dbContext, IClouldinaryService cloudinaryService)
        {
            this.tokenService = tokenService;
            this.dbContext = dbContext;
            this.cloudinaryService = cloudinaryService;
        }



        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        // [Authorize] 
        // [HttpGet]
        // public ActionResult Dashboard()
        // {
        //     return View();
        // }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult> Dashboard()
        {

            try
            {
                Guid? userId = HttpContext.Items["UserId"] as Guid?;

                var user = await dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId);
                if (user?.Role == Role.Admin)
                {
                    return View();
                }
                else
                {
                    return RedirectToAction("index", "Home");
                }


            }
            catch (System.Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View("Error");

            }


        }


        [Authorize]
        [HttpGet]
        public ActionResult Createproduct()
        {
            ViewBag.CategoryList = new SelectList(Enum.GetValues(typeof(ProductCategory)));
            return View();
        }

        [Authorize]
        [HttpGet]
        public ActionResult CreateBlogs()
        {
            return View();
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult> Createproduct(Product req, IFormFile image)
        {

            try
            {
                if (image == null || image.Length == 0)
                {
                    ViewBag.ErrorMessage = "Kindly Select the image File";
                    return View();
                }

                var SecureUrl = await cloudinaryService.UploadImageAsync(image);


                if (string.IsNullOrEmpty(req.ProductName) ||
                string.IsNullOrEmpty(req.ProductDescription))
                // string.IsNullOrEmpty(req.ProductImage))
                {
                    ViewBag.ErrorMessage = "All details with * are required";
                    return View();
                }


                req.ProductImage = SecureUrl;

                await dbContext.Products.AddAsync(req);
                await dbContext.SaveChangesAsync();
                return RedirectToAction("Dashboard");

            }
            catch (System.Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View("Error");
                throw;
            }

        }
        [Authorize]
        [HttpGet]
        public ActionResult CreatePackages()
        {

            return View();
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult> CreatePackages(TourPackage req, IFormFile image)
        {

            try
            {
                if (image == null || image.Length == 0)
                {
                    ViewBag.ErrorMessage = "Kindly Select the image File";
                    return View();
                }

                var SecureUrl = await cloudinaryService.UploadImageAsync(image);
                if (string.IsNullOrEmpty(req.Titile) || string.IsNullOrEmpty(req.Description) || string.IsNullOrEmpty(req.Days) || string.IsNullOrEmpty(req.Price) || string.IsNullOrEmpty(req.Destination)
                )

                {
                    ViewBag.ErrorMessage = "All details with * are required";
                    return View();
                }
                req.TourImage = SecureUrl;
                await dbContext.TourPackages.AddAsync(req);
                await dbContext.SaveChangesAsync();
                return RedirectToAction("index", "home");

            }
            catch (System.Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View("Error");
                throw;
            }

        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult>CreateBlogs(Blogs req,IFormFile image)
        {

            try
            {
                 if (image == null || image.Length == 0)
                {
                    ViewBag.ErrorMessage = "Kindly Select the image File";
                    return View();
                }

                var SecureUrl = await cloudinaryService.UploadImageAsync(image);
                if (string.IsNullOrEmpty(req.BlogTitle) || string.IsNullOrEmpty(req.BlogDescription))
                
                 
                {
                    ViewBag.ErrorMessage = "All details with * are required";
                    return View();
                }
                 req.BlogImage = SecureUrl;
                await dbContext.Blogs.AddAsync(req);
                await dbContext.SaveChangesAsync();
                return RedirectToAction("index","home");

            }
            catch (System.Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View("Error");
                throw;
            }

        }

    }
}


    
      
      

