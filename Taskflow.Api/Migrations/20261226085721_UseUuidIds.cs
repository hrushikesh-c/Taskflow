using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Taskflow.Api.Migrations
{
    /// <inheritdoc />
    public partial class UseUuidIds : Migration
    {
        /// <inheritdoc />
        // Written by hand: PostgreSQL can't cast integer to uuid, so the generated AlterColumn calls fail.
        // Needs PostgreSQL 18 or newer for uuidv7().
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                ALTER TABLE "Projects" ADD COLUMN "NewId" uuid;
                ALTER TABLE "TaskItems" ADD COLUMN "NewId" uuid, ADD COLUMN "NewProjectId" uuid;

                -- Shift each ID's timestamp into the past, so existing rows keep their order.
                UPDATE "Projects" SET "NewId" = uuidv7("CreatedAtUtc" - now());

                -- Tasks have no creation date, so space them one second apart in the order of their old IDs.
                UPDATE "TaskItems" AS t
                SET "NewId" = uuidv7((t."Id" - (SELECT max("Id") FROM "TaskItems")) * interval '1 second'),
                    "NewProjectId" = p."NewId"
                FROM "Projects" AS p
                WHERE p."Id" = t."ProjectId";

                -- Dropping the old columns also drops their keys and index. TaskItems first, because it references Projects.
                ALTER TABLE "TaskItems" DROP COLUMN "ProjectId", DROP COLUMN "Id";
                ALTER TABLE "Projects" DROP COLUMN "Id";

                ALTER TABLE "Projects" RENAME COLUMN "NewId" TO "Id";
                ALTER TABLE "TaskItems" RENAME COLUMN "NewId" TO "Id";
                ALTER TABLE "TaskItems" RENAME COLUMN "NewProjectId" TO "ProjectId";

                ALTER TABLE "Projects" ADD CONSTRAINT "PK_Projects" PRIMARY KEY ("Id");
                ALTER TABLE "TaskItems" ADD CONSTRAINT "PK_TaskItems" PRIMARY KEY ("Id");
                ALTER TABLE "TaskItems" ALTER COLUMN "ProjectId" SET NOT NULL;
                ALTER TABLE "TaskItems" ADD CONSTRAINT "FK_TaskItems_Projects_ProjectId"
                    FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE CASCADE;
                CREATE INDEX "IX_TaskItems_ProjectId" ON "TaskItems" ("ProjectId");
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException(
                "UseUuidIds can't be undone because the old integer IDs are gone. Restore a backup instead.");
        }
    }
}
