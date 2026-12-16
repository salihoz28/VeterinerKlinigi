using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerKlinigi.Migrations;

public partial class KlinikSaatleriEklendi : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "KlinikCalismaSaatleri",
            columns: table => new
            {
                Gun = table.Column<int>(type: "integer", nullable: false),
                Acik = table.Column<bool>(type: "boolean", nullable: false),
                Acilis = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                Kapanis = table.Column<TimeOnly>(type: "time without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_KlinikCalismaSaatleri", x => x.Gun);
            });

        // Mevcut hekim aralıklarını daraltma. Atama olmayan gün kapalı başlar.
        migrationBuilder.Sql("""
            INSERT INTO "KlinikCalismaSaatleri" ("Gun", "Acik", "Acilis", "Kapanis")
            SELECT g.gun, COUNT(m."Id") > 0,
                   COALESCE(MIN(m."BaslangicSaati"), TIME '09:00'),
                   COALESCE(MAX(m."BitisSaati"), TIME '18:00')
            FROM generate_series(0, 6) AS g(gun)
            LEFT JOIN "VeterinerMusaitlikleri" AS m ON m."Gun" = g.gun
            GROUP BY g.gun;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "KlinikCalismaSaatleri");
    }
}
