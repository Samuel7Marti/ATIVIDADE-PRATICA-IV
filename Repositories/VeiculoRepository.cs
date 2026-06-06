using System;
using System.Data;
using Microsoft.Data.SqlClient; // Componente do NuGet para o SQL Server
using Estacionamento.Data;
using Estacionamento.Models;
using Estacionamento.Enums;

namespace Estacionamento.Repositories
{
    /// <summary>
    /// Repositório responsável pela persistência e manipulação dos dados de Veículos no SQL Server.
    /// </summary>
    public class VeiculoRepository
    {
        /// <summary>
        /// Insere um novo veículo no banco de dados SQL Server.
        /// </summary>
        public void Cadastrar(Veiculo veiculo)
        {
            if (veiculo == null)
                throw new ArgumentNullException(nameof(veiculo), "O veículo não pode ser nulo.");

            // Script SQL para inserção dos dados cadastrais do veículo
            string sql = @"INSERT INTO Veiculos (Placa, Modelo, Cor, TipoVeiculo) 
                           VALUES (@Placa, @Modelo, @Cor, @TipoVeiculo);";

            try
            {
                // Abre a conexão configurada na pasta Data
                using (var conn = Conexao.ObterConexao())
                {
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        // Adicionando os parâmetros mapeados para evitar problemas de segurança
                        cmd.Parameters.Add("@Placa", SqlDbType.VarChar, 10).Value = veiculo.Placa;
                        cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 50).Value = veiculo.Modelo;
                        cmd.Parameters.Add("@Cor", SqlDbType.VarChar, 30).Value = veiculo.Cor;
                        cmd.Parameters.Add("@TipoVeiculo", SqlDbType.Int).Value = (int)veiculo.Tipo;

                        conn.Open();
                        cmd.ExecuteNonQuery(); // Executa o comando de inserção no banco
                    }
                }
            }
            catch (SqlException ex)
            {
                // Tratamento específico caso o usuário tente cadastrar uma placa que já existe (Chave Primária Duplicada)
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    throw new InvalidOperationException($"Já existe um veículo cadastrado com a placa {veiculo.Placa}.", ex);
                }
                
                // Exceção clara para erro de banco de dados
                throw new Exception($"Erro de banco de dados ao cadastrar o veículo: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                // Captura qualquer outro tipo de erro não esperado
                throw new Exception($"Erro inesperado ao cadastrar o veículo: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Busca um veículo cadastrado no banco através da Placa informada.
        /// </summary>
        public Veiculo BuscarPorPlaca(string placa)
        {
            if (string.IsNullOrWhiteSpace(placa))
                return null;

            string sql = "SELECT Placa, Modelo, Cor, TipoVeiculo FROM Veiculos WHERE Placa = @Placa;";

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
                                // Se encontrar o registro, faz o mapeamento para o objeto correto
                                return MapearVeiculo(reader);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Erro de banco de dados ao buscar veículo pela placa: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro inesperado ao buscar veículo: {ex.Message}", ex);
            }

            return null; // Retorna nulo caso não encontre nenhuma linha correspondente
        }

        /// <summary>
        /// Método auxiliar para ler a linha do banco de dados e instanciar a classe filha correta (Polimorfismo).
        /// </summary>
        private Veiculo MapearVeiculo(SqlDataReader reader)
        {
            string placa = reader["Placa"].ToString();
            string modelo = reader["Modelo"].ToString();
            string cor = reader["Cor"].ToString();
            TipoVeiculo tipo = (TipoVeiculo)Convert.ToInt32(reader["TipoVeiculo"]);

            // Identifica o Enum e devolve a respectiva classe especializada do veículo
            return tipo switch
            {
                TipoVeiculo.Moto => new Moto(placa, modelo, cor),
                TipoVeiculo.Carro => new Carro(placa, modelo, cor),
                TipoVeiculo.Caminhao => new Caminhao(placa, modelo, cor),
                _ => throw new InvalidCastException("O tipo de veículo recuperado do banco de dados é inválido.")
            };
        }
    }
}