using Microsoft.EntityFrameworkCore;
using Shared.Domain.Entities;

namespace Infraestructure.DbContexts
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
            public DbSet<LineStation> LineStation => Set<LineStation>();
            public DbSet<MetroLine> MetroLine => Set<MetroLine>();
            public DbSet<StationConnection> StationConnection => Set<StationConnection>();
            public DbSet<Stations> Stations => Set<Stations>();

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
            modelBuilder.HasPostgresExtension("postgis");
            base.OnModelCreating(modelBuilder);

                // Stations
                modelBuilder.Entity<Stations>(entity =>
                {
                    entity.ToTable("stations");

                    entity.HasKey(s => s.IdStation);

                    entity.Property(s => s.IdStation)
                        .HasColumnName("idstation")
                        .ValueGeneratedOnAdd();

                    entity.Property(s => s.StationName)
                        .HasColumnName("stationname")
                        .HasMaxLength(50)
                        .IsRequired();

                    entity.Property(s => s.Coordinates)
                        .HasColumnName("coordinates")
                        .HasColumnType("geography(Point,4326)")
                        .IsRequired();

                    entity.Property(s => s.IsActive)
                        .HasColumnName("isactive")
                        .HasDefaultValue(true)
                        .IsRequired();
                });

                // MetroLine
                modelBuilder.Entity<MetroLine>(entity =>
                {
                    entity.ToTable("metroline");

                    entity.HasKey(l => l.IdMetroLine);

                    entity.Property(l => l.IdMetroLine)
                        .HasColumnName("idmetroline")
                        .ValueGeneratedOnAdd();

                    entity.Property(l => l.NameMetroLine)
                        .HasColumnName("namemetroline")
                        .HasMaxLength(50)
                        .IsRequired();

                    entity.Property(l => l.LineColor)
                        .HasColumnName("linecolor")
                        .HasMaxLength(7)
                        .IsRequired();

                    entity.Property(l => l.IsActive)
                        .HasColumnName("isactive")
                        .HasDefaultValue(true)
                        .IsRequired();

                    entity.HasIndex(l => l.NameMetroLine)
                        .IsUnique();
                });

                // LineStation
                modelBuilder.Entity<LineStation>(entity =>
                {
                    entity.ToTable("linestation");

                    entity.HasKey(ls => new
                    {
                        ls.IdMetroLine,
                        ls.IdStation
                    });

                    entity.Property(ls => ls.IdMetroLine)
                        .HasColumnName("idmetroline");

                    entity.Property(ls => ls.IdStation)
                        .HasColumnName("idstation");

                    entity.Property(ls => ls.SequenceOrder)
                        .HasColumnName("sequenceorder")
                        .IsRequired();

                    entity.HasIndex(ls => new
                    {
                        ls.IdMetroLine,
                        ls.SequenceOrder
                    }).IsUnique();

                    entity.HasOne(ls => ls.MetroLine)
                        .WithMany()
                        .HasForeignKey(ls => ls.IdMetroLine);

                    entity.HasOne(ls => ls.Station)
                        .WithMany()
                        .HasForeignKey(ls => ls.IdStation);
                });

                // StationConnection
                modelBuilder.Entity<StationConnection>(entity =>
                {
                    entity.ToTable("stationconnection");

                    entity.HasKey(c => c.IdStationConnection);

                    entity.Property(c => c.IdStationConnection)
                        .HasColumnName("idstationconnection")
                        .ValueGeneratedOnAdd();

                    entity.Property(c => c.FromStationId)
                        .HasColumnName("fromstationid");

                    entity.Property(c => c.ToStationId)
                        .HasColumnName("tostationid");

                    entity.Property(c => c.IdMetroLine)
                        .HasColumnName("idmetroline");

                    entity.Property(c => c.TravelTime)
                        .HasColumnName("traveltime")
                        .IsRequired();

                    entity.HasOne<LineStation>()
                        .WithMany()
                        .HasForeignKey(c => new
                        {
                            c.IdMetroLine,
                            c.FromStationId
                        })
                        .HasPrincipalKey(ls => new
                        {
                            ls.IdMetroLine,
                            ls.IdStation
                        });

                    entity.HasOne<LineStation>()
                        .WithMany()
                        .HasForeignKey(c => new
                        {
                            c.IdMetroLine,
                            c.ToStationId
                        })
                        .HasPrincipalKey(ls => new
                        {
                            ls.IdMetroLine,
                            ls.IdStation
                        });

                    entity.HasIndex(c => new
                    {
                        c.FromStationId,
                        c.ToStationId,
                        c.IdMetroLine
                    }).IsUnique();
                });
            }

            //protected override void OnModelCreating(ModelBuilder modelBuilder)
            //{
            //    base.OnModelCreating(modelBuilder);
            //    modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            //}
    }
}
