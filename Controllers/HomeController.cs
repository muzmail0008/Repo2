using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebApplication.Data;
using MyWebApplication.Interfaces;
using MyWebApplication.Models;
using MyWebApplication.Models.DomainModels;
using MyWebApplication.Models.ViewModels;

namespace MyWebApplication.Controllers;

public class HomeController : Controller
{

  private readonly SqlDbContext dbContext;
  private readonly ITokenService tokenService;
  private readonly IMailService EmailService;

  public HomeController(SqlDbContext dbContext, ITokenService tokenService, IMailService EmailService)
  {
    this.dbContext = dbContext;
    this.tokenService = tokenService;
    this.EmailService = EmailService;
  }



  [HttpGet]
  public async Task<IActionResult> Index()
  {
    try
    {
      var tourPackage = await dbContext.TourPackages.ToListAsync();
      var Blog = await dbContext.Blogs.ToListAsync();

      var viewModel = new TourView
      {
        TourBlog = Blog,
        TourPackages = tourPackage
      };
      return View(viewModel);
      //empty view // after passing the view model view now has data 
    }
    catch (System.Exception ex)
    {
      ViewBag.ErrorMessage = ex.Message;
      return View("Error");
    }
  }

  public IActionResult Privacy()
  {
    return View();
  }

  public IActionResult About()
  {
    return View();
  }
  public IActionResult Contact()
  {
    return View();
  }

