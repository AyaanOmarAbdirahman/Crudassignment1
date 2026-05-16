using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ASPCRUDAssignment.Models;

public class DeleteModel : PageModel
{
    // Connection
    private readonly ApplicationDbContext _context;
    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Order Order { get; set; }
  

    public void OnGet(int id)
    {
        Order = _context.orders.Find(id);
    }

    public IActionResult OnPost()
    {

        _context.orders.Remove(Order);
        _context.SaveChanges();
        return RedirectToPage("List");


    }
}