using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ativadade_2_290526.Services
{
  public class Estacionamento
{
    private const int TotalVagas = 10;

    private readonly List<Veiculo> veiculos = new();
    private readonly List<RegistroHistorico> historico = new();

    public void RegistrarEntrada()
    {
        if (veiculos.Count >= TotalVagas)
        {
            Console.WriteLine("Estacionamento lotado.");
            return;
        }

        Console.Write("Digite a placa: ");
        string placa = Console.ReadLine()!.Trim().ToUpper();

        if (string.IsNullOrWhiteSpace(placa))
        {
            Console.WriteLine("Placa inválida.");
            return;
        }

        if (PlacaExiste(placa))
        {
            Console.WriteLine("Já existe um veículo com essa placa.");
            return;
        }

        Console.Write("Digite o modelo: ");
        string modelo = Console.ReadLine()!.Trim();

        if (string.IsNullOrWhiteSpace(modelo))
        {
            Console.WriteLine("Modelo inválido.");
            return;
        }

        DateTime horaEntrada = LerHora("Digite a hora de entrada: ");

        Veiculo veiculo = new Veiculo(placa, modelo, horaEntrada);
        veiculos.Add(veiculo);

        Console.WriteLine("Veículo cadastrado com sucesso.");
    }

    public void RegistrarSaida()
    {
        Console.Write("Digite a placa: ");
        string placa = Console.ReadLine()!.Trim().ToUpper();

        Veiculo? veiculo = BuscarVeiculoPorPlaca(placa);

        if (veiculo == null)
        {
            Console.WriteLine("Veículo não encontrado.");
            return;
        }

        DateTime horaSaida = LerHora("Digite a hora de saída: ");

        if (horaSaida < veiculo.HoraEntrada)
        {
            horaSaida = horaSaida.AddDays(1);
        }

        TimeSpan tempo = horaSaida - veiculo.HoraEntrada;
        decimal valor = CalcularValor(tempo);

        historico.Add(new RegistroHistorico(
            veiculo.Placa,
            veiculo.Modelo,
            veiculo.HoraEntrada,
            horaSaida,
            tempo,
            valor
        ));

        veiculos.Remove(veiculo);

        ExibirTicket(veiculo, horaSaida, tempo, valor);
    }

    public void ListarVeiculos()
    {
        if (veiculos.Count == 0)
        {
            Console.WriteLine("Nenhum veículo estacionado.");
            return;
        }

        Console.WriteLine("VEÍCULOS ESTACIONADOS");

        foreach (Veiculo veiculo in veiculos)
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Placa: {veiculo.Placa}");
            Console.WriteLine($"Modelo: {veiculo.Modelo}");
            Console.WriteLine($"Entrada: {veiculo.HoraEntrada:HH:mm}");
        }
    }

    public void MostrarVagas()
    {
        Console.WriteLine($"Total de vagas: {TotalVagas}");
        Console.WriteLine($"Vagas ocupadas: {veiculos.Count}");
        Console.WriteLine($"Vagas livres: {TotalVagas - veiculos.Count}");
    }

    public void PesquisarVeiculo()
    {
        Console.Write("Digite a placa: ");
        string placa = Console.ReadLine()!.Trim().ToUpper();

        Veiculo? veiculo = BuscarVeiculoPorPlaca(placa);

        if (veiculo == null)
        {
            Console.WriteLine("Veículo não encontrado.");
            return;
        }

        Console.WriteLine("VEÍCULO ENCONTRADO");
        Console.WriteLine($"Placa: {veiculo.Placa}");
        Console.WriteLine($"Modelo: {veiculo.Modelo}");
        Console.WriteLine($"Entrada: {veiculo.HoraEntrada:HH:mm}");
    }

    public void MostrarHistorico()
    {
        if (historico.Count == 0)
        {
            Console.WriteLine("Nenhum histórico registrado.");
            return;
        }

        foreach (RegistroHistorico item in historico)
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Placa: {item.Placa}");
            Console.WriteLine($"Modelo: {item.Modelo}");
            Console.WriteLine($"Entrada: {item.HoraEntrada:HH:mm}");
            Console.WriteLine($"Saída: {item.HoraSaida:HH:mm}");
            Console.WriteLine($"Tempo: {item.TempoEstacionado.Hours}h {item.TempoEstacionado.Minutes}min");
            Console.WriteLine($"Valor pago: R$ {item.ValorPago:F2}");
        }
    }

    public void MostrarFaturamento()
    {
        decimal total = 0;

        foreach (RegistroHistorico item in historico)
        {
            total += item.ValorPago;
        }

        Console.WriteLine($"Faturamento total: R$ {total:F2}");
    }

    private bool PlacaExiste(string placa)
    {
        foreach (Veiculo veiculo in veiculos)
        {
            if (veiculo.Placa == placa)
            {
                return true;
            }
        }

        return false;
    }

    private Veiculo? BuscarVeiculoPorPlaca(string placa)
    {
        foreach (Veiculo veiculo in veiculos)
        {
            if (veiculo.Placa == placa)
            {
                return veiculo;
            }
        }

        return null;
    }

    private decimal CalcularValor(TimeSpan tempo)
    {
        double horas = tempo.TotalHours;

        if (horas <= 1)
        {
            return 10;
        }
        else if (horas <= 3)
        {
            return 20;
        }
        else
        {
            return 35;
        }
    }

    private DateTime LerHora(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string entrada = Console.ReadLine()!.Trim();

            if (int.TryParse(entrada, out int hora) && hora >= 0 && hora <= 23)
            {
                return DateTime.Today.AddHours(hora);
            }

            Console.WriteLine("Hora inválida. Digite um número entre 0 e 23.");
        }
    }

    private void ExibirTicket(Veiculo veiculo, DateTime horaSaida, TimeSpan tempo, decimal valor)
    {
        Console.WriteLine();
        Console.WriteLine("TICKET");
        Console.WriteLine($"Placa: {veiculo.Placa}");
        Console.WriteLine($"Modelo: {veiculo.Modelo}");
        Console.WriteLine($"Entrada: {veiculo.HoraEntrada:HH:mm}");
        Console.WriteLine($"Saída: {horaSaida:HH:mm}");
        Console.WriteLine($"Tempo: {tempo.Hours}h {tempo.Minutes}min");
        Console.WriteLine($"Valor a pagar: R$ {valor:F2}");
    }
}
}