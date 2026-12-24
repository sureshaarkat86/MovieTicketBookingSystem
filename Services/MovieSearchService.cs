
using System;
using System.Collections.Generic;
using System.Linq;

public class MovieSearchService
{
    public void SearchMovie(List<string> movies, string movieName)
    {
        var result = movies
            .Where(m => m.Contains(movieName,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (result.Count > 0)
        {
            Console.WriteLine("Movies found:");

            foreach (var movie in result)
            {
                Console.WriteLine(movie);
            }
        }
        else
        {
            Console.WriteLine("Movie not found.");
        }
    }
}
