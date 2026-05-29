using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Models;
using static MovieAPI.Models.allDbData;

namespace MovieAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        [HttpPost("GetMovies")]
        public async Task<IActionResult> GetMovies([FromBody] MovieRequest request)
        {
            allDbData db = new allDbData();
            var moviesList = await db.getMovies();
            var actorsList = await db.getActors();
            var movieCastList = await db.getMovieCast();
            var directorsList = await db.getDirectors();
            var movieDirectorList = await db.getmoviedirection();
            var result = from m in moviesList
                         join mc in movieCastList on m.mov_id equals mc.mov_id
                         join a in actorsList on mc.act_id equals a.act_id
                         join md in movieDirectorList on m.mov_id equals md.mov_id
                         join d in directorsList on md.dir_id equals d.dir_id
                         where (string.IsNullOrEmpty(request.movieName) || m.mov_title.Contains(request.movieName)) &&
                               (string.IsNullOrEmpty(request.actorName) || a.act_fname.Contains(request.actorName)) &&
                               (string.IsNullOrEmpty(request.directorName) || d.dir_fname.Contains(request.directorName))
                         select new
                         {
                             MovieID = m.mov_id,
                             MovieName = m.mov_title,
                             ActorName = a.act_fname,
                             DirectorName = d.dir_fname
                         };
            return Ok(result);
        }

        [HttpPost("GetMoviesList")]
        public async Task<IActionResult> GetMoviesList([FromBody] searchRequest request)
        {
            if (request.searchText == null || request.searchText == "")
            {
                return BadRequest("Search text cannot be null or empty.");
            }
            else
            {
                allDbData db = new allDbData();
                var moviesList = await db.getMovies();
                var actorsList = await db.getActors();
                var movieCastList = await db.getMovieCast();
                var directorsList = await db.getDirectors();
                var movieDirectorList = await db.getmoviedirection();
                var result = from m in moviesList
                             join mc in movieCastList on m.mov_id equals mc.mov_id
                             join a in actorsList on mc.act_id equals a.act_id
                             join md in movieDirectorList on m.mov_id equals md.mov_id
                             join d in directorsList on md.dir_id equals d.dir_id
                             where (string.IsNullOrEmpty(request.searchText) || m.mov_title.Contains(request.searchText)) ||
                                   (string.IsNullOrEmpty(request.searchText) || a.act_fname.Contains(request.searchText)) ||
                                   (string.IsNullOrEmpty(request.searchText) || d.dir_fname.Contains(request.searchText))
                             select new
                             {
                                 MovieID = m.mov_id,
                                 MovieName = m.mov_title,
                                 ActorName = a.act_fname,
                                 DirectorName = d.dir_fname
                             };
                return Ok(new { response = result });
            }
        }
    }
}
