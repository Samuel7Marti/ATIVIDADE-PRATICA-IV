namespace Estacionamento.Enums
{
    /// <summary>
    /// Enumeração que define as formas de pagamento aceitas pelo estacionamento.
    /// </summary>
    public enum TipoPagamento
    {
        // Por padrão, o C# atribui o valor 0 para o primeiro e 1 para o segundo.
        // Esses números vão bater certinho com o que salvamos na tabela do SQL Server!
        Dinheiro = 0,
        Cartao = 1
    }
}