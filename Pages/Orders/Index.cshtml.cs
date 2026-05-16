using Microsoft.AspNetCore.Mvc.RazorPages;
using ASPCRUDAssignment.Models;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Order> Orders { get; set; } = new List<Order>();

    public void OnGet()
    {
        Orders = _context.orders.ToList();
    }
}