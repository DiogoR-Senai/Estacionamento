using System;
using DesafioEstacionamento;

class Program
{
    static void Main(string[] args)
    {
        Estacionamento estacionamento = new Estacionamento();
        bool exibirMenu = true;

        while (exibirMenu)
        {
            Console.Clear();
            Console.WriteLine("1 - Entrada de veículo");
            Console.WriteLine("2 - Saída de veículo");
            Console.WriteLine("3 - Listar veículos");
            Console.WriteLine("4 - Mostrar vagas");
            Console.WriteLine("5 - Ver Faturamento (Extra)"); // Ponto extra!
            Console.WriteLine("0 - Sair");
            Console.Write("\nEscolha uma opção: ");

            string opcao = Console.ReadLine()!;

            switch (opcao)
            {
                case "1":
                    Console.Write("Digite a placa: ");
                    string placa = Console.ReadLine()!;

                    Console.Write("Digite o modelo: ");
                    string modelo = Console.ReadLine()!;

                    Console.Write("Digite a hora de entrada (Ex: 08:30 ou 14:00): ");
                    if (DateTime.TryParse(Console.ReadLine(), out DateTime horaEntrada))
                    {
                        Veiculo novoVeiculo = new Veiculo(placa, modelo, horaEntrada);
                        estacionamento.AdicionarVeiculo(novoVeiculo);
                    }
                    else
                    {
                        Console.WriteLine("Formato de hora inválido!");
                    }
                    break;

                case "2":
                    Console.Write("Digite a placa do veículo para saída: ");
                    string placaSaida = Console.ReadLine()!;

                    Console.Write("Digite a hora de saída (Ex: 11:45 ou 18:00): ");
                    if (DateTime.TryParse(Console.ReadLine(), out DateTime horaSaida))
                    {
                        estacionamento.ProcessarSaida(placaSaida, horaSaida);
                    }
                    else
                    {
                        Console.WriteLine("Formato de hora inválido!");
                    }
                    break;

                case "3":
                    estacionamento.ListarVeiculos();
                    break;

                case "4":
                    Console.WriteLine($"\nTotal de vagas: {estacionamento.VagasTotais}");
                    Console.WriteLine($"Vagas ocupadas: {estacionamento.VagasOcupadas}");
                    Console.WriteLine($"Vagas livres: {estacionamento.VagasLivres}");
                    break;

                case "5":
                    estacionamento.ExibirFaturamento();
                    break;

                case "0":
                    exibirMenu = false;
                    Console.WriteLine("Encerrando o sistema...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            if (exibirMenu)
            {
                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}