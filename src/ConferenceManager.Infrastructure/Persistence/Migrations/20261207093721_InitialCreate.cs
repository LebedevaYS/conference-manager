using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ConferenceManager.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Venues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    Capacity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Venues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Conferences",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Abbreviation = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Website = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    VenueId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conferences_Venues_VenueId",
                        column: x => x.VenueId,
                        principalTable: "Venues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Committees",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Type = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    ConferenceId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Committees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Committees_Conferences_ConferenceId",
                        column: x => x.ConferenceId,
                        principalTable: "Conferences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Milestones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Comment = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    ConferenceId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Milestones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Milestones_Conferences_ConferenceId",
                        column: x => x.ConferenceId,
                        principalTable: "Conferences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CommitteeMembers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Organization = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Position = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Degree = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    AcademicTitle = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    CommitteeId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommitteeMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommitteeMembers_Committees_CommitteeId",
                        column: x => x.CommitteeId,
                        principalTable: "Committees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Venues",
                columns: new[] { "Id", "Address", "Capacity", "City", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "пр. Большевиков, д. 22", 600, "Санкт-Петербург", "СПбГУТ им. проф. М.А. Бонч-Бруевича" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Петербургское шоссе, д. 64/1", 3000, "Санкт-Петербург", "Конгресс-центр «Экспофорум»" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "ул. Университетская, д. 1", 900, "Иннополис", "Университет Иннополис" }
                });

            migrationBuilder.InsertData(
                table: "Conferences",
                columns: new[] { "Id", "Abbreviation", "EndDate", "Name", "StartDate", "Status", "VenueId", "Website" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000001"), "ИСТ-2026", new DateTime(2026, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Информационные системы и технологии в цифровой экономике", new DateTime(2026, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "CallForPapers", new Guid("11111111-1111-1111-1111-111111111111"), "https://ist-conf.example.ru" },
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000002"), "ТИТ-2025", new DateTime(2025, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Телекоммуникационные и информационные технологии", new DateTime(2025, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "InProgress", new Guid("22222222-2222-2222-2222-222222222222"), "https://tit-conf.example.ru" },
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000003"), "AI-2024", new DateTime(2024, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Искусственный интеллект в прикладных задачах", new DateTime(2024, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", new Guid("33333333-3333-3333-3333-333333333333"), null }
                });

            migrationBuilder.InsertData(
                table: "Committees",
                columns: new[] { "Id", "ConferenceId", "Description", "Type" },
                values: new object[,]
                {
                    { new Guid("cccccccc-0000-0000-0000-000000000001"), new Guid("aaaaaaaa-0000-0000-0000-000000000001"), "Подготовка и проведение мероприятия", "Organizing" },
                    { new Guid("cccccccc-0000-0000-0000-000000000002"), new Guid("aaaaaaaa-0000-0000-0000-000000000001"), "Рецензирование докладов и формирование программы", "Program" },
                    { new Guid("cccccccc-0000-0000-0000-000000000003"), new Guid("aaaaaaaa-0000-0000-0000-000000000002"), "Логистика и техническое обеспечение", "Organizing" }
                });

            migrationBuilder.InsertData(
                table: "Milestones",
                columns: new[] { "Id", "Comment", "ConferenceId", "Date", "Title" },
                values: new object[,]
                {
                    { new Guid("bbbbbbbb-0000-0000-0000-000000000001"), "Регистрация открыта на сайте конференции", new Guid("aaaaaaaa-0000-0000-0000-000000000001"), new DateTime(2025, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Начало приёма заявок" },
                    { new Guid("bbbbbbbb-0000-0000-0000-000000000002"), null, new Guid("aaaaaaaa-0000-0000-0000-000000000001"), new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Окончание приёма заявок" },
                    { new Guid("bbbbbbbb-0000-0000-0000-000000000003"), null, new Guid("aaaaaaaa-0000-0000-0000-000000000002"), new DateTime(2025, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Публикация программы" }
                });

            migrationBuilder.InsertData(
                table: "CommitteeMembers",
                columns: new[] { "Id", "AcademicTitle", "CommitteeId", "Degree", "Email", "FullName", "Organization", "Position", "Role" },
                values: new object[,]
                {
                    { new Guid("dddddddd-0000-0000-0000-000000000001"), null, new Guid("cccccccc-0000-0000-0000-000000000001"), null, "lebedeva@example.ru", "Лебедева Юлия Сергеевна", "СПбГУТ", "Секретарь оргкомитета", "Chairman" },
                    { new Guid("dddddddd-0000-0000-0000-000000000002"), "доцент", new Guid("cccccccc-0000-0000-0000-000000000002"), "к.т.н.", "sabayar@example.ru", "Эль Сабаяр Шевченко Нидал", "СПбГУТ", "Старший преподаватель", "Chairman" },
                    { new Guid("dddddddd-0000-0000-0000-000000000003"), "профессор", new Guid("cccccccc-0000-0000-0000-000000000002"), "д.т.н.", "ivanov@example.ru", "Иванов Пётр Андреевич", "СПбГУТ", "Профессор", "Member" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CommitteeMembers_CommitteeId",
                table: "CommitteeMembers",
                column: "CommitteeId");

            migrationBuilder.CreateIndex(
                name: "IX_Committees_ConferenceId",
                table: "Committees",
                column: "ConferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_Conferences_Abbreviation_StartDate",
                table: "Conferences",
                columns: new[] { "Abbreviation", "StartDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Conferences_VenueId",
                table: "Conferences",
                column: "VenueId");

            migrationBuilder.CreateIndex(
                name: "IX_Milestones_ConferenceId",
                table: "Milestones",
                column: "ConferenceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CommitteeMembers");

            migrationBuilder.DropTable(
                name: "Milestones");

            migrationBuilder.DropTable(
                name: "Committees");

            migrationBuilder.DropTable(
                name: "Conferences");

            migrationBuilder.DropTable(
                name: "Venues");
        }
    }
}
