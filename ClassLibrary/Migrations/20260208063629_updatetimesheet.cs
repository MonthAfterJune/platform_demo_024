using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClassLibrary.Migrations
{
    /// <inheritdoc />
    public partial class updatetimesheet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TimesheetContext_ServicePlanContext_ServicePlanId",
                table: "TimesheetContext");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TimesheetContext",
                table: "TimesheetContext");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ServicePlanContext",
                table: "ServicePlanContext");

            migrationBuilder.RenameTable(
                name: "TimesheetContext",
                newName: "Timesheets");

            migrationBuilder.RenameTable(
                name: "ServicePlanContext",
                newName: "ServicePlans");

            migrationBuilder.RenameIndex(
                name: "IX_TimesheetContext_ServicePlanId",
                table: "Timesheets",
                newName: "IX_Timesheets_ServicePlanId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Timesheets",
                table: "Timesheets",
                column: "TimesheetId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ServicePlans",
                table: "ServicePlans",
                column: "ServicePlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Timesheets_ServicePlans_ServicePlanId",
                table: "Timesheets",
                column: "ServicePlanId",
                principalTable: "ServicePlans",
                principalColumn: "ServicePlanId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Timesheets_ServicePlans_ServicePlanId",
                table: "Timesheets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Timesheets",
                table: "Timesheets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ServicePlans",
                table: "ServicePlans");

            migrationBuilder.RenameTable(
                name: "Timesheets",
                newName: "TimesheetContext");

            migrationBuilder.RenameTable(
                name: "ServicePlans",
                newName: "ServicePlanContext");

            migrationBuilder.RenameIndex(
                name: "IX_Timesheets_ServicePlanId",
                table: "TimesheetContext",
                newName: "IX_TimesheetContext_ServicePlanId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TimesheetContext",
                table: "TimesheetContext",
                column: "TimesheetId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ServicePlanContext",
                table: "ServicePlanContext",
                column: "ServicePlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_TimesheetContext_ServicePlanContext_ServicePlanId",
                table: "TimesheetContext",
                column: "ServicePlanId",
                principalTable: "ServicePlanContext",
                principalColumn: "ServicePlanId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
