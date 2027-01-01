using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BuildingBlocksProject.Migrations
{
    /// <inheritdoc />
    public partial class AddImageLinkToSellingRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageLink",
                table: "SellingRequest",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageLink",
                table: "SellingRequest");
        }
    }
}
