using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using spring2026_Project3_jkwest2.Models;

namespace spring2026_Project3_jkwest2.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Actor> Actors => Set<Actor>();
    public DbSet<ActorMovie> ActorMovies => Set<ActorMovie>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Movie>(entity =>
        {
            entity.Property(movie => movie.Title).HasMaxLength(120);
            entity.Property(movie => movie.Genre).HasMaxLength(80);
            entity.Property(movie => movie.ImdbUrl).HasMaxLength(400);
            entity.Property(movie => movie.PosterContentType).HasMaxLength(100);
        });

        builder.Entity<Actor>(entity =>
        {
            entity.Property(actor => actor.Name).HasMaxLength(120);
            entity.Property(actor => actor.Gender).HasMaxLength(40);
            entity.Property(actor => actor.ImdbUrl).HasMaxLength(400);
            entity.Property(actor => actor.PhotoContentType).HasMaxLength(100);
        });

        builder.Entity<ActorMovie>(entity =>
        {
            entity.HasIndex(actorMovie => new { actorMovie.ActorId, actorMovie.MovieId }).IsUnique();

            entity.HasOne(actorMovie => actorMovie.Actor)
                .WithMany(actor => actor.ActorMovies)
                .HasForeignKey(actorMovie => actorMovie.ActorId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(actorMovie => actorMovie.Movie)
                .WithMany(movie => movie.ActorMovies)
                .HasForeignKey(actorMovie => actorMovie.MovieId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
