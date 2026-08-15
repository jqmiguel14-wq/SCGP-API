using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SCGP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarTipoPagoYOrigenIngreso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Crear la tabla TiposPago
            migrationBuilder.CreateTable(
                name: "TiposPago",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposPago", x => x.Id);
                });

            // 2. Crear la tabla OrigenesIngreso
            migrationBuilder.CreateTable(
                name: "OrigenesIngreso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrigenesIngreso", x => x.Id);
                });

            // 3. Insertar registros por defecto en las nuevas tablas de catálogo
            migrationBuilder.Sql(@"
                INSERT INTO ""TiposPago"" (""Nombre"", ""Activo"") VALUES 
                ('Efectivo', true),
                ('Tarjeta de Crédito', true),
                ('Tarjeta de Débito', true),
                ('Transferencia', true),
                ('Otro', true);

                INSERT INTO ""OrigenesIngreso"" (""Nombre"", ""Activo"") VALUES 
                ('Salario', true),
                ('Freelance', true),
                ('Inversiones', true),
                ('Venta', true),
                ('Otro', true);
            ");

            // 4. Modificar la tabla Gastos
            migrationBuilder.DropColumn(
                name: "TipoPago",
                table: "Gastos");

            migrationBuilder.AddColumn<int>(
                name: "TipoPagoId",
                table: "Gastos",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql(@"UPDATE ""Gastos"" SET ""TipoPagoId"" = 1 WHERE ""TipoPagoId"" IS NULL OR ""TipoPagoId"" = 0;");

            // 5. Modificar la tabla Ingresos
            migrationBuilder.DropForeignKey(
                name: "FK_Ingresos_Categorias_CategoriaId",
                table: "Ingresos");

            migrationBuilder.DropColumn(
                name: "Origen",
                table: "Ingresos");

            migrationBuilder.RenameColumn(
                name: "CategoriaId",
                table: "Ingresos",
                newName: "OrigenIngresoId");

            migrationBuilder.RenameIndex(
                name: "IX_Ingresos_CategoriaId",
                table: "Ingresos",
                newName: "IX_Ingresos_OrigenIngresoId");

            migrationBuilder.Sql(@"UPDATE ""Ingresos"" SET ""OrigenIngresoId"" = 1;");

            // 6. Crear índices
            migrationBuilder.CreateIndex(
                name: "IX_Gastos_TipoPagoId",
                table: "Gastos",
                column: "TipoPagoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrigenesIngreso_Nombre",
                table: "OrigenesIngreso",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TiposPago_Nombre",
                table: "TiposPago",
                column: "Nombre",
                unique: true);

            // 7. Crear Foreign Keys
            migrationBuilder.AddForeignKey(
                name: "FK_Gastos_TiposPago_TipoPagoId",
                table: "Gastos",
                column: "TipoPagoId",
                principalTable: "TiposPago",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ingresos_OrigenesIngreso_OrigenIngresoId",
                table: "Ingresos",
                column: "OrigenIngresoId",
                principalTable: "OrigenesIngreso",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gastos_TiposPago_TipoPagoId",
                table: "Gastos");

            migrationBuilder.DropForeignKey(
                name: "FK_Ingresos_OrigenesIngreso_OrigenIngresoId",
                table: "Ingresos");

            migrationBuilder.DropTable(
                name: "OrigenesIngreso");

            migrationBuilder.DropTable(
                name: "TiposPago");

            migrationBuilder.DropIndex(
                name: "IX_Gastos_TipoPagoId",
                table: "Gastos");

            migrationBuilder.DropColumn(
                name: "TipoPagoId",
                table: "Gastos");

            migrationBuilder.RenameColumn(
                name: "OrigenIngresoId",
                table: "Ingresos",
                newName: "CategoriaId");

            migrationBuilder.RenameIndex(
                name: "IX_Ingresos_OrigenIngresoId",
                table: "Ingresos",
                newName: "IX_Ingresos_CategoriaId");

            migrationBuilder.AddColumn<string>(
                name: "Origen",
                table: "Ingresos",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TipoPago",
                table: "Gastos",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingresos_Categorias_CategoriaId",
                table: "Ingresos",
                column: "CategoriaId",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
