using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DotNetExperiment.Pages;

public class IndexModel : PageModel
{
    public string CurrentTime { get; private set; }

    public class Person {
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? Occupation { get; set; }
    }

    public List<Person> Staff { get; private set; } = new();

    public void OnGet() {
        CurrentTime = DateTime.Now.ToString("F");
        Staff = new List<Person> {
            new Person { Name = "Clark Kent", Age = 32, Occupation = "Senior Journalist" },
            new Person { Name = "Lois Lane", Age = 33, Occupation = "Senior Journalist" },
            new Person { Name = "Jimmy Olsen", Age = 28, Occupation = "Photojournalist" },
            new Person { Name = "Perry White", Age = 55, Occupation = "Editor-in-Chief" },
            new Person { Name = "Cat Grant", Age = 40, Occupation = "Columnist" },
            new Person { Name = "Steve Lombard", Age = 35, Occupation = "Sports Reporter" },
            new Person { Name = "Ron Troupe", Age = 38, Occupation = "Editorialist" }
        };
    }
}
