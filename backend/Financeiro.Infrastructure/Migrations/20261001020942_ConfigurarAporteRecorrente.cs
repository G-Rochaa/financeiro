using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Financeiro.Infrastructure.Migrations;

/// <inheritdoc />
public partial class ConfigurarAporteRecorrente : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Comandos separados: SQL Server valida o batch inteiro e rejeita coluna ainda não criada.
        migrationBuilder.Sql(
            "ALTER TABLE [AportesRecorrentes] ADD [FrequenciaNova] nvarchar(20) NULL;");
        migrationBuilder.Sql(
            "UPDATE [AportesRecorrentes] SET [FrequenciaNova] = CASE [Frequencia] WHEN 1 THEN N'Mensal' ELSE N'Mensal' END;");
        migrationBuilder.Sql(
            "ALTER TABLE [AportesRecorrentes] DROP COLUMN [Frequencia];");
        migrationBuilder.Sql(
            "EXEC sp_rename N'AportesRecorrentes.FrequenciaNova', N'Frequencia', N'COLUMN';");
        migrationBuilder.Sql(
            "ALTER TABLE [AportesRecorrentes] ALTER COLUMN [Frequencia] nvarchar(20) NOT NULL;");

        migrationBuilder.AlterColumn<string>(
            name: "Descricao",
            table: "AportesRecorrentes",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.CreateIndex(
            name: "IX_AportesRecorrentes_UsuarioId",
            table: "AportesRecorrentes",
            column: "UsuarioId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_AportesRecorrentes_UsuarioId",
            table: "AportesRecorrentes");

        migrationBuilder.Sql(
            "ALTER TABLE [AportesRecorrentes] ADD [FrequenciaAntiga] int NULL;");
        migrationBuilder.Sql(
            "UPDATE [AportesRecorrentes] SET [FrequenciaAntiga] = CASE [Frequencia] WHEN N'Mensal' THEN 1 ELSE 1 END;");
        migrationBuilder.Sql(
            "ALTER TABLE [AportesRecorrentes] DROP COLUMN [Frequencia];");
        migrationBuilder.Sql(
            "EXEC sp_rename N'AportesRecorrentes.FrequenciaAntiga', N'Frequencia', N'COLUMN';");
        migrationBuilder.Sql(
            "ALTER TABLE [AportesRecorrentes] ALTER COLUMN [Frequencia] int NOT NULL;");

        migrationBuilder.AlterColumn<string>(
            name: "Descricao",
            table: "AportesRecorrentes",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(200)",
            oldMaxLength: 200);
    }
}
