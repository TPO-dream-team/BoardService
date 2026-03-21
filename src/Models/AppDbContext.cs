#nullable disable
using Microsoft.EntityFrameworkCore;

namespace src.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Board> Boards { get; set; }
    public virtual DbSet<BoardChat> BoardChats { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Board>(entity =>
        {
            entity.ToTable("board", "boardservice", t =>
            {
                t.HasCheckConstraint("ck_board_difficulty_range", "difficulty BETWEEN 1 AND 5");
                t.HasCheckConstraint("ck_board_tour_time_positive", "tour_time > 0");
            });
            
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.ExpiryDate)
                .HasColumnName("expiry_date")
                .HasColumnType("date");

            entity.Property(e => e.UserId)
                .HasColumnName("user_id");

            entity.Property(e => e.MountainId)
                .HasColumnName("mountain_id");

            entity.Property(e => e.TourTime)
                .HasColumnName("tour_time");

            entity.Property(e => e.Difficulty)
                .HasColumnName("difficulty");
        });

        modelBuilder.Entity<BoardChat>(entity =>
        {
            entity.ToTable("board_chat", "boardservice");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.UserId)
                .HasColumnName("user_id");

            entity.Property(e => e.BoardId)
                .HasColumnName("board_id");

            entity.Property(e => e.Message)
                .HasColumnName("message")
                .HasColumnType("text");

            entity.Property(e => e.Timestamp)
                .HasColumnName("timestamp")
                .HasColumnType("timestamp without time zone");

            entity.HasOne<Board>()
                .WithMany()
                .HasForeignKey(e => e.BoardId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}