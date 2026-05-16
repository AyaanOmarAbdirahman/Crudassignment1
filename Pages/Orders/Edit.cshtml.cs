using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ASPCRUDAssignment.Models;

public class EditModel : PageModel
{
    // Connection
    private readonly ApplicationDbContext _context;
    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Order Order {get;set;}


    public void OnGet(int id)
    {
        Order = _context.orders.Find(id);
    }

    public IActionResult OnPost()
    {

        _context.orders.Update(Order);
         _context.SaveChanges();
        return RedirectToPage("List");


    }
}