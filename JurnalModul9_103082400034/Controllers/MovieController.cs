using Microsoft.AspNetCore.Mvc;
using JurnalModul9_103082400034.Models;

namespace JurnalModul9_103082400034.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MovieController : ControllerBase
    {
      
        private static List<Movie> _movies = new List<Movie>
        {
            new Movie
            {
                Title = "The Shawshank Redemption",
                Director = "Frank Darabont",
                Stars = new List<string> { "Tim Robbins", "Morgan Freeman" },
                Description = "Two imprisoned men bond over a number of years..."
            },
            new Movie
            {
                Title = "The Godfather",
                Director = "Francis Ford Coppola",
                Stars = new List<string> { "Marlon Brando", "Al Pacino" },
                Description = "The aging patriarch of an organized crime dynasty..."
            },
            new Movie
            {
                Title = "The Dark Knight",
                Director = "Christopher Nolan",
                Stars = new List<string> { "Christian Bale", "Heath Ledger" },
                Description = "When the menace known as the Joker wreaks havoc..."
            }
        };

      
        [HttpGet]
        public ActionResult<List<Movie>> GetAll()
        {
            return Ok(_movies);
        }

       
        [HttpGet("{id:int}")]
        public ActionResult<Movie> GetById(int id)
        {
            if (id < 0 || id >= _movies.Count)
                return NotFound($"Movie with index {id} not found.");
            return Ok(_movies[id]);
        }

       
        [HttpPost]
        public ActionResult Add([FromBody] Movie newMovie)
        {
            _movies.Add(newMovie);
            return CreatedAtAction(nameof(GetById), new { id = _movies.Count - 1 }, newMovie);
        }

       
        [HttpDelete("{id:int}")]
        public ActionResult Delete(int id)
        {
            if (id < 0 || id >= _movies.Count)
                return NotFound($"Movie with index {id} not found.");
            _movies.RemoveAt(id);
            return NoContent();
        }
    }
}