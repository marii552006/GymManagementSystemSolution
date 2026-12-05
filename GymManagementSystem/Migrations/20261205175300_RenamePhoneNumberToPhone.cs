using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class RenamePhoneNumberToPhone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. حذف أي Check Constraint مرتبط بالاسم القديم PhoneNumber تلقائياً
            migrationBuilder.Sql(@"
                DECLARE @sql NVARCHAR(MAX) = N'';
                SELECT @sql += N'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(parent_object_id)) + '.' + QUOTENAME(OBJECT_NAME(parent_object_id)) + 
                               N' DROP CONSTRAINT ' + QUOTENAME(name) + ';'
                FROM sys.check_constraints
                WHERE definition LIKE '%PhoneNumber%';
                EXEC sp_executesql @sql;
            ");

            // 2. تغيير اسم العمود والـ Index في جدول Trainers
            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "Trainers",
                newName: "Phone");

            migrationBuilder.RenameIndex(
                name: "IX_Trainers_PhoneNumber",
                table: "Trainers",
                newName: "IX_Trainers_Phone");

            // 3. تغيير اسم العمود والـ Index في جدول Members
            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "Members",
                newName: "Phone");

            migrationBuilder.RenameIndex(
                name: "IX_Members_PhoneNumber",
                table: "Members",
                newName: "IX_Members_Phone");

            // 4. إعادة إضافة الـ Check Constraint بالاسم الجديد Phone
            migrationBuilder.AddCheckConstraint(
                name: "CK_Trainers_Phone",
                table: "Trainers",
                sql: "[Phone] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Members_Phone",
                table: "Members",
                sql: "[Phone] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Trainers_Phone",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Members_Phone",
                table: "Members");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "Trainers",
                newName: "PhoneNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Trainers_Phone",
                table: "Trainers",
                newName: "IX_Trainers_PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "Members",
                newName: "PhoneNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Members_Phone",
                table: "Members",
                newName: "IX_Members_PhoneNumber");
        }
    }
}