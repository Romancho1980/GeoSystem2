using GeoSystems.Domain.LeafletModel;
using GeoSystems.Domain.Model;
using GeoSystems.Infrastructure.Repositories;
using GeoSystems.Infrastructure.Repositories.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Json;

namespace Infrastructure.Tests
{
    public class CRUD_OperationsTest
    {
        /*  private GeoSystemDbContext GetDatabase()
          {
              var options = new DbContextOptionsBuilder<GeoSystemDbContext>()
                  .UseInMemoryDatabase(Guid.NewGuid().ToString())
                  .Options;
              return new GeoSystemDbContext(options);
          }

          [Fact]
          public async void CanRetrieveGeoSystem()
          {
              //Arrange 
              using var context = GetDatabase();
              context.Database.EnsureDeleted();
              context.Database.EnsureCreated();
              var repository = new GeoSystemRepository(context);

              // Создание двух геосистем: Геосистема_А и Геосистем_B
              GeoSystem geoSystem_1 = new GeoSystem
              {
                  Name = "System_A"
              };
              GeoSystem geoSystem_2 = new GeoSystem
              {
                  Name = "System_B"
              };

              // Создание прокси геосистем для Геосистемы_А и добавление их в свойство NeighboringGeoSystems (соседи для геосистемы, т.е. с кем граничит)
              ProxyGeoSystem proxyGS_1 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_ABC",
                  Type = new GeoSystemType { Name = "1" }
              };
              ProxyGeoSystem proxyGS_2 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_B"
              };
              ProxyGeoSystem proxyGS_3 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_A1"
              };
              ProxyGeoSystem proxyGS_4 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_A2",


              };
              geoSystem_1.ProxyGeoSystems.Add(proxyGS_1);
              geoSystem_1.ProxyGeoSystems.Add(proxyGS_2);
              geoSystem_1.ProxyGeoSystems.Add(proxyGS_3);
              geoSystem_1.ProxyGeoSystems.Add(proxyGS_4);

              // Создание прокси геосистем для Геосистемы_B и добавление их в свойство NeighboringGeoSystems (соседи для геосистемы, т.е. с кем граничит)
              ProxyGeoSystem proxyGS_5 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_A"
              };
              ProxyGeoSystem proxyGS_6 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_C"
              };
              ProxyGeoSystem proxyGS_7 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_B1"
              };
              ProxyGeoSystem proxyGS_8 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_B2"
              };
              geoSystem_2.ProxyGeoSystems.Add(proxyGS_1);    
              geoSystem_2.ProxyGeoSystems.Add(proxyGS_5);
              geoSystem_2.ProxyGeoSystems.Add(proxyGS_6);
              geoSystem_2.ProxyGeoSystems.Add(proxyGS_7);
              geoSystem_2.ProxyGeoSystems.Add(proxyGS_8);

              context.GeoSystems.AddRange(geoSystem_1,geoSystem_2);
              //context.ProxyGeoSystems.AddRange(proxyGS_1, proxyGS_2, proxyGS_3, proxyGS_4, proxyGS_5, proxyGS_6, proxyGS_7,proxyGS_8);


              context.SaveChanges();
              context.ChangeTracker.Clear();
              //Act
             // var geoSystems = context.GeoSystems.Include(nbg => nbg.NeighboringGeoSystems).ToList();
              var geoSystems = context.GeoSystems.ToList();
              //var proxyGeoSystems = context.ProxyGeoSystems.ToList();

              var geo1 = context.GeoSystems.Where(gs => gs.Name == "System_A").Include(gs => gs.ProxyGeoSystems).FirstOrDefault();
              var geo2 = context.GeoSystems.Where(gs => gs.Name == "System_B").Include(gs => gs.ProxyGeoSystems).FirstOrDefault();

              //Assert
              Assert.NotNull(geoSystems);
              Assert.Equal(2,geoSystems.Count);
              //  Assert.Equal(8,proxyGeoSystems.Count);
              //Assert.Equal(4, geo1.GetGeoSystemsByType("1").Count);
              Assert.Equal(5, geo2.ProxyGeoSystems.Count);
              //Assert.Equal(4, geo1.ProxyGeoSystems.Count);

              //Assert.Equal("ada", geoSystem_1.NeighboringGeoSystems[0].Name);

          }
          [Fact]
          public async void TryToGetGeoSystem()
          {
              // Arrange
              using var context = GetDatabase();
              var repository = new GeoSystemRepository(context);

              GeoSystem geoSystem_1 = new GeoSystem
              {
                  Name = "A"
              };
              GeoSystem geoSystem_2 = new GeoSystem
              {
                  Name = "B"
              };

              ProxyGeoSystem prx1 = new ProxyGeoSystem
              {
                  Name = "prx1"
              };
              ProxyGeoSystem prx2 = new ProxyGeoSystem
              {
                  Name = "prx2"
              };
              ProxyGeoSystem prx3 = new ProxyGeoSystem
              {
                  Name = "prx3"
              };

              geoSystem_1.ProxyGeoSystems.Add(prx1);
              geoSystem_1.ProxyGeoSystems.Add(prx2);

              context.SaveChanges();
              context.ChangeTracker.Clear();

              prx1.Id = Guid.NewGuid();
              prx2.Id = Guid.NewGuid();
              geoSystem_2.ProxyGeoSystems.Add(prx1);
              geoSystem_2.ProxyGeoSystems.Add(prx2);

              await repository.AddGeoSystemAsync(geoSystem_1);
              await repository.AddGeoSystemAsync(geoSystem_2);

              context.SaveChanges();
              context.ChangeTracker.Clear();

              // Act 
              var geo1 = await repository.GetGeoSystemAsync(geoSystem_1.Id);
              var geo2 = await repository.GetGeoSystemAsync(geoSystem_2.Id);

              context.ChangeTracker.Clear();

              // Assert
              Assert.Equal("A",geo1.Name);
              Assert.Equal("B",geo2.Name);
              Assert.Equal(2, geo2.ProxyGeoSystems.Count);
  //            Assert.Equal(2, geo1.ProxyGeoSystems.Count);
              //Assert.Equal(1, geo2.ProxyGeoSystems.Count);

          }
          [Fact]
          public async void TryToGetGeoSystem_Relations()
          {
              //Arrange 
              using var context = GetDatabase();
              var repository = new GeoSystemRepository(context);

              // Создание двух геосистем: Геосистема_А и Геосистем_B
              GeoSystem geoSystem_1 = new GeoSystem
              {
                  Name = "A",
              };
              GeoSystem geoSystem_2 = new GeoSystem
              {
                  Name = "B",
              };

              // Создание прокси геосистем для Геосистемы_А и добавление их в свойство NeighboringGeoSystems (соседи для геосистемы, т.е. с кем граничит)
              ProxyGeoSystem proxyGS_1 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_ABC",
                  Type = new GeoSystemType { Name = "1" }
              };
              ProxyGeoSystem proxyGS_2 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_B"
              };
              ProxyGeoSystem proxyGS_3 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_A1"
              };
              ProxyGeoSystem proxyGS_4 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_A2",
              };

              geoSystem_1.ProxyGeoSystems.Add(proxyGS_1);
              geoSystem_1.ProxyGeoSystems.Add(proxyGS_2);
              geoSystem_1.ProxyGeoSystems.Add(proxyGS_3);
              geoSystem_1.ProxyGeoSystems.Add(proxyGS_4);

              // Создание прокси геосистем для Геосистемы_B и добавление их в свойство NeighboringGeoSystems (соседи для геосистемы, т.е. с кем граничит)
              ProxyGeoSystem proxyGS_5 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_A"
              };
              ProxyGeoSystem proxyGS_6 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_C"
              };
              ProxyGeoSystem proxyGS_7 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_B1"
              };
              ProxyGeoSystem proxyGS_8 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_B2"
              };
              ProxyGeoSystem proxyGS_9 = new ProxyGeoSystem
              {
                  Name = "ProxySystem_ABC"
              };
              geoSystem_2.ProxyGeoSystems.Add(proxyGS_5);
              geoSystem_2.ProxyGeoSystems.Add(proxyGS_6);
              geoSystem_2.ProxyGeoSystems.Add(proxyGS_7);
              geoSystem_2.ProxyGeoSystems.Add(proxyGS_8);
              geoSystem_2.ProxyGeoSystems.Add(proxyGS_9);

              //Создание relation для прокси геосистем
              Relation rl1 = new Relation
              {
                  Name = "ProxyABC - A",
              };
              Relation rl2 = new Relation
              {
                  Name = "ProxyB - A"
              };
              Relation rl3 = new Relation
              {
                  Name = "ProxyA1 - A"
              };
              Relation rl4 = new Relation
              {
                  Name = "ProxyA2 - A"
              };
              proxyGS_1.Relationships.Add(rl1);
              proxyGS_2.Relationships.Add(rl2);
              proxyGS_3.Relationships.Add(rl3);
              proxyGS_4.Relationships.Add(rl4);

              Relation rl5 = new Relation
              {
                  Name = "ProxyA - B"
              };
              Relation rl6 = new Relation
              {
                  Name = "ProxyC - B"
              };
              Relation rl7 = new Relation
              {
                  Name = "ProxyB1 - B"
              };
              Relation rl8 = new Relation
              {
                  Name = "ProxyB2 - B"
              };
              Relation rl9 = new Relation
              {
                  Name = "ProxyABC - B"
              };
              proxyGS_5.Relationships.Add(rl5);
              proxyGS_6.Relationships.Add(rl6);   
              proxyGS_7.Relationships.Add(rl7);
              proxyGS_8.Relationships.Add(rl8);
              proxyGS_9.Relationships.Add(rl9);

              await repository.AddGeoSystemAsync(geoSystem_1);
              await repository.AddGeoSystemAsync(geoSystem_2);

              context.SaveChanges();
              context.ChangeTracker.Clear();

              //Act
              var geo1 = await repository.GetGeoSystemAsync(geoSystem_1.Id);
              var geo2 = await repository.GetGeoSystemAsync(geoSystem_2.Id);

              context.ChangeTracker.Clear();

              //Assert
              Console.WriteLine("Hello world!");

              Assert.Equal(2, context.GeoSystems.Count());
              Assert.Equal("A", geo1.Name);
              Assert.Equal("B", geo2.Name);
              Assert.Equal(4,geo1.ProxyGeoSystems.Count());
              Assert.Equal("ProxySystem_A1", geo1.ProxyGeoSystems[2].Name);
              Assert.Equal(5, geo2.ProxyGeoSystems.Count());
              Assert.Equal("ProxySystem_B1", geo2.ProxyGeoSystems[1].Name);

              Assert.Equal(1, geo1.ProxyGeoSystems[0].Relationships.Count());
              Assert.Equal(1, geo1.ProxyGeoSystems[2].Relationships.Count());
              Assert.Equal("ProxyA2 - A", geo1.ProxyGeoSystems[3].Relationships[0].Name);

              Assert.Equal(1, geo2.ProxyGeoSystems[0].Relationships.Count());
              Assert.Equal(1, geo2.ProxyGeoSystems[1].Relationships.Count());
              Assert.Equal(1, geo2.ProxyGeoSystems[4].Relationships.Count());
              Assert.Equal("ProxyABC - B", geo2.ProxyGeoSystems[4].Relationships[0].Name);
          }*/
        [Fact]
        public async void TryToConvert()
        {
            //Arrange
            GeoSystem geoSystem = new GeoSystem();
            geoSystem.Name = "AAA";
            geoSystem.Id = Guid.NewGuid();
            geoSystem.Geometry = new Geometry()
            {
                Border = "[[59.94121625981974,30.330406255784098], [59.93932137720996,30.329526491227185], [59.93883687265075,30.336221284928275], [59.94074254938224,30.335320062699385]]"
            };
            
            //Act
            var geoJson = ConverterToLeaflet.Convert(geoSystem);

            Assert.Equal(true, true);
        }
    }
}