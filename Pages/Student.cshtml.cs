using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentManagementWeb.Models;
using System.Collections.Generic;

namespace StudentManagementWeb.Pages
{
    public class StudentModel : PageModel
    {
        public List<Student> Students { get; set; } = new();
        
        [BindProperty]
        public string? Name { get; set; }

        [BindProperty]
        public int Age { get; set; }

        [BindProperty]
        public string? Course { get; set; }

        public void OnGet()
        {
            Students.Add(new Student("Alice", 20, "Math"));
            Students.Add(new Student("Bob", 22, "Physics"));
        }

        public IActionResult OnPost()
        {
            if (!string.IsNullOrWhiteSpace(Name) && Age > 0 && !string.IsNullOrWhiteSpace(Course))
            {
                Students.Add(new Student(Name, Age, Course));
            }

            return Page();
        }
    }
}