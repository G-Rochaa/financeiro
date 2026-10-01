namespace Financeiro.Application.DTOs;

/// <summary>Limites de entrada da API (alinhados às colunas do banco).</summary>
public static class LimitesEntrada
{
    public const int NomeMaximo = 150;
    public const int EmailMaximo = 200;
    public const int SenhaMinimo = 8;
    public const int SenhaMaximo = 72; // BCrypt só considera os primeiros 72 bytes
    public const int DescricaoMaximo = 200;
    public const int CategoriaMaximo = 100;

    public const double ValorMinimo = 0.01;
    public const double ValorMaximo = 1_000_000_000;

    public const int ParcelasMinimo = 1;
    public const int ParcelasMaximo = 120;

    public const int MesesProjecaoMinimo = 1;
    public const int MesesProjecaoMaximo = 60;

    public const int DiaReferenciaMinimo = 1;
    public const int DiaReferenciaMaximo = 28;
}
