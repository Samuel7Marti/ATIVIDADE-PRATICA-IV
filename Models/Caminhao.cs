using Estacionamento.Enums;

namespace Estacionamento.Models
{
    /// <summary>
    /// Classe que representa um Caminhão no estacionamento. Herda de Veiculo.
    /// </summary>
    public class Caminhao : Veiculo
    {
        // REQUISITO: Regras de negócio específicas para Caminhão (Valor/Hora: R$ 18 | Possui taxa de carga)
        public override decimal ValorHora => 18.00m; 
        
        // Como o PDF cita a "taxa de carga" mas não define um valor exato, 
        // mantivemos R$ 50,00 como um padrão fixo para a taxa adicional.
        public override decimal TaxaAdicional => 50.00m; 

        /// <summary>
        /// Construtor da classe Caminhao que repassa os dados para a classe base Veiculo.
        /// </summary>
        public Caminhao(string placa, string modelo, string cor) 
            : base(placa, modelo, cor, TipoVeiculo.Caminhao)
        {
        }

        /// <summary>
        /// Realiza o cálculo de cobrança específico para o Caminhão, somando a taxa de carga.
        /// </summary>
        public override decimal CalcularValor(int horasPermanencia)
        {
            // Regra do Caminhão: (Horas de permanência * Valor da Hora) + Taxa Adicional de Carga
            return (horasPermanencia * ValorHora) + TaxaAdicional;
        }
    }
}