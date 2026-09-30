using Financeiro.Domain.Entities;

namespace Financeiro.Domain.Tests.Entities;

public class PerfilFinanceiroTests
{
    [Fact]
    public void Aportar_ComSaldoSuficiente_TransfereParaReserva()
    {
        var perfil = PerfilFinanceiro.Criar(Guid.NewGuid(), saldoDisponivel: 1000m, reservaValorAtual: 500m);

        perfil.Aportar(300m);

        Assert.Equal(700m, perfil.SaldoDisponivel);
        Assert.Equal(800m, perfil.Reserva.ValorAtual);
    }

    [Fact]
    public void Aportar_ComSaldoInsuficiente_LancaExcecao()
    {
        var perfil = PerfilFinanceiro.Criar(Guid.NewGuid(), saldoDisponivel: 100m, reservaValorAtual: 500m);

        var ex = Assert.Throws<InvalidOperationException>(() => perfil.Aportar(200m));
        Assert.Contains("Saldo disponível insuficiente", ex.Message);
    }

    [Fact]
    public void Aportar_ComValorZero_LancaExcecao()
    {
        var perfil = PerfilFinanceiro.Criar(Guid.NewGuid(), saldoDisponivel: 1000m, reservaValorAtual: 500m);

        var ex = Assert.Throws<ArgumentException>(() => perfil.Aportar(0m));
        Assert.Contains("deve ser maior que zero", ex.Message);
    }

    [Fact]
    public void Aportar_ComValorNegativo_LancaExcecao()
    {
        var perfil = PerfilFinanceiro.Criar(Guid.NewGuid(), saldoDisponivel: 1000m, reservaValorAtual: 500m);

        var ex = Assert.Throws<ArgumentException>(() => perfil.Aportar(-100m));
        Assert.Contains("deve ser maior que zero", ex.Message);
    }

    [Fact]
    public void Aportar_AtualizaDataAtualizacaoSaldo()
    {
        var perfil = PerfilFinanceiro.Criar(Guid.NewGuid(), saldoDisponivel: 1000m, reservaValorAtual: 500m);
        var dataAntes = perfil.DataAtualizacaoSaldo;

        Thread.Sleep(10);
        perfil.Aportar(100m);

        Assert.True(perfil.DataAtualizacaoSaldo > dataAntes);
    }

    [Fact]
    public void Retirar_ComReservaSuficiente_TransfereParaConta()
    {
        var perfil = PerfilFinanceiro.Criar(Guid.NewGuid(), saldoDisponivel: 1000m, reservaValorAtual: 500m);

        perfil.Retirar(200m);

        Assert.Equal(1200m, perfil.SaldoDisponivel);
        Assert.Equal(300m, perfil.Reserva.ValorAtual);
    }

    [Fact]
    public void Retirar_ComReservaInsuficiente_LancaExcecao()
    {
        var perfil = PerfilFinanceiro.Criar(Guid.NewGuid(), saldoDisponivel: 1000m, reservaValorAtual: 100m);

        var ex = Assert.Throws<InvalidOperationException>(() => perfil.Retirar(200m));
        Assert.Contains("Reserva insuficiente", ex.Message);
    }

    [Fact]
    public void Retirar_ComValorZero_LancaExcecao()
    {
        var perfil = PerfilFinanceiro.Criar(Guid.NewGuid(), saldoDisponivel: 1000m, reservaValorAtual: 500m);

        var ex = Assert.Throws<ArgumentException>(() => perfil.Retirar(0m));
        Assert.Contains("deve ser maior que zero", ex.Message);
    }

    [Fact]
    public void Retirar_ComValorNegativo_LancaExcecao()
    {
        var perfil = PerfilFinanceiro.Criar(Guid.NewGuid(), saldoDisponivel: 1000m, reservaValorAtual: 500m);

        var ex = Assert.Throws<ArgumentException>(() => perfil.Retirar(-100m));
        Assert.Contains("deve ser maior que zero", ex.Message);
    }

    [Fact]
    public void Retirar_AtualizaDataAtualizacaoSaldo()
    {
        var perfil = PerfilFinanceiro.Criar(Guid.NewGuid(), saldoDisponivel: 1000m, reservaValorAtual: 500m);
        var dataAntes = perfil.DataAtualizacaoSaldo;

        Thread.Sleep(10);
        perfil.Retirar(100m);

        Assert.True(perfil.DataAtualizacaoSaldo > dataAntes);
    }

    [Fact]
    public void Aportar_TodoSaldoDisponivel_LeavesZero()
    {
        var perfil = PerfilFinanceiro.Criar(Guid.NewGuid(), saldoDisponivel: 1000m, reservaValorAtual: 500m);

        perfil.Aportar(1000m);

        Assert.Equal(0m, perfil.SaldoDisponivel);
        Assert.Equal(1500m, perfil.Reserva.ValorAtual);
    }

    [Fact]
    public void Retirar_TodaReserva_LeavesZero()
    {
        var perfil = PerfilFinanceiro.Criar(Guid.NewGuid(), saldoDisponivel: 1000m, reservaValorAtual: 500m);

        perfil.Retirar(500m);

        Assert.Equal(1500m, perfil.SaldoDisponivel);
        Assert.Equal(0m, perfil.Reserva.ValorAtual);
    }

    [Fact]
    public void AportarERetirar_EmSequencia_MantémAtomicidade()
    {
        var perfil = PerfilFinanceiro.Criar(Guid.NewGuid(), saldoDisponivel: 1000m, reservaValorAtual: 500m);
        var saldoInicial = perfil.SaldoDisponivel;
        var reservaInicial = perfil.Reserva.ValorAtual;

        perfil.Aportar(300m);
        perfil.Retirar(300m);

        Assert.Equal(saldoInicial, perfil.SaldoDisponivel);
        Assert.Equal(reservaInicial, perfil.Reserva.ValorAtual);
    }
}
