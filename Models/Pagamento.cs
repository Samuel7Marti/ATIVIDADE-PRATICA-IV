using System;
using Estacionamento.Enums;

namespace Estacionamento.Models
{
    /// <summary>
    /// Classe que representa o pagamento de um ticket do estacionamento.
    /// </summary>
    public class Pagamento
    {
        // Propriedades do Pagamento conforme as orientações da atividade
        public int Id { get; set; }
        public Ticket Ticket { get; set; } // O ticket que está sendo pago
        public TipoPagamento Tipo { get; set; } // Enum: Dinheiro ou Cartão
        public decimal ValorPago { get; set; }
        public DateTime DataHoraPagamento { get; set; }

        /// <summary>
        /// Construtor para processar e registrar um novo pagamento no sistema.
        /// Aplica as validações e regras de negócio exigidas.
        /// </summary>
        public Pagamento(Ticket ticket, TipoPagamento tipo, decimal valorPago)
        {
            Ticket = ticket ?? throw new ArgumentNullException(nameof(ticket), "O ticket não pode ser nulo.");
            Tipo = tipo;
            ValorPago = valorPago;
            
            // REQUISITO: Registrar data/hora atual no momento do pagamento
            DataHoraPagamento = DateTime.Now;

            // Executa as validações obrigatórias de negócio
            ValidarEProcessarPagamento();
        }

        /// <summary>
        /// Construtor secundário utilizado para quando os dados do pagamento forem carregados do SQL Server
        /// </summary>
        public Pagamento(int id, Ticket ticket, TipoPagamento tipo, decimal valorPago, DateTime dataHoraPagamento)
        {
            Id = id;
            Ticket = ticket;
            Tipo = tipo;
            ValorPago = valorPago;
            DataHoraPagamento = dataHoraPagamento;
        }

        /// <summary>
        /// REQUISITO: Valida o valor pago e altera o status do ticket
        /// </summary>
        private void ValidarEProcessarPagamento()
        {
            // Impede que um ticket que já foi pago seja processado novamente
            if (Ticket.EstaPago)
            {
                throw new InvalidOperationException("Este ticket já consta como pago no sistema.");
            }

            // REQUISITO: Validar valor (O valor pago não pode ser menor do que o valor total do ticket)
            if (ValorPago < Ticket.ValorTotal)
            {
                throw new ArgumentException($"Valor insuficiente. O total do ticket é R$ {Ticket.ValorTotal:F2}, mas foi informado R$ {ValorPago:F2}.");
            }

            // REQUISITO: Alterar status do ticket para pago após a validação com sucesso
            Ticket.EstaPago = true;
        }
    }
}