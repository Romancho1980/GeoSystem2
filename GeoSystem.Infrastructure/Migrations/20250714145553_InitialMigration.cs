using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GeoSystems.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AltModelEndPoint",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BaseGeoSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HtmlUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaseEndPointUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AltModelEndPoint", x => new { x.BaseGeoSystemId, x.Id });
                });

            migrationBuilder.CreateTable(
                name: "Aspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HtmlDocUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndPointBaseUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaseGeoSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProxyGeoSystemFilterCriterion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SectionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AspectId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProxyGeoSystemFilterCriterion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProxyGeoSystemFilterCriterion_Aspects_AspectId",
                        column: x => x.AspectId,
                        principalTable: "Aspects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AltGeoContent",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CoordinateReferenceSystem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeoFormat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeometryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AltGeoContent", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClassifierCode",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GeoSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClassifierName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClassifierUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClassifierItemUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActual = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassifierCode", x => new { x.GeoSystemId, x.Id });
                });

            migrationBuilder.CreateTable(
                name: "FormerProxyGeoSystem",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameVariants = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    GeometryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateOnly>(type: "date", nullable: false),
                    GeoSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type_Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type_GeoNamesFeatureCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BorderWithGeoSystem = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SpatialPredicate = table.Column<int>(type: "int", nullable: false),
                    ProxyRank = table.Column<int>(type: "int", nullable: false),
                    AspectName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormerProxyGeoSystem", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Geometries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CoordinateReferenceSystem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Border = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BoundingBox = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Center = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DefaultContentInGeoJSON = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeoJsonStyle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GooJsonStyleType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    ExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeoSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Geometries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GeoSystems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameVariants = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    GeometryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Type_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type_Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type_GeoNamesFeatureCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeoSystems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GeoSystems_Geometries_GeometryId",
                        column: x => x.GeometryId,
                        principalTable: "Geometries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PreviousName",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GeoSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Start = table.Column<DateOnly>(type: "date", nullable: true),
                    End = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreviousName", x => new { x.GeoSystemId, x.Id });
                    table.ForeignKey(
                        name: "FK_PreviousName_GeoSystems_GeoSystemId",
                        column: x => x.GeoSystemId,
                        principalTable: "GeoSystems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProxyGeoSystems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameVariants = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    GeometryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GeoSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HtmlUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AspectId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Type_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type_Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type_GeoNamesFeatureCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BorderWithGeoSystem = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SpatialPredicate = table.Column<int>(type: "int", nullable: false),
                    ProxyRank = table.Column<int>(type: "int", nullable: false),
                    AspectName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProxyGeoSystems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProxyGeoSystems_Aspects_AspectId",
                        column: x => x.AspectId,
                        principalTable: "Aspects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProxyGeoSystems_GeoSystems_GeoSystemId",
                        column: x => x.GeoSystemId,
                        principalTable: "GeoSystems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProxyGeoSystems_Geometries_GeometryId",
                        column: x => x.GeometryId,
                        principalTable: "Geometries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Relations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Actual = table.Column<bool>(type: "bit", nullable: false),
                    EndActualTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProxyGeoSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FormerProxyGeoSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Relations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Relations_FormerProxyGeoSystem_FormerProxyGeoSystemId",
                        column: x => x.FormerProxyGeoSystemId,
                        principalTable: "FormerProxyGeoSystem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Relations_ProxyGeoSystems_ProxyGeoSystemId",
                        column: x => x.ProxyGeoSystemId,
                        principalTable: "ProxyGeoSystems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AltGeoContent_GeometryId",
                table: "AltGeoContent",
                column: "GeometryId");

            migrationBuilder.CreateIndex(
                name: "IX_Aspects_BaseGeoSystemId",
                table: "Aspects",
                column: "BaseGeoSystemId");

            migrationBuilder.CreateIndex(
                name: "IX_FormerProxyGeoSystem_GeometryId",
                table: "FormerProxyGeoSystem",
                column: "GeometryId");

            migrationBuilder.CreateIndex(
                name: "IX_FormerProxyGeoSystem_GeoSystemId",
                table: "FormerProxyGeoSystem",
                column: "GeoSystemId");

            migrationBuilder.CreateIndex(
                name: "IX_Geometries_GeoSystemId",
                table: "Geometries",
                column: "GeoSystemId");

            migrationBuilder.CreateIndex(
                name: "IX_GeoSystems_GeometryId",
                table: "GeoSystems",
                column: "GeometryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProxyGeoSystemFilterCriterion_AspectId",
                table: "ProxyGeoSystemFilterCriterion",
                column: "AspectId");

            migrationBuilder.CreateIndex(
                name: "IX_ProxyGeoSystems_AspectId",
                table: "ProxyGeoSystems",
                column: "AspectId");

            migrationBuilder.CreateIndex(
                name: "IX_ProxyGeoSystems_GeometryId",
                table: "ProxyGeoSystems",
                column: "GeometryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProxyGeoSystems_GeoSystemId",
                table: "ProxyGeoSystems",
                column: "GeoSystemId");

            migrationBuilder.CreateIndex(
                name: "IX_Relations_FormerProxyGeoSystemId",
                table: "Relations",
                column: "FormerProxyGeoSystemId");

            migrationBuilder.CreateIndex(
                name: "IX_Relations_ProxyGeoSystemId",
                table: "Relations",
                column: "ProxyGeoSystemId");

            migrationBuilder.AddForeignKey(
                name: "FK_AltGeoContent_Geometries_GeometryId",
                table: "AltGeoContent",
                column: "GeometryId",
                principalTable: "Geometries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassifierCode_GeoSystems_GeoSystemId",
                table: "ClassifierCode",
                column: "GeoSystemId",
                principalTable: "GeoSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FormerProxyGeoSystem_GeoSystems_GeoSystemId",
                table: "FormerProxyGeoSystem",
                column: "GeoSystemId",
                principalTable: "GeoSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FormerProxyGeoSystem_Geometries_GeometryId",
                table: "FormerProxyGeoSystem",
                column: "GeometryId",
                principalTable: "Geometries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Geometries_GeoSystems_GeoSystemId",
                table: "Geometries",
                column: "GeoSystemId",
                principalTable: "GeoSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GeoSystems_Geometries_GeometryId",
                table: "GeoSystems");

            migrationBuilder.DropTable(
                name: "AltGeoContent");

            migrationBuilder.DropTable(
                name: "AltModelEndPoint");

            migrationBuilder.DropTable(
                name: "ClassifierCode");

            migrationBuilder.DropTable(
                name: "PreviousName");

            migrationBuilder.DropTable(
                name: "ProxyGeoSystemFilterCriterion");

            migrationBuilder.DropTable(
                name: "Relations");

            migrationBuilder.DropTable(
                name: "FormerProxyGeoSystem");

            migrationBuilder.DropTable(
                name: "ProxyGeoSystems");

            migrationBuilder.DropTable(
                name: "Aspects");

            migrationBuilder.DropTable(
                name: "Geometries");

            migrationBuilder.DropTable(
                name: "GeoSystems");
        }
    }
}
