using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeFirstApproachDemo.Migrations
{
    /// <inheritdoc />
    public partial class fkaddedemp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Employees_Deptno",
                table: "Employees",
                column: "Deptno");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Departments_Deptno",
                table: "Employees",
                column: "Deptno",
                principalTable: "Departments",
                principalColumn: "DeptID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Departments_Deptno",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_Deptno",
                table: "Employees");
        }
    }
}
