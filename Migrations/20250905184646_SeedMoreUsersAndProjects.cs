using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProjectInfosAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedMoreUsersAndProjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Avatar", "Email", "JoinedAt", "Name", "Password" },
                values: new object[] { "https://static.wikitide.net/deathbattlewiki/2/28/Portrait.monkeydluffy.png", "luffy@test.com", "2020-08-01", "Monkey D. Luffy", "L1234567" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Avatar", "Email", "JoinedAt", "Name", "Password", "Team" },
                values: new object[,]
                {
                    { 2, "https://static.wikitide.net/deathbattlewiki/6/63/Portrait.roronoazoro.png", "zoro@test.com", "2019-05-12", "Roronora Zoro", "Z1234567", "QA" },
                    { 3, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRwDcj95wl0wXfJQol3hpBNix072Kw10ooAtQ&s", "nami@test.com", "2020-07-20", "Nami Nami", "N1234567", "Design" }
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "BugsCount", "DurationInDays", "MadeDadeline", "Name", "Score", "UserId" },
                values: new object[,]
                {
                    { 4, 2, 25, true, "Project QA", 83, 2 },
                    { 5, 4, 35, false, "Testing", 72, 2 },
                    { 6, 1, 18, true, "UX Navigation", 88, 3 },
                    { 7, 0, 12, true, "Styling", 94, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Avatar", "Email", "JoinedAt", "Name", "Password" },
                values: new object[] { "https://avatarfiles.alphacoders.com/164/thumb-164632.jpg", "test@test.com", "2018-10-01", "Test Test", "P@ssw0rd!" });
        }
    }
}
