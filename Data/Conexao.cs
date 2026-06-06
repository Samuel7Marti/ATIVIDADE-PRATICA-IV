using System;
using System.Data;
using Microsoft.Data.SqlClient; // Componente do NuGet necessário para o SQL Server

namespace Estacionamento.Data
{
    public static class Conexao
    {
        // Linha de conexão (Connection String) apontando para o banco de dados do estacionamento
        // Altere o "Server" caso a sua instância do SQL Server tenha outro nome (ex: LocalDB ou outra instância)
        private static readonly string _connectionString = @"Server=localhost\SQLEXPRESS;Database=EstacionamentoDB;Trusted_Connection=True;TrustServerCertificate=True;";

        /// <summary>
        /// Cria e retorna uma nova instância de SqlConnection configurada.
        /// </summary>
        public static SqlConnection ObterConexao()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Valida se a ligação com o SQL Server está a funcionar corretamente.
        /// Exibe mensagens claras em caso de falhas ou exceções não esperadas.
        /// </summary>
        public static bool TestarConexao()
        {
            using (var conn = ObterConexao())
            {
                try
                {
                    conn.Open();
                    return conn.State == ConnectionState.Open;
                }
                catch (SqlException ex)
                {
                    // Trata erros específicos do SQL Server (ex: banco offline, senha errada)
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[Erro de Banco de Dados]: Não foi possível ligar ao SQL Server. Detalhes: {ex.Message}");
                    Console.ResetColor();
                    return false;
                }
                catch (Exception ex)
                {
                    // Trata qualquer outra exceção não esperada que possa surgir
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[Erro Inesperado]: Ocorreu uma falha inesperada ao tentar ligar. Detalhes: {ex.Message}");
                    Console.ResetColor();
                    return false;
                }
            }
        }
    }
}