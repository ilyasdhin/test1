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
            Description = "A clean MVC starter for small teams and experiments.",
            Price = 199
        },
        new()
        {
            Id = 2,
            Name = "Business Dashboard",
            Description = "Simple reporting pages built with controllers and Razor views.",
            Price = 349
        },
        new()
        {
            Id = 3,
            Name = "Booking Portal",
            Description = "A lightweight web portal for managing customer bookings and invoices.",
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
