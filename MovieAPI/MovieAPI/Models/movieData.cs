using System.Diagnostics.Metrics;
using System.Reflection.Metadata.Ecma335;

namespace MovieAPI.Models
{
    public class movieData
    {
        public int mov_id { get; set; }
        public string mov_title { get; set; }
        public int mov_year { get; set; }
        public int mov_time { get; set; }
        public string mov_lang { get; set; }
        public DateTime mov_dt_rel { get; set; }
        public string mov_rel_country { get; set; }
    }
    public class actorData
    {
        public int act_id { get; set; }
        public string act_fname { get; set; }
        public string act_lname { get; set; }
        public string act_gender { get; set; }

    }
    public class movieCastData
    {
        public int act_id { get; set; }
        public int mov_id { get; set; }
        public string role { get; set; }
    }

    public class directorData
    {
        public int dir_id { get; set; }
        public string dir_fname { get; set; }
        public string dir_lname { get; set; }
    }
    public class movieDirectorData
    {
        public int dir_id { get; set; }
        public int mov_id { get; set; }
    }

    public class allDbData
    {
        public async Task<List<movieData>> getMovies()
        {
            List<movieData> lstMovies = new List<movieData>();
            lstMovies.Add(new movieData { mov_id = 901, mov_title = "Vertigo", mov_year = 1958, mov_time = 128, mov_lang = "English", mov_dt_rel = new DateTime(1958, 8, 24), mov_rel_country = "UK" });
            lstMovies.Add(new movieData { mov_id = 902, mov_title = "The Innocents", mov_year = 1961, mov_time = 100, mov_lang = "English", mov_dt_rel = new DateTime(1958, 8, 24), mov_rel_country = "UK" });
            lstMovies.Add(new movieData { mov_id = 903, mov_title = "Lawrence of Arabia", mov_year = 1962, mov_time = 216, mov_lang = "English", mov_dt_rel = new DateTime(1958, 8, 24), mov_rel_country = "UK" });
            lstMovies.Add(new movieData { mov_id = 904, mov_title = "The Deer Hunter ", mov_year = 1962, mov_time = 183, mov_lang = "English", mov_dt_rel = new DateTime(1958, 8, 24), mov_rel_country = "UK" });
            lstMovies.Add(new movieData { mov_id = 905, mov_title = "Amadeus", mov_year = 1978, mov_time = 128, mov_lang = "English", mov_dt_rel = new DateTime(1958, 8, 24), mov_rel_country = "UK" });
            return lstMovies;
        }

        public async Task<List<actorData>> getActors()
        {
            List<actorData> lstActors = new List<actorData>();
            lstActors.Add(new actorData { act_id = 101, act_fname = "James", act_lname = "Stewart", act_gender = "M" });
            lstActors.Add(new actorData { act_id = 102, act_fname = "Deborah", act_lname = "Kerr", act_gender = "F" });
            lstActors.Add(new actorData { act_id = 103, act_fname = "Peter", act_lname = "OToole", act_gender = "M" });
            lstActors.Add(new actorData { act_id = 104, act_fname = "Robert", act_lname = "De Niro", act_gender = "M" });
            lstActors.Add(new actorData { act_id = 105, act_fname = "F.Murray", act_lname = "Abraham", act_gender = "M" });
            return lstActors;
        }

        public async Task<List<movieCastData>> getMovieCast()
        {
            List<movieCastData> lstMovieCast = new List<movieCastData>();
            lstMovieCast.Add(new movieCastData { act_id = 101, mov_id = 901, role = "John Scottie Ferguson" });
            lstMovieCast.Add(new movieCastData { act_id = 102, mov_id = 902, role = "Miss Giddens" });
            lstMovieCast.Add(new movieCastData { act_id = 103, mov_id = 903, role = "T.E. Lawrence" });
            lstMovieCast.Add(new movieCastData { act_id = 104, mov_id = 904, role = "Michael" });
            lstMovieCast.Add(new movieCastData { act_id = 105, mov_id = 905, role = "Antonio Salieri" });
            return lstMovieCast;
        }

        public async Task<List<directorData>> getDirectors()
        {
            List<directorData> lstDirectors = new List<directorData>();
            lstDirectors.Add(new directorData { dir_id = 201, dir_fname = "Alfred", dir_lname = "Hitchcock" });
            lstDirectors.Add(new directorData { dir_id = 202, dir_fname = "Jack", dir_lname = "Clayton" });
            lstDirectors.Add(new directorData { dir_id = 203, dir_fname = "David", dir_lname = "Lean" });
            lstDirectors.Add(new directorData { dir_id = 204, dir_fname = "Michael", dir_lname = "Cacoyannis" });
            lstDirectors.Add(new directorData { dir_id = 205, dir_fname = "Milos", dir_lname = "Forman" });
            return lstDirectors;
        }


        public async Task<List<movieDirectorData>> getmoviedirection()
        {
            List<movieDirectorData> lstMovieDirectors = new List<movieDirectorData>();
            lstMovieDirectors.Add(new movieDirectorData { dir_id = 201, mov_id = 901 });
            lstMovieDirectors.Add(new movieDirectorData { dir_id = 202, mov_id = 902 });
            lstMovieDirectors.Add(new movieDirectorData { dir_id = 203, mov_id = 903 });
            lstMovieDirectors.Add(new movieDirectorData { dir_id = 204, mov_id = 904 });
            lstMovieDirectors.Add(new movieDirectorData { dir_id = 205, mov_id = 905 });
            return lstMovieDirectors;
        }
        public class MovieRequest
        {
            public string? movieName { get; set; }
            public string? actorName { get; set; }
            public string? directorName { get; set; }
        }
        public class searchRequest
        {
            public string? searchText { get; set; }
        }
    }
}


