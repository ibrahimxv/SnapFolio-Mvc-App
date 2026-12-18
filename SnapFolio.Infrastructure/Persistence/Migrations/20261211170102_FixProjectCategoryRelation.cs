using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SnapFolio.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixProjectCategoryRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ProjectCategoryId1",
                table: "Projects",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ProjectCategoryId1",
                table: "Projects",
                column: "ProjectCategoryId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_ProjectCategories_ProjectCategoryId1",
                table: "Projects",
                column: "ProjectCategoryId1",
                principalTable: "ProjectCategories",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projects_ProjectCategories_ProjectCategoryId1",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Projects_ProjectCategoryId1",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ProjectCategoryId1",
                table: "Projects");
        }
    }
}
