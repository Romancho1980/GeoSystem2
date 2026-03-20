using GeoSystems.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Collections.Generic;
using System.Threading;

namespace GeoSystems.Infrastructure.Repositories.Data
{
    public class GeoSystemDbContext : DbContext
    {
        public GeoSystemDbContext(DbContextOptions<GeoSystemDbContext> options) : base(options) { }

        public DbSet<GeoSystem> GeoSystems { get; set; } = null!;
        public DbSet<ProxyGeoSystem> ProxyGeoSystems { get; set; } = null!;
        public DbSet<Aspect> Aspects { get; set; } = null!;
        public DbSet<Relation> Relations { get; set; } = null!;
        public DbSet<Geometry> Geometries { get; set; } = null!;
       

        public GeoSystemDbContext()
        {
            Database.EnsureDeleted();
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
             => optionsBuilder
                .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=GeoSystemDb;Trusted_Connection=True;ConnectRetryCount=0")
                .UseSeeding((context, _) =>
                {
                    var geoSystem1_exists = context.Set<GeoSystem>().FirstOrDefault(x => x.Name == "A");
                    var geoSystem2_exists = context.Set<GeoSystem>().FirstOrDefault(x => x.Name == "B");

                    GeoSystem geoSystem_1 = new GeoSystem { Id = Guid.NewGuid(), Name = "A", Rank = 1 };
                    GeoSystem geoSystem_2 = new GeoSystem { Id = Guid.NewGuid(), Name = "B", Rank = 2 };

                    ProxyGeoSystem proxyGS_1 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_ABC", GeoSystemId = geoSystem_1.Id };
                    ProxyGeoSystem proxyGS_2 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_B", GeoSystemId = geoSystem_1.Id };
                    ProxyGeoSystem proxyGS_3 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_A1", GeoSystemId = geoSystem_1.Id };
                    ProxyGeoSystem proxyGS_4 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_A2", GeoSystemId = geoSystem_1.Id };

                    ProxyGeoSystem proxyGS_5 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_A", GeoSystemId = geoSystem_2.Id };
                    ProxyGeoSystem proxyGS_6 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_C", GeoSystemId = geoSystem_2.Id };
                    ProxyGeoSystem proxyGS_7 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_B1", GeoSystemId = geoSystem_2.Id };
                    ProxyGeoSystem proxyGS_8 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_B2", GeoSystemId = geoSystem_2.Id };
                    ProxyGeoSystem proxyGS_9 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_ABC", GeoSystemId = geoSystem_2.Id };

                    Relation rl1 = new Relation { Id = Guid.NewGuid(), Name = "ProxyABC - A", ProxyGeoSystemId = proxyGS_1.Id };
                    Relation rl2 = new Relation { Id = Guid.NewGuid(), Name = "ProxyB - A", ProxyGeoSystemId = proxyGS_2.Id };
                    Relation rl3 = new Relation { Id = Guid.NewGuid(), Name = "ProxyA1 - A", ProxyGeoSystemId = proxyGS_3.Id };
                    Relation rl4 = new Relation { Id = Guid.NewGuid(), Name = "ProxyA2 - A", ProxyGeoSystemId = proxyGS_4.Id };
                    Relation rl5 = new Relation { Id = Guid.NewGuid(), Name = "ProxyA - B", ProxyGeoSystemId = proxyGS_5.Id };
                    Relation rl6 = new Relation { Id = Guid.NewGuid(), Name = "ProxyC - B", ProxyGeoSystemId = proxyGS_6.Id };
                    Relation rl7 = new Relation { Id = Guid.NewGuid(), Name = "ProxyB1 - B", ProxyGeoSystemId = proxyGS_7.Id };
                    Relation rl8 = new Relation { Id = Guid.NewGuid(), Name = "ProxyB2 - B", ProxyGeoSystemId = proxyGS_8.Id };
                    Relation rl9 = new Relation { Id = Guid.NewGuid(), Name = "ProxyABC - B", ProxyGeoSystemId = proxyGS_9.Id };

                    if (geoSystem1_exists == null)
                    {
                        
                        context.Set<GeoSystem>().Add(geoSystem_1);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_1);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_2);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_3);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_4);
                        context.Set<Relation>().Add(rl1);
                        context.Set<Relation>().Add(rl2);
                        context.Set<Relation>().Add(rl3);
                        context.Set<Relation>().Add(rl4);
                        context.SaveChanges();
                    }

