using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Shop.Infrastructure.Migrations.DemoShop
{
    public partial class DemoShop : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Logs",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    header = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                    method = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                    path = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                    queryString = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                    RequestBody = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    host = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                    clientIp = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                    statusCode = table.Column<int>(type: "int", unicode: false, nullable: false),
                    transactionDate = table.Column<DateTime>(type: "datetime2", unicode: false, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Logs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    codigo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false),
                    unidades = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: false),
                    stock = table.Column<int>(type: "int", nullable: false),
                    precioUnitario = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    tipo = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: false),
                    marca = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Producto__40F9A2077F076D42", x => x.codigo);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Logs");

            migrationBuilder.DropTable(
                name: "Productos");
        }
    }
}
