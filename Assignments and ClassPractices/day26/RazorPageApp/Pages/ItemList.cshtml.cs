using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPageApp.Pages
{
    public class ItemListModel : PageModel
    {
        public List<string> Items { get; set; } = new();

        public void OnGet()
        {
            // Ideally load from session or persistent storage
            Items = new List<string> { "Apple", "Banana", "Carrot" };

            if (TempData["ItemAdded"] is string newItem)
            {
                Items.Add(newItem);
            }
        }
    }
}
