using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Flux.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddInviteCodeToWorkspace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InviteCode",
                table: "Workspaces",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InviteCode",
                table: "Workspaces");
        }
    }
}
