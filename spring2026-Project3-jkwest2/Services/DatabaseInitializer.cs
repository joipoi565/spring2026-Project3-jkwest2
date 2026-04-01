using Microsoft.EntityFrameworkCore;
using spring2026_Project3_jkwest2.Data;
using spring2026_Project3_jkwest2.Models;

namespace spring2026_Project3_jkwest2.Services;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        if ((await context.Database.GetPendingMigrationsAsync()).Any())
        {
            await context.Database.MigrateAsync();
        }
        else
        {
            await context.Database.EnsureCreatedAsync();
        }

        if (await context.Movies.AnyAsync() || await context.Actors.AnyAsync())
        {
            return;
        }

        var movies = new List<Movie>
        {
            CreateMovie("Dune: Part Two", "Science Fiction", 2024, "https://www.imdb.com/title/tt15239678/"),
            CreateMovie("Everything Everywhere All at Once", "Science Fiction Adventure", 2022, "https://www.imdb.com/title/tt6710474/"),
            CreateMovie("Spider-Man: Into the Spider-Verse", "Animated Superhero", 2018, "https://www.imdb.com/title/tt4633694/"),
            CreateMovie("Oppenheimer", "Historical Drama", 2023, "https://www.imdb.com/title/tt15398776/")
        };

        var actors = new List<Actor>
        {
            CreateActor("Timothee Chalamet", "Male", 30, "https://www.imdb.com/name/nm3154303/"),
            CreateActor("Zendaya", "Female", 29, "https://www.imdb.com/name/nm3918035/"),
            CreateActor("Michelle Yeoh", "Female", 63, "https://www.imdb.com/name/nm0000706/"),
            CreateActor("Ke Huy Quan", "Male", 54, "https://www.imdb.com/name/nm0702841/"),
            CreateActor("Shameik Moore", "Male", 30, "https://www.imdb.com/name/nm4271336/"),
            CreateActor("Hailee Steinfeld", "Female", 29, "https://www.imdb.com/name/nm2794962/"),
            CreateActor("Cillian Murphy", "Male", 49, "https://www.imdb.com/name/nm0614165/"),
            CreateActor("Emily Blunt", "Female", 43, "https://www.imdb.com/name/nm1289434/")
        };

        await context.Movies.AddRangeAsync(movies);
        await context.Actors.AddRangeAsync(actors);
        await context.SaveChangesAsync();

        var relationships = new[]
        {
            Link(actors[0], movies[0]),
            Link(actors[1], movies[0]),
            Link(actors[2], movies[1]),
            Link(actors[3], movies[1]),
            Link(actors[4], movies[2]),
            Link(actors[5], movies[2]),
            Link(actors[6], movies[3]),
            Link(actors[7], movies[3]),
            Link(actors[1], movies[2]),
            Link(actors[5], movies[0])
        };

        await context.ActorMovies.AddRangeAsync(relationships);
        await context.SaveChangesAsync();
    }

    private static Movie CreateMovie(string title, string genre, int releaseYear, string imdbUrl)
    {
        var poster = SampleArtworkFactory.CreateMoviePoster(title, genre);
        return new Movie
        {
            Title = title,
            Genre = genre,
            ReleaseYear = releaseYear,
            ImdbUrl = imdbUrl,
            Poster = poster.Bytes,
            PosterContentType = poster.ContentType
        };
    }

    private static Actor CreateActor(string name, string gender, int age, string imdbUrl)
    {
        var photo = SampleArtworkFactory.CreateActorPortrait(name);
        return new Actor
        {
            Name = name,
            Gender = gender,
            Age = age,
            ImdbUrl = imdbUrl,
            Photo = photo.Bytes,
            PhotoContentType = photo.ContentType
        };
    }

    private static ActorMovie Link(Actor actor, Movie movie)
    {
        return new ActorMovie
        {
            ActorId = actor.Id,
            MovieId = movie.Id
        };
    }
}
