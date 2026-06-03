using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesafioEstacionamento
{
    public class Estacionamento
    {
        private const int Vagas = 10;
        private List<Veiculo> veiculosOcupados = new List<Veiculo>();
        private decimal faturamentoTotal = 0;

        public int VagasTotais => Vagas;
        public int VagasOcupadas => veiculosOcupados.Count;
        public int VagasLivres => Vagas - veiculosOcupados.Count;

        // 1 - Entrada de Veículo
        public bool AdicionarVeiculo(Veiculo novoVeiculo)
        {
            if (VagasLivres <= 0)
            {
                Console.WriteLine("Desculpe, o estacionamento está lotado!");
                return false;
            }

            if (veiculosOcupados.Any(v => v.Placa == novoVeiculo.Placa))
            {
                Console.WriteLine("Erro: Já existe um veículo com esta placa no estacionamento.");
                return false;
            }

            veiculosOcupados.Add(novoVeiculo);
            Console.WriteLine("\nVeículo cadastrado com sucesso!");
            return true;
        }

        // 2 - Saída de Veículo
        public void ProcessarSaida(string placa, DateTime horaSaida)
        {
            placa = placa.ToUpper();
            Veiculo veiculo = veiculosOcupados.FirstOrDefault(v => v.Placa == placa)!;

            if (veiculo == null)
            {
                Console.WriteLine("Veículo não encontrado.");
                return;
            }

            // Extra: Mostrar tempo exato estacionado
            TimeSpan tempoEstacionado = horaSaida - veiculo.HoraEntrada;

            // Se o usuário digitou uma hora de saída menor que a de entrada, gera um erro de validação
            if (tempoEstacionado.TotalHours < 0)
            {
                Console.WriteLine("Erro: A hora de saída não pode ser menor que a hora de entrada.");
                return;
            }

            // Regra de Negócio de Valores
            decimal valorAPagar = CalcularPreco(tempoEstacionado.TotalHours);
            faturamentoTotal += valorAPagar;

            // Extra: Exibir Ticket
            Console.WriteLine("\n======= TICKET DE SAÍDA =======");
            Console.WriteLine($"Modelo: {veiculo.Modelo} | Placa: {veiculo.Placa}");
            Console.WriteLine($"Entrada: {veiculo.HoraEntrada:HH:mm} | Saída: {horaSaida:HH:mm}");
            Console.WriteLine($"Tempo Total: {(int)tempoEstacionado.TotalHours}h e {tempoEstacionado.Minutes}min");
            Console.WriteLine($"VALOR A PAGAR: R$ {valorAPagar:F2}");
            Console.WriteLine("===============================");

            // Libera a vaga removendo da lista
            veiculosOcupados.Remove(veiculo);
        }

        private decimal CalcularPreco(double totalHoras)
        {
            if (totalHoras <= 1) return 10.00m;
            if (totalHoras <= 3) return 20.00m;
            return 35.00m;
        }

        // 3 - Listar Veículos
        public void ListarVeiculos()
        {
            if (veiculosOcupados.Count == 0)
            {
                Console.WriteLine("Não há veículos estacionados no momento.");
                return;
            }

            Console.WriteLine("\n--- VEÍCULOS ESTACIONADOS ---");
            foreach (var v in veiculosOcupados)
            {
                Console.WriteLine($"Placa: {v.Placa} | Modelo: {v.Modelo} | Entrada: {v.HoraEntrada:HH:mm}");
            }
        }

        // Extra: Mostrar Faturamento
        public void ExibirFaturamento()
        {
            Console.WriteLine($"\nFaturamento Total Acumulado: R$ {faturamentoTotal:F2}");
        }
    }
}
