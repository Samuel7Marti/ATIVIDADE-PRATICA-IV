using System;
using Estacionamento.Enums;

namespace Estacionamento.Models
{
    /// <summary>
    /// Classe que representa o ticket de permanência de um veículo no estacionamento.
    /// </summary>
    public class Ticket
    {
        // Propriedades do Ticket
        public int Id { get; set; }
        public Veiculo Veiculo { get; set; } // Objeto do veículo associado
        public string Vaga { get; set; } // Identificador da vaga
        public DateTime HorarioEntrada { get; set; } // Horário de entrada
        public DateTime? HorarioSaida { get; set; } // Horário de saída (Nullable)
        public decimal ValorTotal { get; set; } // Valor total calculado na saída
        public bool EstaPago { get; set; } // Controla o status do ticket (Aberto/Pago)

        /// <summary>
        /// Construtor para criar um novo Ticket no momento da entrada do veículo.
        /// </summary>
        public Ticket(Veiculo veiculo, string vaga)
        {
            Veiculo = veiculo ?? throw new ArgumentNullException(nameof(veiculo), "O veículo não pode ser nulo.");
            Vaga = string.IsNullOrWhiteSpace(vaga) ? throw new ArgumentException("A vaga deve ser informada.", nameof(vaga)) : vaga.Trim();
            HorarioEntrada = DateTime.Now; // Registra o momento exato de entrada
            EstaPago = false; // O ticket inicia com o status em aberto
        }

        /// <summary>
        /// Construtor secundário utilizado para quando os dados do ticket forem carregados do banco de dados SQL Server.
        /// </summary>
        public Ticket(int id, Veiculo veiculo, string vaga, DateTime horarioEntrada, DateTime? horarioSaida, decimal valorTotal, bool estaPago)
        {
            Id = id;
            Veiculo = veiculo;
            Vaga = vaga;
            HorarioEntrada = horarioEntrada;
            HorarioSaida = horarioSaida;
            ValorTotal = valorTotal;
            EstaPago = estaPago;
        }

        /// <summary>
        /// Registra a saída do veículo e calcula o valor da cobrança com as regras de negócio.
        /// </summary>
        public void RegistrarSaida()
        {
            if (EstaPago)
                throw new InvalidOperationException("Este ticket já foi pago e encerrado.");

            HorarioSaida = DateTime.Now; // Registra o horário atual da saída
            
            // 1. Calcula o tempo total de permanência no estacionamento
            TimeSpan tempoPermanencia = HorarioSaida.Value - HorarioEntrada;
            double totalMinutos = tempoPermanencia.TotalMinutes;

            // REGRA DE NEGÓCIO: Até 15 minutos é considerado tolerância (não há cobrança)
            if (totalMinutos <= 15)
            {
                ValorTotal = 0.00m;
                return;
            }

            // REGRA DE NEGÓCIO: Cobrança por hora
            int horasCobradas = (int)tempoPermanencia.TotalHours;
            int minutosRestantes = tempoPermanencia.Minutes;

            // REGRA DE NEGÓCIO: Frações acima de 30 minutos contam como uma nova hora cheia
            if (minutosRestantes > 30)
            {
                horasCobradas++;
            }
            // Caso especial: Se passou dos 15 minutos de tolerância mas o tempo total ainda é menor ou igual a 30 minutos, 
            // cobra-se pelo menos o valor correspondente a 1 hora.
            else if (horasCobradas == 0 && totalMinutos > 15)
            {
                horasCobradas = 1;
            }

            // 2. Calcula o valor final com base nas horas apuradas e na regra do tipo de veículo
            ValorTotal = Veiculo.CalcularValor(horasCobradas);
        }
    }
}