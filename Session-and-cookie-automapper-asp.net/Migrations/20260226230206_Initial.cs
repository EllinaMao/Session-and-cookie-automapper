using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Session_and_cookie_automapper_asp.net.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Articles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PublishedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AuthorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Articles_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "FullName" },
                values: new object[,]
                {
                    { 1, "Саша Астаповка" },
                    { 2, "Георгий Носочков" }
                });

            migrationBuilder.InsertData(
                table: "Articles",
                columns: new[] { "Id", "AuthorId", "Content", "PublishedDate", "Title" },
                values: new object[,]
                {
                    { 1, 1, "Данте главный герой серии Devil May Cry. Сын демона Спарды и земной женщины Евы. У него есть старший брат-близнец Вергилий. Данте - никто иной, как охотник на демонов; он гоняется за теми, кто убил его мать и поработил брата.", new DateTime(2026, 2, 20, 14, 30, 0, 0, DateTimeKind.Unspecified), "Божественная комедия" },
                    { 2, 2, "Ли Сан выглядит как довольно щуплый высокий мужчина. Его лицо всегда выглядит бесконечно уставшим, об этом дают понять огромные синяки под глазами и не сходящая с Ли Сана угрюмая гримаса.\r\n\r\nОдет он в классическую форму Грешника Компании Лимбус, носит красный галстук и имеет нашивку \"No.1\" на плаще. Также всегда при нем и личный кинжал.", new DateTime(2026, 2, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), "Ли Сан" },
                    { 3, 2, "Насколько я знаю, И Исан - первый 00, у которого уникальное здравомыслие. А также первый ID, который полностью инвертирует условия получения/потери здравомыслия. Негативный навык монеты 3 делает его первым 00, у которого есть Негативные Монеты, а? И условия финальной силы заставляют его \"выбрасывать орла\", это концептуально интересно ID\r\n\r\nПроигрышные ID в столкновениях подпитывают SP врагов, а это значит, что их конкретная ниша - это 1) Враги с негативными монетами и 2) Встречи с аномалиями. Не стоит ожидать, что он будет потрясающим для обычных боев и боссов, таких как кровожадные демоны из Канто 7", new DateTime(2026, 2, 26, 18, 15, 0, 0, DateTimeKind.Unspecified), "Уникальное здравомыслие И Исана\r\n" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_AuthorId",
                table: "Articles",
                column: "AuthorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Articles");

            migrationBuilder.DropTable(
                name: "Authors");
        }
    }
}
