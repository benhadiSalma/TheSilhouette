using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheSilhouette.Data.Migrations;

/// <inheritdoc />
public partial class _20261217163249_AddClothingStyleAndFavorite : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsFavorite",
            table: "ClothingItems",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "Style",
            table: "ClothingItems",
            type: "nvarchar(30)",
            maxLength: 30,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsFavorite",
            table: "ClothingItems");

        migrationBuilder.DropColumn(
            name: "Style",
            table: "ClothingItems");
    }
}
