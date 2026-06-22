using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api_MVC_Task_Form.Migrations
{
    /// <inheritdoc />
    public partial class fd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Applicants",
                columns: table => new
                {
                    Applicant_Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Applicant_FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Applicant_Date_Of_Birth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Applicant_Age = table.Column<int>(type: "int", nullable: false),
                    Applicant_Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Applicant_Skills = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Applicant_Qualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Applicant_favourite_color = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Applicant_Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Applicant_Phone_Number = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Applicant_Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Applicant_PhotoPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Applicant_ResumePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Applicant_VideoPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Applicant_AudioPath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applicants", x => x.Applicant_Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Applicants");
        }
    }
}
