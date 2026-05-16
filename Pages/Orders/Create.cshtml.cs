using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ASPCRUDAssignment.Models;

public class CreateModel: PageModel
{
    private readonly ApplicationDbContext _context;
    public CreateModel(ApplicationDbContext context)
    {
        _context=context;
    }
    [BindProperty]
    public Order Order { get; set; } = new Order();

    public IActionResult OnPost()
    {
        _context.orders.Add(Order);
        _context.SaveChanges();
        return RedirectToPage("Index");
    }
}
