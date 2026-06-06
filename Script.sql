-- =========================================================================
-- SCRIPT DE CRIAÇÃO DO BANCO DE DADOS E SCHEMA (ATIVIDADE PRÁTICA IV)
-- =========================================================================

-- 1. Criar o Banco de Dados se ele não existir
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'EstacionamentoDB')
BEGIN
    CREATE DATABASE EstacionamentoDB;
END
GO

USE EstacionamentoDB;
GO

-- 2. Remover as tabelas caso elas já existam (na ordem correta por causa das chaves estrangeiras)
IF OBJECT_ID('dbo.Pagamentos', 'U') IS NOT NULL DROP TABLE dbo.Pagamentos;
IF OBJECT_ID('dbo.Tickets', 'U') IS NOT NULL DROP TABLE dbo.Tickets;
IF OBJECT_ID('dbo.Veiculos', 'U') IS NOT NULL DROP TABLE dbo.Veiculos;
GO

-- 3. Criar a Tabela de Veículos
-- Guarda as informações básicas e o tipo do veículo (mapeado pelo Enum do C#)
CREATE TABLE Veiculos (
    Placa VARCHAR(10) NOT NULL,
    Modelo VARCHAR(50) NOT NULL,
    Cor VARCHAR(30) NOT NULL,
    TipoVeiculo INT NOT NULL, -- (0 = Moto, 1 = Carro, 2 = Caminhao)
    CONSTRAINT PK_Veiculos PRIMARY KEY (Placa)
);
GO

-- 4. Criar a Tabela de Tickets
-- Controla as entradas, saídas, vagas e o valor final calculado com as regras de negócio
CREATE TABLE Tickets (
    Id INT IDENTITY(1,1) NOT NULL,
    PlacaVeiculo VARCHAR(10) NOT NULL,
    Vaga VARCHAR(20) NOT NULL,
    HorarioEntrada DATETIME NOT NULL,
    HorarioSaida DATETIME NULL,         -- Fica nulo até o veículo registrar a saída
    ValorTotal DECIMAL(10,2) NULL,      -- Fica nulo até o cálculo de saída ser feito
    StatusTicket INT NOT NULL,          -- (0 = Aberto, 1 = Pago)
    CONSTRAINT PK_Tickets PRIMARY KEY (Id),
    CONSTRAINT FK_Tickets_Veiculos FOREIGN KEY (PlacaVeiculo) REFERENCES Veiculos(Placa)
);
GO

-- 5. Criar a Tabela de Pagamentos
-- Registra o histórico financeiro de cada ticket finalizado
CREATE TABLE Pagamentos (
    Id INT IDENTITY(1,1) NOT NULL,
    TicketId INT NOT NULL,
    TipoPagamento INT NOT NULL,         -- (0 = Dinheiro, 1 = Cartao)
    ValorPago DECIMAL(10,2) NOT NULL,
    DataHoraPagamento DATETIME NOT NULL,
    CONSTRAINT PK_Pagamentos PRIMARY KEY (Id),
    CONSTRAINT FK_Pagamentos_Tickets FOREIGN KEY (TicketId) REFERENCES Tickets(Id)
);
GO

-- =========================================================================
-- SCRIPT ADICIONAL: Carga de dados inicial para testes (Opcional)
-- Se quiser que o banco já venha com alguns veículos cadastrados de exemplo:
-- =========================================================================
-- INSERT INTO Veiculos (Placa, Modelo, Cor, TipoVeiculo) VALUES ('ABC1D23', 'Honda Civic', 'Preto', 1);
-- INSERT INTO Veiculos (Placa, Modelo, Cor, TipoVeiculo) VALUES ('XYZ9K87', 'CG 160 Titan', 'Vermelha', 0);
-- GO