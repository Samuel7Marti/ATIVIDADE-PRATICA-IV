using System;
using Estacionamento.Enums;

namespace Estacionamento.Models
{
    /// <summary>
    /// Classe base abstrata que representa um veículo genérico no estacionamento.
    /// </summary>
    public abstract class Veiculo
    {
        // Propriedades obrigatórias para o registro do veículo conforme os requisitos
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public string Cor { get; set; }
        public TipoVeiculo Tipo { get; protected set; }

        // Propriedades abstratas obrigatórias que variam conforme o tipo do veículo
        public abstract decimal ValorHora { get; }
        public abstract decimal TaxaAdicional { get; }

        /// <summary>
        /// Construtor da classe base Veiculo.
        /// Valida e padroniza as informações essenciais de entrada.
        /// </summary>
        protected Veiculo(string placa, string modelo, string cor, TipoVeiculo tipo)
        {
            // Validações básicas para evitar dados vazios no sistema
            if (string.IsNullOrWhiteSpace(placa))
                throw new ArgumentException("A placa do veículo não pode ser vazia.", nameof(placa));
            
            if (string.IsNullOrWhiteSpace(modelo))
                throw new ArgumentException("O modelo do veículo não pode ser vazio.", nameof(modelo));

            if (string.IsNullOrWhiteSpace(cor))
                throw new ArgumentException("A cor do veículo não pode ser vazia.", nameof(cor));

            Placa = placa.ToUpper().Trim(); // Garante que a placa seja armazenada sempre em letras maiúsculas
            Modelo = modelo.Trim();
            Cor = cor.Trim();
            Tipo = tipo;
        }

        /// <summary>
        /// Método abstrato para calcular o valor total com base nas regras de negócio de cada tipo de veículo.
        /// </summary>
        public abstract decimal CalcularValor(int horasPermanencia);
    }
}