  [HttpPost]
  public IActionResult Contact(Contact contactUs)
  {
    if (ModelState.IsValid)
    {
      dbContext.Contact.Add(contactUs);
      dbContext.SaveChanges();

      // === Admin Email (You) ===
      string adminHtml = $@"
        <div style='font-family: Arial, sans-serif; padding: 20px; background-color: #f3f4f6; color: #333;'>
            <h2 style='color: #2c3e50; margin-bottom: 20px;'>📬 New Contact Form Submission</h2>
            <p style='margin: 8px 0;'><strong>Name:</strong> {contactUs.Name}</p>
            <p style='margin: 8px 0;'><strong>Email:</strong> {contactUs.Email}</p>
            <p style='margin: 8px 0;'><strong>Phone:</strong> {contactUs.Phone}</p>
            <p style='margin: 8px 0;'><strong>Message:</strong><br>{contactUs.Message}</p>
            <hr style='margin: 30px 0; border: none; border-top: 1px solid #ccc;'>
            <footer style='font-size: 12px; color: #888;'>
                This message was sent from your website's contact form at <strong>Kashmir Tour & Travel</strong>.
            </footer>
        </div>";

      // === Client Email (Confirmation) ===
      string clientHtml = $@"
        <div style='font-family: Segoe UI, sans-serif; background-color: #e8f0fe; padding: 30px;'>
          <div style='max-width: 600px; margin: auto; background-color: white; border-radius: 10px; box-shadow: 0 0 10px rgba(0,0,0,0.1); overflow: hidden;'>
            <div style='background-color: #005f73; color: white; padding: 20px 30px;'>
              <h2 style='margin: 0;'>Thank You for Contacting Us!</h2>
            </div>
            <div style='padding: 30px;'>
              <p style='font-size: 16px; margin-bottom: 20px;'>Dear {contactUs.Name},</p>
              <p style='font-size: 15px; margin-bottom: 15px;'>We’ve received your message and one of our representatives will get back to you shortly.</p>
              <p style='font-size: 15px; margin-bottom: 15px;'>Meanwhile, feel free to explore our breathtaking <strong>Kashmir Tour Packages</strong>.</p>

              <div style='margin: 25px 0; text-align: center;'>
                <a href='https://yourwebsite.com/tours' style='background-color: #005f73; color: white; padding: 12px 24px; text-decoration: none; border-radius: 5px; font-weight: bold;'>🌄 View Tour Packages</a>
              </div>

              <p style='font-size: 15px;'>Warm regards,<br><strong>Kashmir Tour & Travel Team</strong></p>

              <hr style='margin: 30px 0; border: none; border-top: 1px solid #ccc;'>

              <p style='font-size: 12px; color: #888;'>If you have any questions, just reply to this email. We're always happy to help!</p>
            </div>
          </div>
        </div>";

      // === Send Admin Email ===
      EmailService.SendEmailAsync(
          "muzamilreshi0008@gmail.com",
          "New Contact Form Submission - Kashmir Tour & Travel",
          adminHtml,
          true
      );

      // === Send Email to Client ===
      EmailService.SendEmailAsync(
          contactUs.Email,
          "Thank You for Contacting Kashmir Tour & Travel",
          clientHtml,
          true
      );

      TempData["SuccessMessage"] = "Your message has been received! We will contact you soon.";
      return RedirectToAction("Index");
    }

    return View(contactUs);
  }
  public IActionResult ThankYou()
  {
    return View();
  }
    public IActionResult TourBooking()
  {
    return View();
  }
  [HttpGet]
  public async Task<IActionResult> TourDetail(Guid TourId)
  {


    try
    {

      var Tour = await dbContext.TourPackages.FindAsync(TourId);


      var viewModel = new TourView
      {
        Tour = Tour,

      };
      viewModel.TourImages = new List<string>
{
    "~/wwwroot/ assets/kashmir-tourist-attractions-1.webp",
    "~/assets/1531930242-best-kashmir-tour-package.jpg ",
    "~/assets/Pahalgam-during-winter-season.jpg"
};

      return View(viewModel);    //empty view // after passing the view model view now has data 


    }
    catch (System.Exception ex)
    {

      ViewBag.ErrorMessage = ex.Message;
      return View("Error");

    }



  }
  [HttpPost]
  public IActionResult BookTour(TourBooking booking)
  {
    if (ModelState.IsValid)
    {
      booking.BookingId = Guid.NewGuid();
      dbContext.TourBooking.Add(booking);
      dbContext.SaveChanges();

      // Client email body (inline CSS)
      string userEmailBody = $@"
        <div style='font-family: Arial, sans-serif; background-color: #f4f9f8; padding: 30px;'>
          <div style='max-width: 700px; margin: auto; background-color: #ffffff; padding: 30px; border-radius: 12px; box-shadow: 0 5px 15px rgba(0, 0, 0, 0.1);'>

            <div style='text-align: center; margin-bottom: 30px;'>
              <h1 style='color: #16a34a; font-size: 28px; margin-bottom: 10px;'>🌄 Tour Booking Confirmed!</h1>
              <p style='color: #555; font-size: 16px;'>Thank you for choosing us to plan your journey to Kashmir.</p>
            </div>

            <p style='color: #333; font-size: 16px; line-height: 1.6;'>
              Dear <b>{booking.Name}</b>,
              <br/><br/>
              We are thrilled to confirm your tour reservation starting from <b>{booking.StartDate:dd MMMM yyyy}</b>. Your booking has been received and our team is now working to finalize all the arrangements to make your travel experience seamless and memorable.
            </p>

            <div style='margin-top: 25px; background-color: #f0fdf4; padding: 20px; border-radius: 10px;'>
              <h3 style='color: #15803d; font-size: 18px; margin-bottom: 10px;'>🧳 Your Booking Details:</h3>
              <p style='margin: 5px 0;'><b>Name:</b> {booking.Name}</p>
              <p style='margin: 5px 0;'><b>Email:</b> {booking.Email}</p>
              <p style='margin: 5px 0;'><b>Phone:</b> {booking.Phone}</p>
              <p style='margin: 5px 0;'><b>Start Date:</b> {booking.StartDate:dd MMMM yyyy}</p>
              <p style='margin: 5px 0;'><b>Hotel Category:</b> {booking.HotelCategory}</p>
              <p style='margin: 5px 0;'><b>Transport Option:</b> {(booking.Transport ?? "Standard")}</p>
            </div>

            <p style='color: #333; font-size: 16px; line-height: 1.6; margin-top: 25px;'>
              Our travel consultant will reach out to you shortly to confirm your preferences, hotel details, itinerary plan, and local transport options. If you have any specific requests, feel free to reply to this email or contact our support team.
            </p>

            <div style='margin-top: 30px; text-align: center;'>
              <a href='https://yourwebsite.com' style='background-color: #16a34a; color: #fff; padding: 12px 24px; border-radius: 8px; text-decoration: none; font-size: 16px; display: inline-block; margin-top: 10px;'>Visit Website</a>
            </div>

            <hr style='margin: 40px 0; border: none; border-top: 1px solid #ddd;' />

            <p style='font-size: 14px; color: #999; text-align: center;'>
              You are receiving this email because you booked a tour on our website. <br/>
              If you did not make this booking, please contact us immediately.
            </p>

          </div>
        </div>";

      // Admin email body
      string adminEmailBody = $@"
        <div style='font-family: Arial, sans-serif; background-color: #f0fdf4; padding: 20px;'>
          <div style='max-width: 600px; margin: auto; background: white; border-radius: 10px; padding: 30px; box-shadow: 0 4px 10px rgba(0,0,0,0.05);'>
            <h2 style='color: #15803d; text-align: center;'>📝 New Tour Booking</h2>
            <p style='font-size: 16px; color: #333;'><b>Name:</b> {booking.Name}</p>
            <p style='font-size: 16px; color: #333;'><b>Email:</b> {booking.Email}</p>
            <p style='font-size: 16px; color: #333;'><b>Phone:</b> {booking.Phone}</p>
            <p style='font-size: 16px; color: #333;'><b>Start Date:</b> {booking.StartDate:dd MMMM yyyy}</p>
            <p style='font-size: 16px; color: #333;'><b>Hotel:</b> {booking.HotelCategory}</p>
            <p style='font-size: 16px; color: #333;'><b>Transport:</b> {(booking.Transport ?? "Standard")}</p>
          </div>
        </div>";

      // Send client email
      EmailService.SendEmailAsync(
          booking.Email,
          "Your Kashmir Tour Booking is Confirmed!",
          userEmailBody,
          true
      );

      // Send admin email
      EmailService.SendEmailAsync(
          "reshimuxi123@gmail.com",
          "New Tour Booking Received",
          adminEmailBody,
          true
      );

      TempData["SuccessMessage"] = "Your tour has been successfully booked!";
      return RedirectToAction("ThankYou");
    }

    TempData["ErrorMessage"] = "Something went wrong. Please check your form.";
    return View(); // Return form page if invalid
  }



}
