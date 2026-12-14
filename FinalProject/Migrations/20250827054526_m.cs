using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProject.Migrations
{
    /// <inheritdoc />
    public partial class m : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AuthorArticle_Articles_ArticleId",
                table: "AuthorArticle");

            migrationBuilder.DropForeignKey(
                name: "FK_AuthorArticle_Author_AuthorId",
                table: "AuthorArticle");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AuthorArticle",
                table: "AuthorArticle");

            migrationBuilder.RenameTable(
                name: "AuthorArticle",
                newName: "AuthorArticles");

            migrationBuilder.RenameIndex(
                name: "IX_AuthorArticle_ArticleId",
                table: "AuthorArticles",
                newName: "IX_AuthorArticles_ArticleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AuthorArticles",
                table: "AuthorArticles",
                columns: new[] { "AuthorId", "ArticleId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AuthorArticles_Articles_ArticleId",
                table: "AuthorArticles",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AuthorArticles_Author_AuthorId",
                table: "AuthorArticles",
                column: "AuthorId",
                principalTable: "Author",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AuthorArticles_Articles_ArticleId",
                table: "AuthorArticles");

            migrationBuilder.DropForeignKey(
                name: "FK_AuthorArticles_Author_AuthorId",
                table: "AuthorArticles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AuthorArticles",
                table: "AuthorArticles");

            migrationBuilder.RenameTable(
                name: "AuthorArticles",
                newName: "AuthorArticle");

            migrationBuilder.RenameIndex(
                name: "IX_AuthorArticles_ArticleId",
                table: "AuthorArticle",
                newName: "IX_AuthorArticle_ArticleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AuthorArticle",
                table: "AuthorArticle",
                columns: new[] { "AuthorId", "ArticleId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AuthorArticle_Articles_ArticleId",
                table: "AuthorArticle",
                column: "ArticleId",
                principalTable: "Articles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AuthorArticle_Author_AuthorId",
                table: "AuthorArticle",
                column: "AuthorId",
                principalTable: "Author",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
