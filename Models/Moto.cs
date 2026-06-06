using Estacionamento.Enums;

namespace Estacionamento.Models
{
    /// <summary>
    /// Classe que representa uma Moto no estacionamento. Herda de Veiculo.
    /// </summary>
    public class Moto : Veiculo
    {
        // REQUISITO: Regras de negócio específicas para Moto (Valor/Hora: R$ 5 | Sem taxa)
        public override decimal ValorHora => 5.00m; 
        public override decimal TaxaAdicional => 0.00m; 

        /// <summary>
        /// Construtor da classe Moto que repassa os dados para a classe base Veiculo.
        /// </summary>
        public Moto(string placa, string modelo, string cor) 
            : base(placa, modelo, cor, TipoVeiculo.Moto)
        {
        }

        /// <summary>
        /// Realiza o cálculo de cobrança específico para a Moto.
        /// </summary>
        public override decimal CalcularValor(int horasPermanencia)
        {
            // Regra da Moto: Apenas o valor da hora multiplicado pelas horas de permanência
            return horasPermanencia * ValorHora;
        }
    }
}