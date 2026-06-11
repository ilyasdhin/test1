using Microsoft.AspNetCore.Mvc;
using SimpleMvcApp.Models;

namespace SimpleMvcApp.Controllers;

public class ProductsController : Controller
{
    private static readonly List<Product> Products =
    [
        new()
        {
            Id = 1,
            Name = "Starter Website",
            Description = "A polished MVC foundation for teams launching a focused web presence.",
            Price = 199
        },
        new()
        {
            Id = 2,
            Name = "Business Dashboard",
            Description = "Clear reporting screens that turn everyday business activity into useful insights.",
            Price = 349
        },
        new()
        {
            Id = 3,
            Name = "Booking Portal",
            Description = "A streamlined portal for handling customer bookings, follow-ups, and invoices.",
            Price = 499
        }
    ];

    public IActionResult Index()
    {
        return View(Products);
    }

    public IActionResult Details(int id)
    {
        var product = Products.FirstOrDefault(product => product.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }
}
