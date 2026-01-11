using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoginSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddJitRoleAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrganizationalRole",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "JitRoleAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    GrantedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Reason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    ApprovedById = table.Column<string>(type: "TEXT", nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    RevokedById = table.Column<string>(type: "TEXT", nullable: true),
                    RevokedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JitRoleAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JitRoleAssignments_AspNetUsers_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_JitRoleAssignments_AspNetUsers_RevokedById",
                        column: x => x.RevokedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_JitRoleAssignments_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JitAccessRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RequesterId = table.Column<string>(type: "TEXT", nullable: false),
                    RequestedRoleName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    RequestedDurationMinutes = table.Column<int>(type: "INTEGER", nullable: false),
                    Justification = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    ReviewedById = table.Column<string>(type: "TEXT", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ReviewNotes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    JitAssignmentId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JitAccessRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JitAccessRequests_AspNetUsers_RequesterId",
                        column: x => x.RequesterId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JitAccessRequests_AspNetUsers_ReviewedById",
                        column: x => x.ReviewedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_JitAccessRequests_JitRoleAssignments_JitAssignmentId",
                        column: x => x.JitAssignmentId,
                        principalTable: "JitRoleAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JitAccessRequests_JitAssignmentId",
                table: "JitAccessRequests",
                column: "JitAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_JitAccessRequests_RequestedAt",
                table: "JitAccessRequests",
                column: "RequestedAt");

            migrationBuilder.CreateIndex(
                name: "IX_JitAccessRequests_RequesterId",
                table: "JitAccessRequests",
                column: "RequesterId");

            migrationBuilder.CreateIndex(
                name: "IX_JitAccessRequests_ReviewedById",
                table: "JitAccessRequests",
                column: "ReviewedById");

            migrationBuilder.CreateIndex(
                name: "IX_JitAccessRequests_Status",
                table: "JitAccessRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_JitRoleAssignments_ApprovedById",
                table: "JitRoleAssignments",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_JitRoleAssignments_ExpiresAt",
                table: "JitRoleAssignments",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_JitRoleAssignments_RevokedById",
                table: "JitRoleAssignments",
                column: "RevokedById");

            migrationBuilder.CreateIndex(
                name: "IX_JitRoleAssignments_RoleName",
                table: "JitRoleAssignments",
                column: "RoleName");

            migrationBuilder.CreateIndex(
                name: "IX_JitRoleAssignments_UserId",
                table: "JitRoleAssignments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_JitRoleAssignments_UserId_RoleName_IsActive",
                table: "JitRoleAssignments",
                columns: new[] { "UserId", "RoleName", "IsActive" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JitAccessRequests");

            migrationBuilder.DropTable(
                name: "JitRoleAssignments");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "OrganizationalRole",
                table: "AspNetUsers");
        }
    }
}