                    if (geoSystem2_exists == null)
                    {
                        
                        context.Set<GeoSystem>().Add(geoSystem_2);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_5);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_6);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_7);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_8);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_9);
                        context.Set<Relation>().Add(rl5);
                        context.Set<Relation>().Add(rl6);
                        context.Set<Relation>().Add(rl7);
                        context.Set<Relation>().Add(rl8);
                        context.Set<Relation>().Add(rl9);
                        context.SaveChanges();
                    }

                    var geoSystemVisual1_exists = context.Set<GeoSystem>().FirstOrDefault(x => x.Name == "Михайловский сад");
                    var geoSystemVisual2_exists = context.Set<GeoSystem>().FirstOrDefault(x => x.Name == "Русский музей");

                  

                    GeoSystem geoSystemVisual1 = new GeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Михайловский сад",
                        Geometry = new Geometry()
                        { Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.94121625981974,30.330406255784098], [59.93932137720996,30.329526491227185], [59.93883687265075,30.336221284928275], [59.94074254938224,30.335320062699385]]}" }
                       
                       
                  
                    };

                    GeoSystem geoSystemVisual2 = new GeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Русский музей",
                        Geometry = new Geometry()
                        { Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.93928310307478,30.33021903103389], [59.93818488151949,30.329714775739205], [59.93818488151949,30.329714775739205], [59.93896073895123,30.33328760872327]]}" }
                 
                    
                    };

                    ProxyGeoSystem prx1_Visual1 = new ProxyGeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Михайловский замок",
                        GeoSystemId = geoSystemVisual1.Id,
                        Geometry = new Geometry()
                        {
                            Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.94075986612272,30.33603628778994], [59.94115821416875,30.338482462412014], [59.93999545620351,30.33958753252614], [59.939554028024205,30.336701475626132]]}"
                        }

                    };

                    Relation rl1_prx1_Visual1 = new Relation()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Соседняя система",
                        ProxyGeoSystemId = prx1_Visual1.Id,
                    };

                    ProxyGeoSystem prx2_Visual1 = new ProxyGeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Спас на Крови",
                        GeoSystemId = geoSystemVisual1.Id,
                        Geometry = new Geometry()
                        {
                            Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.94040811615376,30.328582857255427], [59.93983211233145,30.3283039075178], [59.939762129957884,30.329301689271496], [59.9403408265706,30.32958063900905]]}"
                        }
                    };

                    ProxyGeoSystem prx1_Visual2 = new ProxyGeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Корпус Бенуа",
                        GeoSystemId = geoSystemVisual2.Id,
                        Geometry = new Geometry()
                        {
                            Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.939167479042666,30.328304140356614], [59.93837611426619,30.327917902258356], [59.93817154088347,30.329559414175478], [59.93817154088347,30.329559414175478]]}"
                        }
                    };

                    ProxyGeoSystem prx2_Visual2 = new ProxyGeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Площадь Искусств ",
                        GeoSystemId = geoSystemVisual2.Id,
                        Geometry = new Geometry()
                        {
                            Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.93803032579165,30.329846639579774], [59.936934754383174,30.329353113120963], [59.93649050899308,30.333343980853762], [59.93756797681838,30.33388847011176]]}"
                        }
                    };
                
                    ProxyGeoSystem prxA_Visual2 = new ProxyGeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Михайловский сад",
                        GeoSystemId = geoSystemVisual2.Id,
                        Geometry = new Geometry()
                         { 
                             Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.94121625981974,30.330406255784098], [59.93932137720996,30.329526491227185], [59.93883687265075,30.336221284928275], [59.94074254938224,30.335320062699385]]}"
                        }

                    };
                    ProxyGeoSystem prxB_Visual1 = new ProxyGeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Русский музей",
                        GeoSystemId = geoSystemVisual1.Id,
                        Geometry = new Geometry()
                        { 
                            Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.93928310307478,30.33021903103389], [59.93818488151949,30.329714775739205], [59.93818488151949,30.329714775739205], [59.93896073895123,30.33328760872327]]}"
                        } 
                   

                    };

                    if (geoSystemVisual1_exists == null)
                    {
                        context.Set<GeoSystem>().Add(geoSystemVisual1);
                        context.Set<ProxyGeoSystem>().Add(prx1_Visual1);
                        context.Set<ProxyGeoSystem>().Add(prx2_Visual1);
                        context.Set<ProxyGeoSystem>().Add(prxB_Visual1);
                        context.Set<Relation>().Add(rl1_prx1_Visual1);
                        context.SaveChanges();
                    }

                    if (geoSystemVisual2_exists == null)
                    {
                        context.Set<GeoSystem>().Add(geoSystemVisual2);
                        context.Set<ProxyGeoSystem>().Add(prx1_Visual2);
                        context.Set<ProxyGeoSystem>().Add(prx2_Visual2);
                        context.Set<ProxyGeoSystem>().Add(prxA_Visual2);
                        context.SaveChanges();
                    }


                })
                .UseAsyncSeeding(async(context, _, cancellationToken) =>
                {
                    var geoSystem1_exists = context.Set<GeoSystem>().FirstOrDefaultAsync(x => x.Name == "A", cancellationToken);
                    var geoSystem2_exists = context.Set<GeoSystem>().FirstOrDefaultAsync(x => x.Name == "B", cancellationToken);

                    GeoSystem geoSystem_1 = new GeoSystem { Id = Guid.NewGuid(), Name = "A", Rank = 1 };
                    GeoSystem geoSystem_2 = new GeoSystem { Id = Guid.NewGuid(), Name = "B", Rank = 2 };

                    ProxyGeoSystem proxyGS_1 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_ABC", GeoSystemId = geoSystem_1.Id };
                    ProxyGeoSystem proxyGS_2 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_B", GeoSystemId = geoSystem_1.Id };
                    ProxyGeoSystem proxyGS_3 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_A1", GeoSystemId = geoSystem_1.Id };
                    ProxyGeoSystem proxyGS_4 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_A2", GeoSystemId = geoSystem_1.Id };

                    ProxyGeoSystem proxyGS_5 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_A", GeoSystemId = geoSystem_2.Id };
                    ProxyGeoSystem proxyGS_6 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_C", GeoSystemId = geoSystem_2.Id };
                    ProxyGeoSystem proxyGS_7 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_B1", GeoSystemId = geoSystem_2.Id };
                    ProxyGeoSystem proxyGS_8 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_B2", GeoSystemId = geoSystem_2.Id };
                    ProxyGeoSystem proxyGS_9 = new ProxyGeoSystem { Id = Guid.NewGuid(), Name = "ProxySystem_ABC", GeoSystemId = geoSystem_2.Id };

                    Relation rl1 = new Relation { Id = Guid.NewGuid(), Name = "ProxyABC - A", ProxyGeoSystemId = proxyGS_1.Id };
                    Relation rl2 = new Relation { Id = Guid.NewGuid(), Name = "ProxyB - A", ProxyGeoSystemId = proxyGS_2.Id };
                    Relation rl3 = new Relation { Id = Guid.NewGuid(), Name = "ProxyA1 - A", ProxyGeoSystemId = proxyGS_3.Id };
                    Relation rl4 = new Relation { Id = Guid.NewGuid(), Name = "ProxyA2 - A", ProxyGeoSystemId = proxyGS_4.Id };
                    Relation rl5 = new Relation { Id = Guid.NewGuid(), Name = "ProxyA - B", ProxyGeoSystemId = proxyGS_5.Id };
                    Relation rl6 = new Relation { Id = Guid.NewGuid(), Name = "ProxyC - B", ProxyGeoSystemId = proxyGS_6.Id };
                    Relation rl7 = new Relation { Id = Guid.NewGuid(), Name = "ProxyB1 - B", ProxyGeoSystemId = proxyGS_7.Id };
                    Relation rl8 = new Relation { Id = Guid.NewGuid(), Name = "ProxyB2 - B", ProxyGeoSystemId = proxyGS_8.Id };
                    Relation rl9 = new Relation { Id = Guid.NewGuid(), Name = "ProxyABC - B", ProxyGeoSystemId = proxyGS_9.Id };

                    if (geoSystem1_exists == null)
                    {                       
                        context.Set<GeoSystem>().Add(geoSystem_1);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_1);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_2);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_3);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_4);
                        context.Set<Relation>().Add(rl1);
                        context.Set<Relation>().Add(rl2);
                        context.Set<Relation>().Add(rl3);
                        context.Set<Relation>().Add(rl4);
                        await context.SaveChangesAsync(cancellationToken);
                    }

                    if (geoSystem2_exists == null)
                    {
                        context.Set<GeoSystem>().Add(geoSystem_2);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_5);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_6);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_7);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_8);
                        context.Set<ProxyGeoSystem>().Add(proxyGS_9);
                        context.Set<Relation>().Add(rl5);
                        context.Set<Relation>().Add(rl6);
                        context.Set<Relation>().Add(rl7);
                        context.Set<Relation>().Add(rl8);
                        context.Set<Relation>().Add(rl9);  
                        await context.SaveChangesAsync(cancellationToken);
                    }

                    var geoSystemVisual1_exists = context.Set<GeoSystem>().FirstOrDefaultAsync(x => x.Name == "Михайловский сад", cancellationToken);
                    var geoSystemVisual2_exists = context.Set<GeoSystem>().FirstOrDefaultAsync(x => x.Name == "Русский музей", cancellationToken);

                    GeoSystem geoSystemVisual1 = new GeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Михайловский сад",
                        Geometry = new Geometry()
                         { Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.94121625981974,30.330406255784098], [59.93932137720996,30.329526491227185], [59.93883687265075,30.336221284928275], [59.94074254938224,30.335320062699385]]}" }
                    
                    };

                     ProxyGeoSystem prx1_Visual1 = new ProxyGeoSystem()
                      {
                          Id = Guid.NewGuid(),
                          Name = "Михайловский замок",
                          GeoSystemId = geoSystemVisual1.Id,
                          Geometry = new Geometry()
                          {
                              Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.94075986612272,30.33603628778994], [59.94115821416875,30.338482462412014], [59.93999545620351,30.33958753252614], [59.939554028024205,30.336701475626132]]}"
                          }
                      };

                     Relation rl1_prx1_Visual1 = new Relation()
                     {
                        Id = Guid.NewGuid(),
                        Name = "Соседняя система",
                        ProxyGeoSystemId = prx1_Visual1.Id,
                     };

                    ProxyGeoSystem prx2_Visual1 = new ProxyGeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Спас на Крови",
                        GeoSystemId = geoSystemVisual1.Id,
                        Geometry = new Geometry()
                        {
                            Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.94040811615376,30.328582857255427], [59.93983211233145,30.3283039075178], [59.939762129957884,30.329301689271496], [59.9403408265706,30.32958063900905]]}"
                        }
                    };

                    GeoSystem geoSystemVisual2 = new GeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Русский музей",
                        Geometry = new Geometry()
                        { Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.93928310307478,30.33021903103389], [59.93818488151949,30.329714775739205], [59.93818488151949,30.329714775739205], [59.93896073895123,30.33328760872327]]}" }
                    };

                    ProxyGeoSystem prx1_Visual2 = new ProxyGeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Корпус Бенуа",
                        GeoSystemId = geoSystemVisual2.Id,
                        Geometry = new Geometry()
                        {
                            Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.939167479042666,30.328304140356614], [59.93837611426619,30.327917902258356], [59.93817154088347,30.329559414175478], [59.93817154088347,30.329559414175478]]}"
                        }
                    };

                    ProxyGeoSystem prx2_Visual2 = new ProxyGeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Площадь Искусств ",
                        GeoSystemId = geoSystemVisual2.Id,
                        Geometry = new Geometry()
                        {
                            Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.93803032579165,30.329846639579774], [59.936934754383174,30.329353113120963], [59.93649050899308,30.333343980853762], [59.93756797681838,30.33388847011176]]}"
                        }
                    };

                    ProxyGeoSystem prxA_Visual2 = new ProxyGeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Михайловский сад",
                        GeoSystemId = geoSystemVisual2.Id,
                        Geometry = new Geometry()
                        {
                            Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.94121625981974,30.330406255784098], [59.93932137720996,30.329526491227185], [59.93883687265075,30.336221284928275], [59.94074254938224,30.335320062699385]]}"
                        }
                      
                    };
                    ProxyGeoSystem prxB_Visual1 = new ProxyGeoSystem()
                    {
                        Id = Guid.NewGuid(),
                        Name = "Русский музей",
                        GeoSystemId = geoSystemVisual1.Id,
                        Geometry = new Geometry()
                         {
                             Border = "{\"type\":\"Polygon\",\"coordinates\":[[59.93928310307478,30.33021903103389], [59.93818488151949,30.329714775739205], [59.93818488151949,30.329714775739205], [59.93896073895123,30.33328760872327]]}"
                        }
                      
                    };

                    if (geoSystemVisual1_exists == null)
                    {
                        context.Set<GeoSystem>().Add(geoSystemVisual1);
                        context.Set<ProxyGeoSystem>().Add(prx1_Visual1);
                        context.Set<ProxyGeoSystem>().Add(prx2_Visual1);
                        context.Set<ProxyGeoSystem>().Add(prxB_Visual1);
                        context.Set<Relation>().Add(rl1_prx1_Visual1);
                        await context.SaveChangesAsync(cancellationToken);
                    }

                    if (geoSystemVisual2_exists == null)
                    {
                        context.Set<GeoSystem>().Add(geoSystemVisual2);
                        context.Set<ProxyGeoSystem>().Add(prx1_Visual2);
                        context.Set<ProxyGeoSystem>().Add(prx2_Visual2);
                        context.Set<ProxyGeoSystem>().Add(prxA_Visual2);
                        await context.SaveChangesAsync(cancellationToken);
                    }

                });    
        


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<BaseGeoSystem>().UseTpcMappingStrategy();
            //modelBuilder.Entity<ProxyGeoSystem>().UseTpcMappingStrategy();
            //modelBuilder.Entity<FormerProxyGeoSystem>().UseTpcMappingStrategy();

            modelBuilder.Entity<GeoSystem>().OwnsOne(p => p.Type);
            modelBuilder.Entity<ProxyGeoSystem>().OwnsOne(p => p.Type);
            modelBuilder.Entity<FormerProxyGeoSystem>().OwnsOne(p => p.Type);
            modelBuilder.Entity<GeoSystem>().OwnsMany(p => p.AltGeoSystems);
            modelBuilder.Entity<GeoSystem>().OwnsMany(p => p.ClassifierCodes);
            modelBuilder.Entity<GeoSystem>().OwnsMany(p => p.PreviousNames);

            modelBuilder
                .Entity<GeoSystem>()
                .Ignore(e => e.SubGeoSystems);
            modelBuilder
                .Entity<GeoSystem>()
                .Ignore (e => e.NeighboringGeoSystems);

            modelBuilder.Entity<GeoSystem>()
                .HasMany(prx => prx.ProxyGeoSystems)
                .WithOne(g => g.GeoSystem)
                .HasForeignKey(p => p.GeoSystemId);                        

            var eTypes = modelBuilder.Model.GetEntityTypes();
            foreach (var type in eTypes)
            {
                var foreignKeys = type.GetForeignKeys();
                foreach (var foreignKey in foreignKeys)
                {
                    foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
                }
            }
                       
          
        }
    }
   
}

