using Estacionamento.Enums;

namespace Estacionamento.Models
{
    /// <summary>
    /// Classe que representa um Carro no estacionamento. Herda de Veiculo.
    /// </summary>
    public class Carro : Veiculo
    {
        // REQUISITO: Regras de negócio específicas para Carro (Valor/Hora: R$ 10 | Sem taxa)
        public override decimal ValorHora => 10.00m; 
        public override decimal TaxaAdicional => 0.00m; 

        /// <summary>
        /// Construtor da classe Carro que repassa os dados para a classe base Veiculo.
        /// </summary>
        public Carro(string placa, string modelo, string cor) 
            : base(placa, modelo, cor, TipoVeiculo.Carro)
        {
        }

        /// <summary>
        /// Realiza o cálculo de cobrança específico para o Carro.
        /// </summary>
        public override decimal CalcularValor(int horasPermanencia)
        {
            // Regra do Carro: Apenas o valor da hora multiplicado pelas horas de permanência
            return horasPermanencia * ValorHora;
        }
    }
}