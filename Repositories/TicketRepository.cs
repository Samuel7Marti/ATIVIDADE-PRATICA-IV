using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Estacionamento.Data;
using Estacionamento.Models;
using Estacionamento.Enums;

namespace Estacionamento.Repositories
{
    /// <summary>
    /// Repositório responsável pela persistência e controle dos Tickets e Pagamentos no SQL Server.
    /// </summary>
    public class TicketRepository
    {
        private readonly VeiculoRepository _veiculoRepository = new VeiculoRepository();

        /// <summary>
        /// Registra a entrada de um veículo gerando um ticket no banco de dados.
        /// </summary>
        public void CriarTicket(Ticket ticket)
        {
            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket), "O ticket não pode ser nulo.");

            string sql = @"INSERT INTO Tickets (PlacaVeiculo, Vaga, HorarioEntrada, StatusTicket) 
                           VALUES (@PlacaVeiculo, @Vaga, @HorarioEntrada, @StatusTicket);";

            try
            {
                using (var conn = Conexao.ObterConexao())
                {
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@PlacaVeiculo", SqlDbType.VarChar, 10).Value = ticket.Veiculo.Placa;
                        cmd.Parameters.Add("@Vaga", SqlDbType.VarChar, 20).Value = ticket.Vaga;
                        cmd.Parameters.Add("@HorarioEntrada", SqlDbType.DateTime).Value = ticket.HorarioEntrada;
                        cmd.Parameters.Add("@StatusTicket", SqlDbType.Int).Value = ticket.EstaPago ? 1 : 0;

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Erro de banco de dados ao registrar entrada do ticket: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro inesperado ao registrar entrada: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Atualiza o ticket no banco de dados com o horário de saída e o valor total calculado.
        /// </summary>
        public void AtualizarSaida(Ticket ticket)
        {
            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket), "O ticket não pode ser nulo.");

            if (!ticket.HorarioSaida.HasValue)
                throw new InvalidOperationException("O horário de saída deve estar registrado para atualizar o banco.");

            string sql = @"UPDATE Tickets 
                           SET HorarioSaida = @HorarioSaida, ValorTotal = @ValorTotal 
                           WHERE Id = @Id;";

            try
            {
                using (var conn = Conexao.ObterConexao())
                {
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = ticket.Id;
                        cmd.Parameters.Add("@HorarioSaida", SqlDbType.DateTime).Value = ticket.HorarioSaida.Value;
                        cmd.Parameters.Add("@ValorTotal", SqlDbType.Decimal).Value = ticket.ValorTotal;

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Erro de banco de dados ao registrar saída do ticket: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro inesperado ao registrar saída: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Registra o pagamento na tabela de Pagamentos e altera o status do Ticket para Pago (1).
        /// Usa transação de banco de dados para garantir consistência.
        /// </summary>
        public void PagarTicket(Pagamento pagamento)
        {
            if (pagamento == null)
                throw new ArgumentNullException(nameof(pagamento), "O pagamento não pode ser nulo.");

            string sqlPagamento = @"INSERT INTO Pagamentos (TicketId, TipoPagamento, ValorPago, DataHoraPagamento) 
                                    VALUES (@TicketId, @TipoPagamento, @ValorPago, @DataHoraPagamento);";

            string sqlTicket = @"UPDATE Tickets SET StatusTicket = 1 WHERE Id = @TicketId;";

            using (var conn = Conexao.ObterConexao())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Insere o registro de Pagamento
                        using (var cmdPag = new SqlCommand(sqlPagamento, conn, transaction))
                        {
                            cmdPag.Parameters.Add("@TicketId", SqlDbType.Int).Value = pagamento.Ticket.Id;
                            cmdPag.Parameters.Add("@TipoPagamento", SqlDbType.Int).Value = (int)pagamento.Tipo;
                            cmdPag.Parameters.Add("@ValorPago", SqlDbType.Decimal).Value = pagamento.ValorPago;
                            cmdPag.Parameters.Add("@DataHoraPagamento", SqlDbType.DateTime).Value = pagamento.DataHoraPagamento;
                            cmdPag.ExecuteNonQuery();
                        }

                        // 2. Atualiza o Status do Ticket para Pago
                        using (var cmdTick = new SqlCommand(sqlTicket, conn, transaction))
                        {
                            cmdTick.Parameters.Add("@TicketId", SqlDbType.Int).Value = pagamento.Ticket.Id;
                            cmdTick.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch (SqlException ex)
                    {
                        transaction.Rollback();
                        throw new Exception($"Erro de banco ao processar pagamento: {ex.Message}", ex);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception($"Erro inesperado ao processar pagamento: {ex.Message}", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Busca um ticket ativo (em aberto) pela placa do veículo.
        /// </summary>
        public Ticket BuscarTicketAbertoPorPlaca(string placa)
        {
            string sql = @"SELECT Id, PlacaVeiculo, Vaga, HorarioEntrada, HorarioSaida, ValorTotal, StatusTicket 
                           FROM Tickets 
                           WHERE PlacaVeiculo = @Placa AND StatusTicket = 0;";

            try
            {
                using (var conn = Conexao.ObterConexao())
                {
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Placa", SqlDbType.VarChar, 10).Value = placa.ToUpper().Trim();

                        conn.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var veiculo = _veiculoRepository.BuscarPorPlaca(placa);
                                if (veiculo == null) return null;

                                int id = Convert.ToInt32(reader["Id"]);
                                string vaga = reader["Vaga"].ToString();
                                DateTime entrada = Convert.ToDateTime(reader["HorarioEntrada"]);
                                DateTime? saida = reader["HorarioSaida"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["HorarioSaida"]);
                                decimal valorTotal = reader["ValorTotal"] == DBNull.Value ? 0.00m : Convert.ToDecimal(reader["ValorTotal"]);
                                bool estaPago = Convert.ToInt32(reader["StatusTicket"]) == 1;

                                return new Ticket(id, veiculo, vaga, entrada, saida, valorTotal, estaPago);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao buscar ticket em aberto: {ex.Message}", ex);
            }

            return null;
        }
    }
}