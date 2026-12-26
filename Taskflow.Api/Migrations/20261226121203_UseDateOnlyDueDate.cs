using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Taskflow.Api.Migrations
{
    /// <inheritdoc />
    public partial class UseDateOnlyDueDate : Migration
    {
        /// <inheritdoc />
        // Written by hand: the default conversion uses the connection's time zone, which can move a date by a day.
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                ALTER TABLE "TaskItems" ALTER COLUMN "DueDate" TYPE date
                USING ("DueDate" AT TIME ZONE 'UTC')::date;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                ALTER TABLE "TaskItems" ALTER COLUMN "DueDate" TYPE timestamp with time zone
                USING "DueDate"::timestamp AT TIME ZONE 'UTC';
                """);
        }
    }
}
