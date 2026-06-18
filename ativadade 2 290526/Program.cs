using ativadade_2_290526.services;
using ativadade_2_290526.models;

Estacionamento estacionamento = new Estacionamento();
int opcao;

do
{
    Console.WriteLine();
    Console.WriteLine("MENU ESTACIONAMENTO");
    Console.WriteLine("1 - Entrada de veículo");
    Console.WriteLine("2 - Saída de veículo");
    Console.WriteLine("3 - Listar veículos");
    Console.WriteLine("4 - Mostrar vagas");
    Console.WriteLine("5 - Pesquisar veículo");
    Console.WriteLine("6 - Mostrar histórico");
    Console.WriteLine("7 - Mostrar faturamento total");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha: ");

    bool opcaoValida = int.TryParse(Console.ReadLine(), out opcao);

    if (!opcaoValida)
    {
        Console.WriteLine("Opção inválida.");
        continue;
    }

    Console.WriteLine();

    switch (opcao)
    {
        case 1:
            estacionamento.RegistrarEntrada();
            break;

        case 2:
            estacionamento.RegistrarSaida();
            break;

        case 3:
            estacionamento.ListarVeiculos();
            break;

        case 4:
            estacionamento.MostrarVagas();
            break;

        case 5:
            estacionamento.PesquisarVeiculo();
            break;

        case 6:
            estacionamento.MostrarHistorico();
            break;

        case 7:
            estacionamento.MostrarFaturamento();
            break;

        case 0:
            Console.WriteLine("Sistema encerrado.");
            break;

        default:
            Console.WriteLine("Opção inválida.");
            break;
    }

} while (opcao != 0);