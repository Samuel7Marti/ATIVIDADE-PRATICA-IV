using System;
using Estacionamento.Data;
using Estacionamento.Models;
using Estacionamento.Repositories;
using Estacionamento.Enums;

namespace Estacionamento.Models
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== INICIANDO TESTES DO SISTEMA DE ESTACIONAMENTO ===\n");

            // 1. Testar Conexão com o Banco de Dados
            if (!Conexao.TestarConexao())
            {
                Console.WriteLine("Abortando testes: Falha na conexão com o SQL Server.");
                return;
            }

            // Inicializando os repositórios de dados
            var veiculoRepo = new VeiculoRepository();
            var ticketRepo = new TicketRepository();
            
            // Definição de uma placa padrão para os testes sequenciais
            string placaTeste = "BRA2E26";

            try
            {
                // =========================================================================
                // TESTE 1: Fluxo de Cadastro de Veículo (Polimorfismo)
                // =========================================================================
                Console.WriteLine("[Teste 1] Cadastrando veículo de teste...");
                var carro = new Carro(placaTeste, "Chevette Hatch", "Prata");
                
                // Verifica se o veículo já existe para evitar erros de chave duplicada
                if (veiculoRepo.BuscarPorPlaca(placaTeste) == null)
                {
                    veiculoRepo.Cadastrar(carro);
                    Console.WriteLine("-> Veículo cadastrado com sucesso.");
                }
                else
                {
                    Console.WriteLine("-> O veículo já constava no banco de dados.");
                }

                // =========================================================================
                // TESTE 2: Fluxo de Entrada (Geração e Persistência do Ticket)
                // =========================================================================
                Console.WriteLine("\n[Teste 2] Simulando Entrada de Veículo...");
                var novoTicket = new Ticket(carro, "Vaga A-12");
                
                ticketRepo.CriarTicket(novoTicket);
                Console.WriteLine($"-> Ticket gerado para a vaga {novoTicket.Vaga} às {novoTicket.HorarioEntrada}.");

                // =========================================================================
                // TESTE 3: Fluxo de Saída (Recuperação, Cálculo de Regras e Atualização)
                // =========================================================================
                Console.WriteLine("\n[Teste 3] Simulando Saída de Veículo...");
                var ticketAberto = ticketRepo.BuscarTicketAbertoPorPlaca(placaTeste);
                
                if (ticketAberto != null)
                {
                    // Simulando que o veículo permaneceu 1 hora e 35 minutos no local.
                    // Isso aciona a regra: frações acima de 30 minutos contam como nova hora cheia (Total: 2 horas).
                    ticketAberto.HorarioEntrada = DateTime.Now.AddMinutes(-95); 
                    
                    // Executa o cálculo da cobrança com base nas regras de negócio da classe
                    ticketAberto.RegistrarSaida();
                    Console.WriteLine($"-> Tempo de permanência computado com sucesso.");
                    Console.WriteLine($"-> Valor Calculado: R$ {ticketAberto.ValorTotal:F2} (Esperado: R$ 20,00 - 2 horas de Carro)");

                    // Salva as informações de saída e o valor total no SQL Server
                    ticketRepo.AtualizarSaida(ticketAberto);
                    Console.WriteLine("-> Dados de saída sincronizados com o banco de dados.");

                    // =========================================================================
                    // TESTE 4: Fluxo de Pagamento (Validação Financeira e Transação)
                    // =========================================================================
                    Console.WriteLine("\n[Teste 4] Processando Pagamento do Ticket...");
                    
                    // Cria a instância de pagamento, validando o valor e alterando o estado do ticket para pago
                    var pagamento = new Pagamento(ticketAberto, TipoPagamento.Cartao, 20.00m);
                    
                    // Persiste o pagamento usando o controle de transações (SqlTransaction)
                    ticketRepo.PagarTicket(pagamento);
                    Console.WriteLine("-> Pagamento efetuado! Status do Ticket atualizado para PAGO (1).");
                }
                else
                {
                    Console.WriteLine("-> Erro: Nenhum ticket em aberto foi localizado para a placa informada.");
                }
            }
            catch (Exception ex)
            {
                // Exibe de forma clara qualquer exceção capturada durante a execução
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[FALHA NO FLUXO DE TESTE]: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\n=== FIM DA SIMULAÇÃO DE TESTES ===");
            Console.WriteLine("Pressione qualquer tecla para encerrar...");
            Console.ReadKey();
        }
    }
}