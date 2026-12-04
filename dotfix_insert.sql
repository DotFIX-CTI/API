-- Execute conectado ao banco DotFix (Database=DotFix); Azure SQL não suporta USE

-- 1. Tabelas filhas que recebem FK
DELETE FROM Agendamento;
DELETE FROM Funcionario;
DELETE FROM Equipe;
DELETE FROM SedeDaEmpresa;

-- 2. Tabelas do domínio
DELETE FROM StatusAgendamento;
DELETE FROM TipoFuncionario;
DELETE FROM StatusEquipe;
GO

-- 3. Reseta os IDs de todas para começar do 1 novamente
DBCC CHECKIDENT ('Agendamento', RESEED, 0);
DBCC CHECKIDENT ('Funcionario', RESEED, 0);
DBCC CHECKIDENT ('Equipe', RESEED, 0);
DBCC CHECKIDENT ('SedeDaEmpresa', RESEED, 0);
DBCC CHECKIDENT ('StatusAgendamento', RESEED, 0);
DBCC CHECKIDENT ('TipoFuncionario', RESEED, 0);
DBCC CHECKIDENT ('StatusEquipe', RESEED, 0);
GO

-- =========================== --
-- TABELAS DE DOMÍNIO / STATUS --
-- =========================== --

INSERT INTO StatusEquipe(NomeStatus) VALUES
('Livre'),   -- 1
('Ocupado'); -- 2
GO

INSERT INTO TipoFuncionario(NomeTipo) VALUES
('Técnico'),     -- 1
('Colaborador'); -- 2
GO

INSERT INTO StatusAgendamento(NomeStatus) VALUES
('Concluído'),               -- 1
('Pendente'),                -- 2
('Atrasado'),                -- 3
('Cancelado'),               -- 4
('Aguardando Reagendamento'); -- 5
GO

-- =============================== --
-- SEDE ÚNICA DA EMPRESA (DIADEMA) --
-- =============================== --

INSERT INTO SedeDaEmpresa(CEP, Numero, Logradouro, Bairro, Cidade, Estado, Latitude, Longitude) VALUES
('09920-690', '46', 'Rua Salgado de Castro', 'Centro', 'Diadema', 'São Paulo', -23.68395000, -46.61802000);
GO

-- ======= --
-- EQUIPES --
-- ======= --

INSERT INTO Equipe(NomeEquipe, Latitude, Longitude, StatusEquipeID) VALUES
('Alpha',    -23.68395000, -46.61802000, 1), -- 1 (Diadema)
('Bravo',    -23.66810000, -46.56120000, 1), -- 2 (Santo André)
('Charlie',  -23.61840000, -46.55680000, 2), -- 3 (São Caetano do Sul)
('Delta',    -23.71520000, -46.55190000, 1), -- 4 (São Bernardo do Campo)
('Echo',     -23.60250000, -46.63410000, 2), -- 5 (Zona Sul SP - Saúde/Vila Mariana)
('Foxtrot',  -23.65280000, -46.52740000, 1), -- 6 (Santo André - Utinga/Camila)
('Golf',     -23.67950000, -46.59120000, 2), -- 7 (Diadema / Divisa SBC)
('Hotel',    -23.56140000, -46.65590000, 1), -- 8 (Paulista / Bela Vista SP)
('India',    -23.66320000, -46.46180000, 1), -- 9 (Mauá)
('Juliet',   -23.54180000, -46.57420000, 2), -- 10 (Tatuapé / Zona Leste SP)
('Kilo',     -23.62280000, -46.69890000, 1), -- 11 (Santo Amaro / Zona Sul SP)
('Lima',     -23.52900000, -46.67850000, 2), -- 12 (Lapa / Perdizes SP)
('Mike',     -23.50150000, -46.62480000, 1), -- 13 (Santana / Zona Norte SP)
('November', -23.56320000, -46.59640000, 1), -- 14 (Mooca / Zona Leste SP)
('Oscar',    -23.53280000, -46.79180000, 2), -- 15 (Osasco)
('Papa',     -23.46280000, -46.53330000, 1), -- 16 (Guarulhos)
('Quebec',   -23.50550000, -46.84920000, 1), -- 17 (Barueri / Alphaville)
('Romeo',    -23.54320000, -46.31080000, 2), -- 18 (Suzano)
('Sierra',   -23.52250000, -46.18830000, 1), -- 19 (Mogi das Cruzes)
('Tango',    -23.71180000, -46.41250000, 1), -- 20 (Ribeirão Pires)
('Uniform',  -23.58850000, -46.58200000, 2), -- 21 (Vila Prudente / Vila Alpina SP)
('Victor',   -23.54890000, -46.63880000, 1), -- 22 (Centro / República SP)
('Whiskey',  -23.56720000, -46.70150000, 2), -- 23 (Pinheiros / Zona Oeste SP)
('X-ray',    -23.54480000, -46.47120000, 1), -- 24 (Itaquera / Zona Leste SP)
('Yankee',   -23.60820000, -46.69750000, 1), -- 25 (Brooklin / Berrini SP)
('Zulu',     -23.64850000, -46.75220000, 2), -- 26 (Taboão da Serra)
('Apex',     -23.62510000, -46.55320000, 1), -- 27 (São Caetano do Sul - Cerâmica)
('Bastion',  -23.68120000, -46.54410000, 1), -- 28 (São Bernardo - Assunção/Alvarenga)
('Cobalt',   -23.51240000, -46.71560000, 2), -- 29 (Freguesia do Ó / Pirituba SP)
('Drift',    -23.52840000, -46.51620000, 1), -- 30 (Penha / Zona Leste SP)
('Eclipse',  -23.66900000, -46.70200000, 1), -- 31 (Interlagos / Socorro SP)
('Falcon',   -23.48100000, -46.63400000, 2), -- 32 (Tucuruvi / Zona Norte SP)
('Goliath',  -23.56100000, -46.87400000, 1), -- 33 (Cotia / Granja Viana)
('Horizon',  -23.63850000, -46.43200000, 1); -- 34 (Mauá - Capuava / Jardim Oratório)
GO

-- ======================================================== --
-- FUNCIONÁRIOS (equipes 1 a 34 + reserva = 76 no total)    --
-- ======================================================== --

INSERT INTO Funcionario(Nome, Email, Senha, EquipeID, TipoFuncionarioID) VALUES
-- Equipe 1 (Alpha)
('Diego',             'diego@email.com',                   HASHBYTES('SHA2_256', '123'),      1, 1),
('Guilherme',         'guimolina@email.com',               HASHBYTES('SHA2_256', '123'),      1, 2),
-- Equipe 2 (Bravo)
('Lucas Silva',       'lucas.silva@dotfix.com.br',         HASHBYTES('SHA2_256', 'senha123'), 2, 1),
('Mariana Costa',     'mariana.costa@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 2, 2),
-- Equipe 3 (Charlie)
('Rafael Souza',      'rafael.souza@dotfix.com.br',        HASHBYTES('SHA2_256', 'senha123'), 3, 1),
('Camila Oliveira',   'camila.oliveira@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 3, 2),
-- Equipe 4 (Delta)
('Bruno Ferreira',    'bruno.ferreira@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 4, 1),
('Beatriz Almeida',   'beatriz.almeida@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 4, 2),
-- Equipe 5 (Echo)
('Thiago Santos',     'thiago.santos@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 5, 1),
('Renata Lima',       'renata.lima@dotfix.com.br',         HASHBYTES('SHA2_256', 'senha123'), 5, 2),
-- Equipe 6 (Foxtrot)
('Gabriel Pereira',   'gabriel.pereira@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 6, 1),
('Amanda Ribeiro',    'amanda.ribeiro@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 6, 2),
-- Equipe 7 (Golf)
('Felipe Carvalho',   'felipe.carvalho@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 7, 1),
('Larissa Gomes',     'larissa.gomes@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 7, 2),
-- Equipe 8 (Hotel)
('Rodrigo Martins',   'rodrigo.martins@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 8, 1),
('Vanessa Araújo',    'vanessa.araujo@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 8, 2),
-- Equipe 9 (India)
('Matheus Barbosa',   'matheus.barbosa@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 9, 1),
('Tatiane Rocha',     'tatiane.rocha@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 9, 2),
-- Equipe 10 (Juliet)
('André Cardoso',     'andre.cardoso@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 10, 1),
('Letícia Dias',      'leticia.dias@dotfix.com.br',        HASHBYTES('SHA2_256', 'senha123'), 10, 2),
-- Equipe 11 (Kilo)
('Henrique Borges',   'henrique.borges@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 11, 1),
('Isabela Nunes',     'isabela.nunes@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 11, 2),
-- Equipe 12 (Lima)
('Caio Monteiro',     'caio.monteiro@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 12, 1),
('Fernanda Vieira',   'fernanda.vieira@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 12, 2),
-- Equipe 13 (Mike)
('Leandro Campos',    'leandro.campos@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 13, 1),
('Aline Moreira',     'aline.moreira@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 13, 2),
-- Equipe 14 (November)
('Marcelo Castro',    'marcelo.castro@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 14, 1),
('Patrícia Barros',   'patricia.barros@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 14, 2),
-- Equipe 15 (Oscar)
('Renato Macedo',     'renato.macedo@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 15, 1),
('Carla Santana',     'carla.santana@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 15, 2),
-- Equipe 16 (Papa)
('Vitor Hugo Ramos',  'vitor.ramos@dotfix.com.br',         HASHBYTES('SHA2_256', 'senha123'), 16, 1),
('Daniela Pinto',     'daniela.pinto@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 16, 2),
-- Equipe 17 (Quebec)
('Igor Nogueira',     'igor.nogueira@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 17, 1),
('Sabrina Rezende',   'sabrina.rezende@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 17, 2),
-- Equipe 18 (Romeo)
('Fábio Guimarães',   'fabio.guimaraes@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 18, 1),
('Monique Lopes',     'monique.lopes@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 18, 2),
-- Equipe 19 (Sierra)
('Alexandre Azevedo', 'alexandre.azevedo@dotfix.com.br',   HASHBYTES('SHA2_256', 'senha123'), 19, 1),
('Priscila Cunha',    'priscila.cunha@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 19, 2),
-- Equipe 20 (Tango)
('Sérgio Vasconcelos','sergio.vasconcelos@dotfix.com.br',  HASHBYTES('SHA2_256', 'senha123'), 20, 1),
('Elaine Figueiredo', 'elaine.figueiredo@dotfix.com.br',   HASHBYTES('SHA2_256', 'senha123'), 20, 2),
-- Equipe 21 (Uniform)
('Arthur Sales',      'arthur.sales@dotfix.com.br',        HASHBYTES('SHA2_256', 'senha123'), 21, 1),
('Bárbara Pires',     'barbara.pires@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 21, 2),
-- Equipe 22 (Victor)
('Pablo Pedroza',     'pablo.pedroza@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 22, 1),
('Camila Ferraz',     'camila.ferraz@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 22, 2),
-- Equipe 23 (Whiskey)
('Eduardo Borges',    'eduardo.borges@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 23, 1),
('Helena Siqueira',   'helena.siqueira@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 23, 2),
-- Equipe 24 (X-ray)
('Wesley Nascimento', 'wesley.nascimento@dotfix.com.br',   HASHBYTES('SHA2_256', 'senha123'), 24, 1),
('Tatiana Prado',     'tatiana.prado@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 24, 2),
-- Equipe 25 (Yankee)
('Maurício Duarte',   'mauricio.duarte@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 25, 1),
('Renata Bittencourt','renata.bittencourt@dotfix.com.br',  HASHBYTES('SHA2_256', 'senha123'), 25, 2),
-- Equipe 26 (Zulu)
('Otávio Neves',      'otavio.neves@dotfix.com.br',        HASHBYTES('SHA2_256', 'senha123'), 26, 1),
('Cristina Assis',    'cristina.assis@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 26, 2),
-- Equipe 27 (Apex)
('Murilo Peixoto',    'murilo.peixoto@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 27, 1),
('Bianca Lacerda',    'bianca.lacerda@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 27, 2),
-- Equipe 28 (Bastion)
('César Augusto',     'cesar.augusto@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 28, 1),
('Talita Medeiros',   'talita.medeiros@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 28, 2),
-- Equipe 29 (Cobalt)
('Alan Cavalcanti',   'alan.cavalcanti@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 29, 1),
('Jéssica Paiva',     'jessica.paiva@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 29, 2),
-- Equipe 30 (Drift)
('Douglas Morais',    'douglas.morais@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 30, 1),
('Paloma Trindade',   'paloma.trindade@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 30, 2),
-- Equipe 31 (Eclipse)
('Evandro Guedes',    'evandro.guedes@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 31, 1),
('Lívia Bezerra',     'livia.bezerra@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), 31, 2),
-- Equipe 32 (Falcon)
('Samuel Correia',    'samuel.correia@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 32, 1),
('Rafaela Dantas',    'rafaela.dantas@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 32, 2),
-- Equipe 33 (Goliath)
('Anderson Furtado',  'anderson.furtado@dotfix.com.br',    HASHBYTES('SHA2_256', 'senha123'), 33, 1),
('Verônica Sales',    'veronica.sales@dotfix.com.br',      HASHBYTES('SHA2_256', 'senha123'), 33, 2),
-- Equipe 34 (Horizon)
('Jonathan Queiroz',  'jonathan.queiroz@dotfix.com.br',    HASHBYTES('SHA2_256', 'senha123'), 34, 1),
('Michele Tavares',   'michele.tavares@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), 34, 2),
-- Sem equipe (reserva / disponíveis)
('Gustavo Teixeira',  'gustavo.teixeira@dotfix.com.br',    HASHBYTES('SHA2_256', 'senha123'), NULL, 1),
('Natália Freitas',   'natalia.freitas@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), NULL, 1),
('Juliana Rocha',     'juliana.rocha@dotfix.com.br',       HASHBYTES('SHA2_256', 'senha123'), NULL, 2),
('Vinícius Mendes',   'vinicius.mendes@dotfix.com.br',     HASHBYTES('SHA2_256', 'senha123'), NULL, 1);
GO

-- ============================================ --
-- AGENDAMENTOS (Base original + 115 chamados)  --
-- ============================================ --

INSERT INTO Agendamento (
    NomeCliente, EmailCliente, TelefoneCliente, NomeServico, Descricao,
    CEP, Logradouro, Bairro, Cidade, Estado, Complemento, Numero,
    DataAgendamento, Latitude, Longitude, EquipeID, StatusAgendamentoID
) VALUES
(
    'Ana Paula Mendes', 'ana.mendes@gmail.com', '11987654321',
    'Manutenção Preventiva de Rede', 'Revisão de switch gerenciável, patch panel e organização de rack.',
    '09520-120', 'Avenida Goiás', 'Centro', 'São Caetano do Sul', 'São Paulo',
    'Conjunto 402', '480', '2026-11-20 09:00:00', -23.61750000, -46.55820000, 3, 1
),
(
    'Carlos Eduardo Lima', 'carlos.lima@outlook.com', '11991223344',
    'Instalação de Câmeras IP', 'Instalação e configuração de 4 câmeras externas com gravação em NVR.',
    '09020-000', 'Rua das Figueiras', 'Jardim', 'Santo André', 'São Paulo',
    'Casa dos fundos', '1125', '2026-11-18 14:30:00', -23.66290000, -46.54480000, 2, 1
),
(
    'Fernanda Ribeiro', 'fernanda.ribeiro@yahoo.com.br', '11976540987',
    'Troca de Cabeamento Estruturado', 'Substituição de cabos Cat5e danificados por Cat6 em 6 pontos de rede.',
    '09720-000', 'Avenida Kennedy', 'Jardim do Mar', 'São Bernardo do Campo', 'São Paulo',
    'Sala 12, 1º andar', '790', '2026-12-01 10:00:00', -23.69420000, -46.56210000, 4, 3
),
(
    'Ricardo Tavares', 'ricardo.tavares@empresa.com', '11985432109',
    'Configuração de Wi-Fi Corporativo', 'Instalação de 2 access points em malha com roaming e rede de visitantes.',
    '09910-060', 'Avenida Rotary', 'Centro', 'Diadema', 'São Paulo',
    NULL, '320', '2026-11-20 15:00:00', -23.68610000, -46.62050000, 1, 1
),
(
    'Patrícia Gomes', 'patricia.gomes@gmail.com', '11994567812',
    'Diagnóstico de Queda de Internet', 'Verificação de sinal óptico, roteador e estabilidade da conexão.',
    '04101-300', 'Rua Vergueiro', 'Vila Mariana', 'São Paulo', 'São Paulo',
    'Apto 84, Torre B', '2150', '2026-12-04 11:00:00', -23.58890000, -46.63820000, 5, 2
),
(
    'Marcelo Nogueira', 'marcelo.nogueira@gmail.com', '11981112233',
    'Montagem de Estação de Trabalho', 'Montagem de 3 desktops, instalação de sistema e configuração de periféricos.',
    '09210-580', 'Avenida dos Estados', 'Utinga', 'Santo André', 'São Paulo',
    'Galpão 2', '1890', '2026-11-16 08:30:00', -23.63540000, -46.54910000, 6, 4
),
(
    'Larissa Carvalho', 'larissa.carvalho@hotmail.com', '11977889900',
    'Instalação de No-Break e Aterramento', 'Instalação de no-break senoidal de 2200VA e medição de tensão.',
    '09890-000', 'Avenida Piraporinha', 'Piraporinha', 'Diadema', 'São Paulo',
    NULL, '945', '2026-11-23 13:00:00', -23.70180000, -46.59840000, 7, 1
),
(
    'Eduardo Martins', 'eduardo.martins@gmail.com', '11996338520',
    'Atualização de Firmware e Firewall', 'Atualização de segurança em gateway corporativo e regras de acesso.',
    '04013-002', 'Avenida Bernardino de Campos', 'Paraíso', 'São Paulo', 'São Paulo',
    '9º andar', '98', '2026-11-19 16:30:00', -23.57120000, -46.64280000, 8, 1
),
(
    'Sérgio Monteiro', 'sergio.monteiro@clinicasaude.com.br', '11982221144',
    'Implantação de Servidor Local', 'Configuração de servidor torre com RAID 1, Active Directory e backup diário.',
    '09540-000', 'Avenida Presidente Kennedy', 'Santa Paula', 'São Caetano do Sul', 'São Paulo',
    'Bloco A - Subsolo', '1350', '2026-11-23 08:00:00', -23.62480000, -46.56540000, 3, 1
),
(
    'Renata Vasconcelos', 'renata.v@escritoriocontabil.com', '11993334455',
    'Reparo em Impressora Fiscal e Rede', 'Correção de fila de impressão e IP fixo para impressora multifuncional.',
    '09070-220', 'Avenida Dom Pedro II', 'Campestre', 'Santo André', 'São Paulo',
    'Sala 23', '610', '2026-11-16 10:30:00', -23.64950000, -46.55100000, 2, 1
),
(
    'Henrique Batista', 'henrique.batista@logisticaabc.com.br', '11984445566',
    'Cobertura Wi-Fi em Galpão', 'Site survey e instalação de 4 antenas direcionais para coletores de dados.',
    '09850-550', 'Estrada Galvão Bueno', 'Batistini', 'São Bernardo do Campo', 'São Paulo',
    'Doca 4', '4200', '2026-12-02 09:00:00', -23.76810000, -46.58320000, 4, 3
),
(
    'Cláudia Nascimento', 'claudia.nascimento@gmail.com', '11975556677',
    'Formatação e Backup de Notebook', 'Backup completo de 350GB, troca de HD por SSD NVMe e reinstalação do sistema.',
    '09940-310', 'Rua Prudente de Moraes', 'Vila Nogueira', 'Diadema', 'São Paulo',
    'Casa 2', '184', '2026-12-07 15:00:00', -23.67900000, -46.60520000, 1, 2
),
(
    'Fábio Peixoto', 'fabio.peixoto@padariacentral.com.br', '11996667788',
    'Manutenção em Sistema PDV', 'Substituição de cabo serial do leitor de código de barras e teste de frente de caixa.',
    '09310-010', 'Rua Boa Vista', 'Centro', 'Mauá', 'São Paulo',
    'Loja térrea', '312', '2026-11-20 14:00:00', -23.66850000, -46.46110000, 9, 1
),
(
    'Daniela Moreira', 'daniela.moreira@advocacia.com', '11987778899',
    'Configuração de VPN Corporativa', 'Criação de túneis VPN IPsec para 12 colaboradores em regime híbrido.',
    '01414-001', 'Rua Haddock Lobo', 'Cerqueira César', 'São Paulo', 'São Paulo',
    'Conjunto 1104', '595', '2026-11-24 10:00:00', -23.55820000, -46.66250000, 8, 1
),
(
    'Leandro Pires', 'leandro.pires@metalurgicaabc.com', '11998889900',
    'Troca de Switch Core', 'Substituição de switch 24 portas queimado por modelo Gigabit PoE+ gerenciável.',
    '09950-000', 'Avenida Fagundes de Oliveira', 'Piraporinha', 'Diadema', 'São Paulo',
    'Portaria Industrial', '1510', '2026-11-19 08:30:00', -23.69640000, -46.59180000, 7, 1
),
(
    'Mônica Siqueira', 'monica.siqueira@gmail.com', '11971234567',
    'Instalação de Roteador Mesh', 'Configuração de kit Mesh 3 nós em sobrado de 3 andares.',
    '03306-000', 'Rua Serra de Bragança', 'Vila Gomes Cardim', 'São Paulo', 'São Paulo',
    NULL, '1040', '2026-11-20 10:30:00', -23.54680000, -46.56890000, 10, 1
),
(
    'Alexandre Farias', 'alexandre.farias@autocenter.com.br', '11982345678',
    'Instalação de Controle de Acesso', 'Instalação de leitor biométrico e fechadura eletromagnética na recepção.',
    '09190-640', 'Avenida Pereira Barreto', 'Paraíso', 'Santo André', 'São Paulo',
    NULL, '1780', '2026-12-02 14:00:00', -23.67880000, -46.54200000, 6, 3
),
(
    'Priscila Rezende', 'priscila.rezende@estudioarq.com', '11993456789',
    'Upgrade de Memória e GPU', 'Instalação de 64GB RAM DDR5 e placa de vídeo dedicada em 2 estações CAD.',
    '04538-132', 'Avenida Brigadeiro Faria Lima', 'Itaim Bibi', 'São Paulo', 'São Paulo',
    '14º andar, Sala 142', '3477', '2026-11-25 11:00:00', -23.58650000, -46.68210000, 5, 1
),
(
    'Wagner Souza', 'wagner.souza@hotmail.com', '11974567890',
    'Limpeza Interna e Troca de Pasta Térmica', 'Manutenção preventiva completa em 2 computadores gamer com superaquecimento.',
    '09618-010', 'Rua Javaés', 'Rudge Ramos', 'São Bernardo do Campo', 'São Paulo',
    'Bloco 3, Apto 31', '420', '2026-12-08 13:30:00', -23.65510000, -46.57440000, 4, 2
),
(
    'Cristina Andrade', 'cristina.andrade@escolainfantil.com.br', '11985678901',
    'Revisão de CFTV e Alarme', 'Ajuste de foco em 6 câmeras internas e teste de bateria da central de alarme.',
    '09360-120', 'Rua Prefeito Américo Perrella', 'Vila Bocaina', 'Mauá', 'São Paulo',
    NULL, '275', '2026-11-18 11:00:00', -23.67120000, -46.45590000, 9, 4
),
(
    'Roberto Cunha', 'roberto.cunha@imobiliariaabc.com', '11996789012',
    'Cabeamento de Telefonia VoIP', 'Instalação de 8 ramais IP e configuração de PABX em nuvem.',
    '09510-200', 'Rua Manoel Coelho', 'Centro', 'São Caetano do Sul', 'São Paulo',
    'Sobreloja', '500', '2026-11-23 09:30:00', -23.61520000, -46.56980000, 3, 1
),
(
    'Tatiana Lopes', 'tatiana.lopes@clinicaodonto.com.br', '11977890123',
    'Configuração de Backup em Nuvem', 'Automação de backup criptografado do software odontológico e exames.',
    '03063-000', 'Rua Tuiuti', 'Tatuapé', 'São Paulo', 'São Paulo',
    'Sala 55', '1920', '2026-11-20 16:00:00', -23.53950000, -46.57610000, 10, 1
),
(
    'Lucas Barbosa', 'lucas.barbosa@gmail.com', '11981239876',
    'Substituição de Fonte ATX e Limpeza', 'Troca de fonte queimada por modelo 650W 80 Plus Bronze e limpeza interna.',
    '09911-160', 'Rua Manoel da Nóbrega', 'Centro', 'Diadema', 'São Paulo',
    'Apto 22', '540', '2026-11-24 08:30:00', -23.68520000, -46.62140000, 1, 1
),
(
    'Mariana Albuquerque', 'mariana.alb@escritorioabc.com.br', '11992348765',
    'Configuração de Rede VLAN', 'Segmentação de rede administrativa, financeira e visitantes em switch L2.',
    '09015-010', 'Rua Coronel Alfredo Flaquer', 'Centro', 'Santo André', 'São Paulo',
    '3º andar', '215', '2026-11-24 14:00:00', -23.65840000, -46.53320000, 2, 1
),
(
    'João Pedro Silveira', 'jp.silveira@outlook.com', '11973457654',
    'Instalação de Interfone IP', 'Instalação de porteiro eletrônico IP integrado ao aplicativo móvel.',
    '09530-210', 'Rua Tiradentes', 'Santa Paula', 'São Caetano do Sul', 'São Paulo',
    NULL, '890', '2026-11-25 09:00:00', -23.62110000, -46.56120000, 3, 1
),
(
    'Camila Rocha', 'camila.rocha@clinicaestetica.com.br', '11984566543',
    'Manutenção de Servidor de Arquivos', 'Verificação de saúde dos discos SAS e otimização de permissões SMB.',
    '09750-001', 'Avenida Lucas Nogueira Garcez', 'Centro', 'São Bernardo do Campo', 'São Paulo',
    'Sala 81', '410', '2026-11-25 13:30:00', -23.69980000, -46.55150000, 4, 1
),
(
    'Thiago Azevedo', 'thiago.azevedo@gmail.com', '11995675432',
    'Passagem de Cabo Óptico Interno', 'Lançamento de fibra óptica monomodo entre o térreo e o 4º andar.',
    '04045-002', 'Avenida Jabaquara', 'Mirandópolis', 'São Paulo', 'São Paulo',
    'Subsolo', '1420', '2026-11-26 10:00:00', -23.61450000, -46.63890000, 5, 1
),
(
    'Beatriz Nogueira', 'beatriz.nogueira@industriaquimica.com', '11976784321',
    'Auditoria de Cabeamento de Rede', 'Certificação de 24 pontos Cat6 com analisador Fluke.',
    '09220-300', 'Rua das Monções', 'Vila Alpina', 'Santo André', 'São Paulo',
    'Bloco Administrativo', '670', '2026-11-26 15:00:00', -23.64620000, -46.54180000, 6, 1
),
(
    'Rafael Guimarães', 'rafael.guimaraes@yahoo.com.br', '11987893210',
    'Troca de Bateria de No-Break', 'Substituição de banco de baterias estacionárias 12V 7Ah em nobreak 3kVA.',
    '09961-350', 'Avenida Casa Grande', 'Casa Grande', 'Diadema', 'São Paulo',
    'Galpão B', '1180', '2026-11-27 09:30:00', -23.70420000, -46.58850000, 7, 1
),
(
    'Juliana Ferraz', 'juliana.ferraz@agenciamkt.com.br', '11998902109',
    'Implantação de NAS Corporativo', 'Configuração de storage Synology 4 baias com sincronização em nuvem.',
    '01310-200', 'Avenida Paulista', 'Bela Vista', 'São Paulo', 'São Paulo',
    'Conjunto 1502', '1578', '2026-11-27 14:30:00', -23.56180000, -46.65620000, 8, 1
),
(
    'Diego Santana', 'diego.santana@mercadomaua.com.br', '11979011098',
    'Reparo em Balança e Terminal PDV', 'Configuração de comunicação serial/USB e atualização de tabela de preços.',
    '09370-000', 'Avenida Capitão João', 'Matriz', 'Mauá', 'São Paulo',
    NULL, '950', '2026-11-27 08:30:00', -23.66980000, -46.46350000, 9, 1
),
(
    'Vanessa Teixeira', 'vanessa.teixeira@gmail.com', '11980120987',
    'Configuração de Automação Residencial', 'Integração de interruptores inteligentes, hub Zigbee e assistente de voz.',
    '03316-000', 'Rua Itapura', 'Vila Gomes Cardim', 'São Paulo', 'São Paulo',
    'Apto 112', '740', '2026-11-27 11:00:00', -23.54520000, -46.56410000, 10, 1
),
(
    'Gustavo Moraes', 'gustavo.moraes@hotmail.com', '11991234501',
    'Formatação e Otimização de PC', 'Instalação limpa do Windows 11 Pro, pacote Office e drivers atualizados.',
    '09930-210', 'Rua Oriente', 'Conceição', 'Diadema', 'São Paulo',
    'Casa 4', '210', '2026-11-12 09:00:00', -23.68850000, -46.61220000, 1, 1
),
(
    'Aline Cardoso', 'aline.cardoso@contabilidade.com.br', '11982345612',
    'Instalação de Certificado Digital e Token', 'Configuração de certificados A1 e A3 em 5 estações do setor fiscal.',
    '09080-500', 'Avenida Industrial', 'Campestre', 'Santo André', 'São Paulo',
    'Sala 44', '1680', '2026-12-09 14:00:00', -23.64510000, -46.54890000, 2, 2
),
(
    'Pedro Henrique Alves', 'pedro.alves@gmail.com', '11973456723',
    'Expansão de Rede Wi-Fi', 'Instalação de repetidor cabeado via PLC para cobertura no quintal e edícula.',
    '09550-050', 'Rua Amazonas', 'Centro', 'São Caetano do Sul', 'São Paulo',
    NULL, '920', '2026-11-16 16:00:00', -23.61950000, -46.56380000, 3, 1
),
(
    'Sandra Regina Costa', 'sandra.costa@escolatec.com.br', '11994567834',
    'Manutenção em Laboratório de Informática', 'Revisão de 15 computadores, troca de cabos VGA/HDMI e limpeza de teclados.',
    '09770-420', 'Rua Jurubatuba', 'Centro', 'São Bernardo do Campo', 'São Paulo',
    '2º piso', '1150', '2026-12-10 10:00:00', -23.70250000, -46.55020000, 4, 2
),
(
    'Felipe Macedo', 'felipe.macedo@consultoria.com', '11985678945',
    'Substituição de Roteador Principal', 'Migração de configurações PPPoE, redirecionamento de portas e DDNS.',
    '04140-000', 'Avenida Bosque da Saúde', 'Saúde', 'São Paulo', 'São Paulo',
    'Conjunto 31', '512', '2026-11-17 09:30:00', -23.61680000, -46.63150000, 5, 1
),
(
    'Tatiana Figueiredo', 'tatiana.fig@transportadora.com.br', '11976789056',
    'Reparo em Sistema CFTV', 'Troca de fonte colmeia 12V 20A e conectores BNC com mau contato.',
    '09230-700', 'Rua Oratório', 'Parque das Nações', 'Santo André', 'São Paulo',
    'Portaria 2', '2340', '2026-12-11 11:00:00', -23.63890000, -46.52450000, 6, 2
),
(
    'Bruno Cesar Lima', 'bruno.cesar@gmail.com', '11997890167',
    'Montagem de Rack de Parede 12U', 'Fixação de rack, organização com guia de cabos e instalação de régua de tomadas.',
    '09980-000', 'Avenida Nossa Senhora dos Navegantes', 'Eldorado', 'Diadema', 'São Paulo',
    'Loja 3', '880', '2026-11-13 15:30:00', -23.72150000, -46.61500000, 7, 1
),
(
    'Helena Bittencourt', 'helena.b@galeriadearte.com.br', '11988901278',
    'Instalação de Câmeras Discretas Dome', 'Instalação de 3 câmeras dome Full HD internas com acesso remoto via celular.',
    '01420-001', 'Alameda Lorena', 'Jardim Paulista', 'São Paulo', 'São Paulo',
    'Térreo', '1240', '2026-12-14 14:00:00', -23.56650000, -46.66480000, 8, 2
),
(
    'Igor Vasconcelos', 'igor.vasconcelos@oficinamecanica.com', '11979012389',
    'Troca de Placa de Rede e Cabo', 'Instalação de placa PCIe Gigabit e passagem de cabo blindado na oficina.',
    '09320-130', 'Avenida Barão de Mauá', 'Jardim Pilar', 'Mauá', 'São Paulo',
    NULL, '1560', '2026-11-17 08:30:00', -23.66120000, -46.45820000, 9, 1
),
(
    'Débora Assis', 'debora.assis@petshopzl.com.br', '11990123490',
    'Configuração de Impressora Térmica', 'Instalação de impressora não fiscal USB para emissão de recibos no caixa.',
    '03071-000', 'Rua Melo Freire', 'Tatuapé', 'São Paulo', 'São Paulo',
    'Box 14', '630', '2026-12-15 10:00:00', -23.53820000, -46.57850000, 10, 2
),
(
    'Rodrigo Nascimento', 'rodrigo.nasc@metalurgica.com.br', '11981230011',
    'Reparo Emergencial em Link de Dados', 'Diagnóstico de perda de pacotes entre o servidor central e o setor de expedição.',
    '09951-200', 'Rua Álvares Cabral', 'Serraria', 'Diadema', 'São Paulo',
    'Galpão 5', '430', '2026-12-03 14:00:00', -23.69210000, -46.60980000, 1, 3
),
(
    'Simone Oliveira', 'simone.oliveira@clinica.com.br', '11992340022',
    'Atualização de Software de Prontuário', 'Backup do banco de dados SQL e atualização do sistema em 6 estações.',
    '09040-160', 'Rua Catequese', 'Vila Guiomar', 'Santo André', 'São Paulo',
    '2º andar', '715', '2026-12-03 08:30:00', -23.66350000, -46.54010000, 2, 1
),
(
    'Marcelo Henrique Dias', 'marcelo.dias@gmail.com', '11973450033',
    'Remoção de Malware e Ransomware', 'Isolamento de máquina infectada, limpeza profunda e restauração de arquivos.',
    '09560-500', 'Avenida Tijucussu', 'Olímpico', 'São Caetano do Sul', 'São Paulo',
    'Apto 54', '390', '2026-11-20 11:30:00', -23.62850000, -46.56250000, 3, 1
),
(
    'Patrícia Rezende', 'patricia.rezende@autopecas.com.br', '11984560044',
    'Instalação de Leitor Biométrico', 'Configuração de relógio de ponto eletrônico e integração com rede local.',
    '09810-300', 'Avenida Capitão Casa', 'Dos Casa', 'São Bernardo do Campo', 'São Paulo',
    'Recepção', '1090', '2026-11-20 09:00:00', -23.71920000, -46.56880000, 4, 1
),
(
    'Andréia Souza', 'andreia.souza@gmail.com', '11995670055',
    'Troca de Tela e Teclado de Notebook', 'Substituição de display Full HD 15.6" e teclado ABNT2 retroiluminado.',
    '04082-003', 'Alameda dos Maracatins', 'Indianópolis', 'São Paulo', 'São Paulo',
    'Apto 91', '1180', '2026-11-20 14:00:00', -23.60850000, -46.65820000, 5, 1
),
(
    'Caio Ferreira', 'caio.ferreira@outlook.com', '11976780066',
    'Configuração de DVR e Acesso Remoto', 'Atualização de firmware do DVR Intelbras e liberação de visualização via Cloud.',
    '09270-400', 'Avenida Sorocaba', 'Parque João Ramalho', 'Santo André', 'São Paulo',
    NULL, '510', '2026-11-23 10:30:00', -23.65820000, -46.50950000, 6, 1
),
(
    'Luciana Martins', 'luciana.martins@gmail.com', '11987890077',
    'Instalação de Antena Externa 4G/5G', 'Instalação de roteador rural/corporativo com antena externa de alto ganho.',
    '09990-080', 'Rua das Ameixeiras', 'Eldorado', 'Diadema', 'São Paulo',
    'Chácara 2', '150', '2026-11-16 13:00:00', -23.73100000, -46.62150000, 7, 4
),
(
    'Fernando Cunha', 'fernando.cunha@investimentos.com', '11998900088',
    'Montagem de Setup Multi-Monitor', 'Instalação de suporte articulado triplo, docking station Thunderbolt e calibração.',
    '01451-001', 'Avenida Brigadeiro Faria Lima', 'Jardim Paulistano', 'São Paulo', 'São Paulo',
    '18º andar', '2277', '2026-11-19 09:00:00', -23.57580000, -46.68650000, 8, 4
),
(
    'Sônia Maria Pereira', 'sonia.pereira@hotmail.com', '11979010099',
    'Diagnóstico de Placa-Mãe', 'Teste de bancada em desktop que não liga, verificação de capacitores e BIOS.',
    '09340-220', 'Rua Ribeirão Pires', 'Jardim Zaíra', 'Mauá', 'São Paulo',
    'Casa 1', '820', '2026-11-20 15:30:00', -23.65480000, -46.44120000, 9, 4
),
(
    'Victor Hugo Andrade', 'victor.andrade@gmail.com', '11980120010',
    'Crimpagem e Identificação de Pontos', 'Refazer 12 conectores RJ45 blindados e etiquetar patch panel.',
    '03320-000', 'Rua Apucarana', 'Tatuapé', 'São Paulo', 'São Paulo',
    'Sobreloja', '455', '2026-11-20 16:00:00', -23.54950000, -46.56620000, 10, 4
),
(
    'Elaine Cristina Santos', 'elaine.santos@farmaciaabc.com.br', '11991112200',
    'Instalação de Terminal de Consulta', 'Fixação e configuração de leitor de preços conectado via Wi-Fi ao servidor.',
    '09910-470', 'Avenida Fábio Eduardo Ramos Esquivel', 'Centro', 'Diadema', 'São Paulo',
    'Loja 1', '1200', '2026-11-26 09:00:00', -23.68750000, -46.61920000, 1, 1
),
(
    'Maurício Tavares', 'mauricio.tavares@engenharia.com', '11982223311',
    'Configuração de Firewall Sophos', 'Criação de políticas de bloqueio web, QoS e failover entre dois links de internet.',
    '09030-320', 'Rua Senador Fláquer', 'Centro', 'Santo André', 'São Paulo',
    'Sala 105', '340', '2026-11-27 10:00:00', -23.65620000, -46.53180000, 2, 1
),
(
    'Renato Barros', 'renato.barros@gmail.com', '11973334422',
    'Upgrade de SSD em MacBook Pro', 'Clonagem de sistema macOS e instalação de SSD NVMe de 1TB com adaptador.',
    '09521-310', 'Rua Alegre', 'Barcelona', 'São Caetano do Sul', 'São Paulo',
    'Apto 72', '680', '2026-11-27 14:30:00', -23.61890000, -46.54950000, 3, 1
),
(
    'Kátia Regina Moreira', 'katia.moreira@logistica.com.br', '11994445533',
    'Manutenção em Coletores Honeywell', 'Atualização de sistema operacional Android industrial e pareamento Wi-Fi.',
    '09840-000', 'Estrada dos Alvarengas', 'Assunção', 'São Bernardo do Campo', 'São Paulo',
    'Doca 1', '3100', '2026-11-30 08:30:00', -23.73850000, -46.58120000, 4, 1
),
(
    'Guilherme Monteiro', 'guilherme.mont@startup.io', '11985556644',
    'Infraestrutura de Rede para Coworking', 'Instalação de 4 access points Ubiquiti UniFi gerenciados via Cloud Key.',
    '04011-060', 'Rua Joaquim Távora', 'Vila Mariana', 'São Paulo', 'São Paulo',
    'Casa Comercial', '1020', '2026-11-30 13:30:00', -23.58620000, -46.63950000, 5, 1
),
(
    'Daniela Vasques', 'daniela.vasques@gmail.com', '11976667755',
    'Configuração de Impressora Wi-Fi', 'Compartilhamento de multifuncional Epson EcoTank em 4 notebooks da residência.',
    '09240-000', 'Avenida Utinga', 'Utinga', 'Santo André', 'São Paulo',
    'Casa 3', '490', '2026-11-30 09:30:00', -23.63120000, -46.54320000, 6, 1
),
(
    'Otávio Augusto Silva', 'otavio.silva@supermercado.com.br', '11997778866',
    'Revisão de Cabeamento de Caixas', 'Substituição de patch cords danificados em 8 checkouts e organização sob balcão.',
    '09941-100', 'Avenida Antônio Piranga', 'Centro', 'Diadema', 'São Paulo',
    NULL, '750', '2026-11-30 14:00:00', -23.68150000, -46.61450000, 7, 1
),
(
    'Carolina Mendes', 'carolina.mendes@escritoriojuridico.com', '11988889977',
    'Implementação de Backup Offline', 'Configuração de rotina semanal automatizada para HD externo criptografado com BitLocker.',
    '01305-000', 'Rua Augusta', 'Consolação', 'São Paulo', 'São Paulo',
    'Conjunto 88', '1490', '2026-11-30 16:30:00', -23.55680000, -46.65890000, 8, 1
),
(
    'Paulo Henrique Prado', 'paulo.prado@mauaindustria.com.br', '11981114455',
    'Instalação de Sensor de Temperatura em Rack', 'Monitoramento térmico contínuo com alerta por e-mail para sala de servidores.',
    '09310-200', 'Rua Campos Sales', 'Centro', 'Mauá', 'São Paulo',
    'Sala TI', '280', '2026-11-24 11:00:00', -23.66620000, -46.46280000, 9, 1
),
(
    'Sabrina Almeida', 'sabrina.almeida@gmail.com', '11992225566',
    'Configuração de Chromecast e Smart TV', 'Integração de dispositivos de mídia, rede 5GHz e controle por voz.',
    '03311-000', 'Rua Azevedo Soares', 'Tatuapé', 'São Paulo', 'São Paulo',
    'Apto 43', '1650', '2026-12-16 15:30:00', -23.54350000, -46.56920000, 10, 2
),
(
    'Rogério Magalhães', 'rogerio.magalhaes@diademaauto.com', '11973336677',
    'Troca de HD por SSD em Servidor PDV', 'Migração de sistema de caixa sem perda de dados e otimização de leitura.',
    '09920-010', 'Rua Graciosa', 'Centro', 'Diadema', 'São Paulo',
    'Escritório', '95', '2026-11-25 08:30:00', -23.68450000, -46.61680000, 1, 1
),
(
    'Bianca Vasconcelos', 'bianca.v@clinicamedica.com.br', '11984447788',
    'Configuração de Impressão em Rede', 'Mapeamento de 4 impressoras térmicas para recepção e consultórios.',
    '09010-020', 'Rua Siqueira Campos', 'Centro', 'Santo André', 'São Paulo',
    '1º andar', '190', '2026-12-17 14:00:00', -23.66100000, -46.53050000, 2, 2
),
(
    'Arthur Neves', 'arthur.neves@scsnegocios.com.br', '11995558899',
    'Revisão de Ponto de Rede Cat6', 'Teste de continuidade e substituição de keystone jack em 4 mesas.',
    '09520-010', 'Rua Heloísa Pamplona', 'Fundação', 'São Caetano do Sul', 'São Paulo',
    'Sala 07', '310', '2026-11-26 10:30:00', -23.61220000, -46.55410000, 3, 1
),
(
    'Cíntia Moraes', 'cintia.moraes@sbcengenharia.com', '11976669900',
    'Instalação de No-Break Rack 19"', 'Montagem de nobreak 1500VA em rack de telecomunicações e teste de autonomia.',
    '09725-210', 'Avenida Aldino Pinotti', 'Centro', 'São Bernardo do Campo', 'São Paulo',
    'Sala Técnica', '640', '2026-12-18 14:30:00', -23.69750000, -46.55600000, 4, 2
),
(
    'Vinícius Tavares', 'vinicius.tavares@spdigital.io', '11987770011',
    'Otimização de Roteamento e DNS', 'Configuração de DNS redundante, cache local e análise de latência.',
    '04116-030', 'Rua Domingos de Morais', 'Vila Mariana', 'São Paulo', 'São Paulo',
    'Conjunto 602', '1840', '2026-11-27 09:00:00', -23.59200000, -46.63650000, 5, 1
),
(
    'Débora Cristina Rocha', 'debora.rocha@utingsaude.com.br', '11998881122',
    'Instalação de Câmera Bullet Externa', 'Fixação de câmera IP com visão noturna IR e vedação contra chuva.',
    '09220-000', 'Avenida Presidente Costa e Silva', 'Utinga', 'Santo André', 'São Paulo',
    'Estacionamento', '820', '2026-12-04 13:30:00', -23.63800000, -46.53500000, 6, 2
),
(
    'Rafael Duarte', 'rafael.duarte@gmail.com', '11979992233',
    'Montagem e Configuração de PC Escritório', 'Montagem completa de máquina para planilhas, ERP e impressão fiscal.',
    '09941-200', 'Rua das Paineiras', 'Conceição', 'Diadema', 'São Paulo',
    'Casa 1', '125', '2026-11-27 10:00:00', -23.68680000, -46.60750000, 7, 1
),
(
    'Letícia Monteiro', 'leticia.monteiro@paulistacorp.com', '11980003344',
    'Configuração de Acesso Remoto RDP/VPN', 'Liberação segura de acesso remoto com autenticação multifator e log de conexões.',
    '01311-000', 'Avenida Paulista', 'Bela Vista', 'São Paulo', 'São Paulo',
    '21º andar', '2073', '2026-12-07 15:00:00', -23.55950000, -46.66050000, 8, 2
),
(
    'Eduardo Henrique Lima', 'eduardo.lima@mauacomercio.com.br', '11991114466',
    'Troca de Fonte de Alimentação PDV', 'Substituição de fonte 12V dedicada em terminal de autoatendimento.',
    '09310-330', 'Rua General Osório', 'Centro', 'Mauá', 'São Paulo',
    'Loja 4', '470', '2026-11-30 09:30:00', -23.66500000, -46.46020000, 9, 1
),
(
    'Amanda Cristina Silva', 'amanda.silva@zlfitness.com.br', '11972225577',
    'Configuração de Wi-Fi para Alunos', 'Criação de portal cativo e limitação de banda para rede de visitantes.',
    '03060-000', 'Rua Serra de Botucatu', 'Tatuapé', 'São Paulo', 'São Paulo',
    'Recepção', '1310', '2026-12-08 14:00:00', -23.54100000, -46.57250000, 10, 2
),
(
    'José Carlos Ferreira', 'jose.ferreira@diademalog.com.br', '11983336688',
    'Substituição de Cabo de Rede Externo', 'Troca de cabo UTP exposto por cabo blindado com proteção UV.',
    '09930-000', 'Avenida Antônio Sylvio Cunha Bueno', 'Conceição', 'Diadema', 'São Paulo',
    'Guarita', '560', '2026-11-30 08:30:00', -23.69020000, -46.60900000, 1, 1
),
(
    'Bruna Carvalho', 'bruna.carvalho@abcservicos.com.br', '11994447799',
    'Atualização de Antivírus Corporativo', 'Implantação de console centralizado e varredura completa em 10 estações.',
    '09070-000', 'Rua das Figueiras', 'Jardim', 'Santo André', 'São Paulo',
    'Sala 302', '850', '2026-12-09 11:00:00', -23.66050000, -46.54250000, 2, 2
),
(
    'Thiago Mendes', 'thiago.mendes@scsolucoes.com.br', '11975558800',
    'Configuração de Switch Gerenciável L2', 'Configuração de portas trunk, STP e monitoramento SNMP.',
    '09510-001', 'Rua Visconde de Inhaúma', 'Oswaldo Cruz', 'São Caetano do Sul', 'São Paulo',
    '2º andar', '730', '2026-11-30 15:30:00', -23.61600000, -46.55500000, 3, 1
),
(
    'Natália Souza', 'natalia.souza@sbccomercio.com.br', '11986669911',
    'Instalação de Leitor de Código de Barras', 'Configuração de leitores 2D sem fio em 3 estações de expedição.',
    '09750-300', 'Rua Marechal Deodoro', 'Centro', 'São Bernardo do Campo', 'São Paulo',
    'Expedição', '1520', '2026-12-10 09:00:00', -23.70400000, -46.55350000, 4, 2
),
(
    'Gabriel Martins', 'gabriel.martins@saudetech.com', '11997770022',
    'Configuração de Backup Incremental', 'Agendamento de cópia diária em nuvem com retenção de 30 dias.',
    '04141-000', 'Rua Vergueiro', 'Saúde', 'São Paulo', 'São Paulo',
    'Conjunto 901', '3420', '2026-12-01 13:30:00', -23.60400000, -46.63500000, 5, 1
),
(
    'Patrícia Andrade', 'patricia.andrade@camilaodonto.com.br', '11978881133',
    'Troca de Placa de Rede Wi-Fi em Notebook', 'Substituição de adaptador interno dual-band e atualização de drivers.',
    '09210-120', 'Rua Coronel Sezefredo Fagundes', 'Utinga', 'Santo André', 'São Paulo',
    'Consultório 2', '240', '2026-12-11 16:00:00', -23.64250000, -46.53800000, 6, 2
),
(
    'Lucas Oliveira', 'lucas.oliveira@diademaindustria.com', '11989992244',
    'Revisão de CFTV e Gravação NVR', 'Verificação de capacidade de disco e ajuste de detecção de movimento.',
    '09960-000', 'Avenida São José', 'Piraporinha', 'Diadema', 'São Paulo',
    'Portaria', '1120', '2026-12-02 08:30:00', -23.70050000, -46.59400000, 7, 1
),
(
    'Mariana Santos', 'mariana.santos@jardinsarq.com.br', '11970003355',
    'Instalação de Roteador Empresarial', 'Configuração de failover WAN e rede convidada isolada.',
    '01415-001', 'Rua Bela Cintra', 'Consolação', 'São Paulo', 'São Paulo',
    'Estúdio', '980', '2026-12-14 11:00:00', -23.55500000, -46.66300000, 8, 2
),
(
    'Fernando Barbosa', 'fernando.barbosa@mauamercado.com.br', '11981115566',
    'Limpeza e Manutenção em Computadores PDV', 'Limpeza interna, troca de pasta térmica e verificação de coolers.',
    '09320-000', 'Avenida João Ramalho', 'Vila Vitória', 'Mauá', 'São Paulo',
    'Caixa 1 a 4', '615', '2026-12-02 14:30:00', -23.66200000, -46.45700000, 9, 1
),
(
    'Camila Teixeira', 'camila.teixeira@tatuapevet.com.br', '11992226677',
    'Configuração de Rede Local e Compartilhamento', 'Configuração de pastas de rede, permissões de usuário e impressora.',
    '03305-000', 'Rua Coelho Lisboa', 'Tatuapé', 'São Paulo', 'São Paulo',
    'Clínica', '410', '2026-12-15 09:00:00', -23.54450000, -46.56550000, 10, 2
),
(
    'Rodrigo Gomes', 'rodrigo.gomes@gmail.com', '11973337788',
    'Diagnóstico de Lentidão em Sistema', 'Análise de uso de CPU/RAM e otimização de inicialização do Windows.',
    '09910-100', 'Rua João de Barros', 'Centro', 'Diadema', 'São Paulo',
    'Apto 15', '205', '2026-11-11 10:00:00', -23.68550000, -46.61850000, 1, 1
),
(
    'Juliana Costa', 'juliana.costa@santoandrecont.com', '11984448899',
    'Instalação de Estabilizador e Filtro de Linha', 'Organização de cabos de energia e proteção para 4 estações de trabalho.',
    '09015-200', 'Rua Campos Sales', 'Centro', 'Santo André', 'São Paulo',
    'Sala 14', '530', '2026-11-11 15:00:00', -23.65900000, -46.53250000, 2, 1
),
(
    'Bruno Alves', 'bruno.alves@scsmotors.com.br', '11995559900',
    'Configuração de Câmeras na Oficina', 'Instalação de 2 câmeras IP resistentes a poeira e acesso via navegador.',
    '09530-000', 'Rua Serafim Constantino', 'Centro', 'São Caetano do Sul', 'São Paulo',
    'Box 2', '175', '2026-11-12 11:00:00', -23.61800000, -46.56050000, 3, 1
),
(
    'Tatiane Pereira', 'tatiane.pereira@sbcgrafica.com.br', '11976660011',
    'Calibração e Configuração de Impressora', 'Ajuste de perfil de cores e configuração de fila de impressão em rede.',
    '09720-310', 'Rua Marechal Rondon', 'Centro', 'São Bernardo do Campo', 'São Paulo',
    'Galpão 1', '890', '2026-11-12 16:00:00', -23.70100000, -46.55450000, 4, 1
),
(
    'Rafael Martins', 'rafael.martins@vilamariana.com', '11987771122',
    'Substituição de Cabo HDMI e Suporte', 'Instalação de suporte articulado e passagem de cabo HDMI 4K embutido.',
    '04012-000', 'Rua França Pinto', 'Vila Mariana', 'São Paulo', 'São Paulo',
    'Sala de Reunião', '760', '2026-11-13 09:30:00', -23.58450000, -46.63800000, 5, 1
),
(
    'Vanessa Silva', 'vanessa.silva@utingsistemas.com.br', '11998882233',
    'Configuração de Backup em HD Externo', 'Automação de backup semanal com verificação de integridade dos arquivos.',
    '09230-100', 'Avenida dos Estados', 'Utinga', 'Santo André', 'São Paulo',
    'Sala 04', '2150', '2026-11-13 14:30:00', -23.63650000, -46.54400000, 6, 1
),
(
    'Diego Ferreira', 'diego.ferreira@diademapecas.com.br', '11979993344',
    'Troca de Bateria CMOS e Ajuste de BIOS', 'Substituição de bateria CR2032, ajuste de data/hora e ordem de boot.',
    '09940-000', 'Rua Américo Brasiliense', 'Centro', 'Diadema', 'São Paulo',
    'Balcão', '340', '2026-11-13 10:00:00', -23.68300000, -46.61550000, 7, 1
),
(
    'Helena Rocha', 'helena.rocha@consulado.com.br', '11980004455',
    'Instalação de Ponto de Rede para Ramal', 'Passagem de cabo Cat6 e crimpagem de tomada RJ45 para telefone IP.',
    '01304-001', 'Rua da Consolação', 'Consolação', 'São Paulo', 'São Paulo',
    'Conjunto 405', '2410', '2026-11-13 15:30:00', -23.55400000, -46.66150000, 8, 1
),
(
    'Gustavo Carvalho', 'gustavo.carvalho@mauaplast.com.br', '11991115577',
    'Configuração de Switch 16 Portas', 'Instalação de switch rackmount e organização de cabos na sala técnica.',
    '09350-000', 'Avenida Portugal', 'Jardim Pedroso', 'Mauá', 'São Paulo',
    'Sala Técnica', '1190', '2026-11-16 09:00:00', -23.66750000, -46.45300000, 9, 1
),
(
    'Larissa Ribeiro', 'larissa.ribeiro@tatuapeestetica.com', '11972226688',
    'Instalação de Roteador Mesh Duplo', 'Cobertura de Wi-Fi estável em clínica de dois pavimentos.',
    '03312-000', 'Rua Antônio de Barros', 'Tatuapé', 'São Paulo', 'São Paulo',
    'Recepção', '885', '2026-11-16 14:00:00', -23.54250000, -46.56700000, 10, 1
),
(
    'Matheus Lima', 'matheus.lima@diadematech.com.br', '11983337799',
    'Configuração de Impressora Fiscal SAT', 'Vinculação de equipamento SAT, teste de emissão e configuração de rede.',
    '09910-300', 'Rua Graciosa', 'Centro', 'Diadema', 'São Paulo',
    'Loja 2', '412', '2026-11-16 11:00:00', -23.68600000, -46.61750000, 1, 1
),
(
    'Carolina Almeida', 'carolina.almeida@abcclinica.com.br', '11994448800',
    'Instalação de Câmera de Recepção', 'Instalação de câmera IP interna com áudio e gravação contínua.',
    '09080-000', 'Avenida Dom Pedro II', 'Jardim', 'Santo André', 'São Paulo',
    'Recepção', '1190', '2026-11-16 15:00:00', -23.65400000, -46.54700000, 2, 1
),
(
    'Henrique Souza', 'henrique.souza@scscontabil.com.br', '11975559911',
    'Manutenção em Estação de Trabalho', 'Substituição de cooler ruidoso e limpeza geral de gabinete.',
    '09520-200', 'Rua Rio Branco', 'Centro', 'São Caetano do Sul', 'São Paulo',
    'Sala 09', '620', '2026-11-17 13:00:00', -23.61700000, -46.55700000, 3, 1
),
(
    'Beatriz Costa', 'beatriz.costa@sbcservicos.com.br', '11986660022',
    'Configuração de Rede para Impressora', 'Configuração de IP estático e drivers em 3 computadores.',
    '09720-100', 'Rua Santa Filomena', 'Centro', 'São Bernardo do Campo', 'São Paulo',
    'Sala 18', '295', '2026-11-18 14:30:00', -23.69900000, -46.55200000, 4, 1
),
(
    'Felipe Oliveira', 'felipe.oliveira@spcomercio.com.br', '11997771133',
    'Troca de Cabo de Rede em Rack', 'Substituição de patch cord danificado e teste de link Gigabit.',
    '04014-000', 'Rua Sena Madureira', 'Vila Mariana', 'São Paulo', 'São Paulo',
    'Subsolo', '510', '2026-11-19 15:00:00', -23.59100000, -46.63900000, 5, 1
),
(
    'Aline Martins', 'aline.martins@utingsaude.com.br', '11978882244',
    'Configuração de Tablet para Recepção', 'Bloqueio de modo quiosque e configuração de Wi-Fi corporativo.',
    '09220-200', 'Rua das Monções', 'Utinga', 'Santo André', 'São Paulo',
    'Balcão', '315', '2026-11-20 10:30:00', -23.64100000, -46.53900000, 6, 1
),
(
    'Renato Ferreira', 'renato.ferreira@diademaauto.com', '11989993355',
    'Instalação de No-Break para Caixa', 'Instalação de no-break 700VA para proteção de terminal PDV.',
    '09930-150', 'Rua Oriente', 'Conceição', 'Diadema', 'São Paulo',
    'Caixa 2', '485', '2026-11-20 11:30:00', -23.68800000, -46.61100000, 7, 1
),
(
    'Sandra Barbosa', 'sandra.barbosa@paulistaeng.com.br', '11970004466',
    'Revisão de Cabeamento Estruturado', 'Identificação de portas no patch panel e troca de conectores.',
    '01414-000', 'Rua Haddock Lobo', 'Cerqueira César', 'São Paulo', 'São Paulo',
    '12º andar', '1320', '2026-11-23 14:00:00', -23.56250000, -46.66450000, 8, 1
),
(
    'Wagner Rocha', 'wagner.rocha@mauatecnica.com.br', '11981116677',
    'Instalação de Roteador Wi-Fi Dual Band', 'Substituição de roteador antigo e configuração de senha segura.',
    '09310-100', 'Rua Campos Sales', 'Centro', 'Mauá', 'São Paulo',
    'Escritório', '140', '2026-11-23 16:00:00', -23.66580000, -46.46150000, 9, 1
),
(
    'Priscila Silva', 'priscila.silva@tatuapelojas.com.br', '11992227788',
    'Manutenção em Leitor de Código de Barras', 'Limpeza óptica, recalibração e teste de leitura em caixa.',
    '03062-000', 'Rua Tuiuti', 'Tatuapé', 'São Paulo', 'São Paulo',
    'Loja 6', '1540', '2026-11-23 10:30:00', -23.54020000, -46.57500000, 10, 1
),
(
    'Eduardo Santos', 'eduardo.santos@diademalog.com.br', '11973338899',
    'Instalação de Ponto de Rede Extra', 'Passagem de cabo Cat5e e instalação de tomada de parede.',
    '09920-200', 'Rua Salgado de Castro', 'Centro', 'Diadema', 'São Paulo',
    'Sala 03', '210', '2026-11-10 09:00:00', -23.68420000, -46.61780000, 1, 4
),
(
    'Camila Mendes', 'camila.mendes@abcservicos.com.br', '11984449900',
    'Configuração de Conta de E-mail em Outlook', 'Configuração IMAP/SMTP e sincronização de agenda em 2 estações.',
    '09015-000', 'Rua Coronel Alfredo Flaquer', 'Centro', 'Santo André', 'São Paulo',
    'Sala 10', '390', '2026-11-10 14:00:00', -23.65800000, -46.53200000, 2, 4
),
(
    'Lucas Ribeiro', 'lucas.ribeiro@scsolucoes.com.br', '11995550011',
    'Troca de Cabo de Alimentação e Fonte', 'Substituição de cabo de força e teste de tensão em desktop.',
    '09510-100', 'Rua Manoel Coelho', 'Centro', 'São Caetano do Sul', 'São Paulo',
    'Apto 12', '230', '2026-11-11 13:30:00', -23.61580000, -46.56850000, 3, 4
),
(
    'Mariana Carvalho', 'mariana.carvalho@sbccomercio.com.br', '11976661122',
    'Organização de Cabos Sob Mesa', 'Fixação de calhas, abraçadeiras e identificação de cabos de rede/energia.',
    '09750-100', 'Avenida Lucas Nogueira Garcez', 'Centro', 'São Bernardo do Campo', 'São Paulo',
    'Sala 05', '780', '2026-11-12 15:00:00', -23.70000000, -46.55180000, 4, 4
),
(
    'Thiago Ferreira', 'thiago.ferreira@saudetech.com', '11987772233',
    'Instalação de Suporte de Monitor Duplo', 'Montagem de suporte articulado para dois monitores de 24 polegadas.',
    '04101-100', 'Rua Vergueiro', 'Vila Mariana', 'São Paulo', 'São Paulo',
    'Conjunto 304', '1650', '2026-11-13 11:00:00', -23.58750000, -46.63750000, 5, 4
),
(
    'Leonardo Peixoto', 'leonardo.peixoto@santoamaro.com.br', '11981120001',
    'Instalação de Access Point PoE', 'Fixação em teto de gesso, passagem de Cat6 e configuração de SSID.',
    '04740-000', 'Rua Amador Bueno', 'Santo Amaro', 'São Paulo', 'São Paulo',
    'Sala 102', '640', '2026-11-25 10:00:00', -23.65250000, -46.70850000, 11, 1
),
(
    'Natasha Magalhães', 'natasha.magalhaes@lapanet.com.br', '11981120002',
    'Auditoria de Segurança em Roteador', 'Revisão de portas abertas, UPnP, senha administrativa e atualização.',
    '05071-000', 'Rua Guaicurus', 'Lapa', 'São Paulo', 'São Paulo',
    'Galpão 1', '890', '2026-12-16 09:30:00', -23.52400000, -46.70100000, 12, 2
),
(
    'Murilo Campos', 'murilo.campos@santanacorp.com.br', '11981120003',
    'Montagem de Servidor de Backup', 'Configuração de RAID 5, volume iSCSI e rotina de snapshot.',
    '02011-000', 'Avenida Cruzeiro do Sul', 'Santana', 'São Paulo', 'São Paulo',
    '8º andar', '1820', '2026-11-27 11:00:00', -23.50800000, -46.62500000, 13, 1
),
(
    'Evelyn Vasques', 'evelyn.vasques@moocaindustria.com.br', '11981120004',
    'Substituição de Switch 48 Portas', 'Troca de equipamento em rack principal e reconfiguração de VLANs.',
    '03104-000', 'Rua da Mooca', 'Mooca', 'São Paulo', 'São Paulo',
    'Sala Servidores', '2450', '2026-12-17 14:00:00', -23.55600000, -46.59700000, 14, 2
),
(
    'Alexsandro Cunha', 'alexsandro.cunha@osascohub.com.br', '11981120005',
    'Instalação de Link Redundante 4G', 'Configuração de roteador dual-WAN com failover automático.',
    '06010-000', 'Rua Antônio Agu', 'Centro', 'Osasco', 'São Paulo',
    'Sobreloja', '415', '2026-11-30 10:30:00', -23.53250000, -46.77600000, 15, 1
),
(
    'Poliana Freitas', 'poliana.freitas@guarulhoslog.com.br', '11981120006',
    'Instalação de 8 Câmeras Perimetrais', 'Cobertura de pátio com câmeras varifocais IP e gravação em NVR.',
    '07011-000', 'Avenida Paulo Faccini', 'Centro', 'Guarulhos', 'São Paulo',
    'Portaria Principal', '1340', '2026-12-18 09:00:00', -23.46100000, -46.53500000, 16, 2
),
(
    'Cristiano Barros', 'cristiano.barros@alphatech.com.br', '11981120007',
    'Configuração de SD-WAN e VPN', 'Interligação de filial em Barueri com matriz na Capital via túnel seguro.',
    '06454-000', 'Alameda Rio Negro', 'Alphaville', 'Barueri', 'São Paulo',
    'Torre B, Conj 701', '1030', '2026-11-30 15:00:00', -23.50100000, -46.84900000, 17, 1
),
(
    'Mirela Nogueira', 'mirela.nogueira@suzanocom.com.br', '11981120008',
    'Reparo em Cabeamento e Tomadas', 'Substituição de tomadas RJ45 danificadas e teste de rede em 5 pontos.',
    '08675-000', 'Rua General Francisco Glicério', 'Centro', 'Suzano', 'São Paulo',
    'Loja 2', '520', '2026-12-04 08:00:00', -23.54300000, -46.31000000, 18, 2
),
(
    'Douglas Oliveira', 'douglas.oliveira@mogisistemas.com.br', '11981120009',
    'Atualização de Servidor Windows Server', 'Instalação de patches cumulativos, ajuste de AD e verificação de logs.',
    '08780-000', 'Avenida Voluntário Fernando Pinheiro Franco', 'Centro', 'Mogi das Cruzes', 'São Paulo',
    '3º andar', '610', '2026-12-01 09:30:00', -23.52200000, -46.18800000, 19, 1
),
(
    'Taís Monteiro', 'tais.monteiro@ribeiraopires.com.br', '11981120010',
    'Configuração de Wi-Fi em Pousada', 'Instalação de 5 access points externos para cobertura de áreas comuns.',
    '09400-000', 'Rua Coronel Oliveira Lima', 'Centro', 'Ribeirão Pires', 'São Paulo',
    'Recepção', '380', '2026-12-07 11:00:00', -23.71100000, -46.41200000, 20, 2
),
(
    'Wesley Cardoso', 'wesley.cardoso@vilaprudente.com.br', '11981120011',
    'Instalação de No-Break Torre 3kVA', 'Instalação de nobreak online dupla conversão para servidor e rede.',
    '03125-000', 'Avenida Professor Luiz Ignácio Anhaia Mello', 'Vila Prudente', 'São Paulo', 'São Paulo',
    'Galpão A', '2890', '2026-12-01 14:00:00', -23.58800000, -46.58100000, 21, 1
),
(
    'Andressa Pires', 'andressa.pires@centrosp.com.br', '11981120012',
    'Manutenção em Estações de Atendimento', 'Limpeza, otimização e configuração de impressão em 6 guichês.',
    '01046-000', 'Rua da Consolação', 'República', 'São Paulo', 'São Paulo',
    'Térreo', '410', '2026-12-08 15:30:00', -23.54850000, -46.64100000, 22, 2
),
(
    'Emanuel Duarte', 'emanuel.duarte@pinheirosdev.com.br', '11981120013',
    'Configuração de Rede Wi-Fi 6E', 'Instalação de access point Wi-Fi 6E e separação de rede IoT.',
    '05422-000', 'Rua Pinheiros', 'Pinheiros', 'São Paulo', 'São Paulo',
    'Conjunto 54', '1450', '2026-12-02 09:00:00', -23.56700000, -46.70100000, 23, 1
),
(
    'Franciele Prado', 'franciele.prado@itaquerashop.com.br', '11981120014',
    'Instalação de Leitores de Cartão e PDV', 'Configuração de rede segura para terminais de pagamento em 4 caixas.',
    '08210-000', 'Rua Augusto Carlos Bauman', 'Itaquera', 'São Paulo', 'São Paulo',
    'Loja 18', '770', '2026-12-09 10:30:00', -23.54100000, -46.47200000, 24, 2
),
(
    'Breno Tavares', 'breno.tavares@brooklinbiz.com.br', '11981120015',
    'Montagem e Configuração de Rack 24U', 'Organização de patch panel, switch, nobreak e identificação de cabos.',
    '04571-000', 'Avenida Engenheiro Luís Carlos Berrini', 'Brooklin', 'São Paulo', 'São Paulo',
    '12º andar', '1250', '2026-12-02 14:00:00', -23.60800000, -46.69700000, 25, 1
),
(
    'Kelly Siqueira', 'kelly.siqueira@taboaonet.com.br', '11981120016',
    'Diagnóstico de Intermitência em Rede', 'Análise de loop de rede, STP e substituição de cabo danificado.',
    '06763-000', 'Rodovia Régis Bittencourt', 'Centro', 'Taboão da Serra', 'São Paulo',
    'Galpão 3', '1680', '2026-12-10 16:00:00', -23.64800000, -46.75200000, 26, 2
),
(
    'Rômulo Azevedo', 'romulo.azevedo@ceramicano.com.br', '11981120017',
    'Instalação de Câmera PTZ Externa', 'Instalação de câmera dome motorizada com zoom óptico e preset de ronda.',
    '09522-000', 'Rua das Paineiras', 'Cerâmica', 'São Caetano do Sul', 'São Paulo',
    'Estacionamento', '310', '2026-12-03 08:30:00', -23.62500000, -46.55300000, 27, 1
),
(
    'Suellen Castro', 'suellen.castro@assuncaoeng.com.br', '11981120018',
    'Configuração de Backup em NAS', 'Configuração de RAID 1, permissões SMB e replicação para nuvem.',
    '09861-000', 'Avenida Humberto de Alencar Castelo Branco', 'Assunção', 'São Bernardo do Campo', 'São Paulo',
    'Sala 02', '2980', '2026-12-11 10:00:00', -23.68100000, -46.54400000, 28, 2
),
(
    'Gerson Moreira', 'gerson.moreira@freguesiaweb.com.br', '11981120019',
    'Troca de SSD e Upgrade de RAM', 'Upgrade de 16GB para 32GB DDR4 e SSD NVMe 1TB em workstation.',
    '02925-000', 'Largo da Matriz de Nossa Senhora do Ó', 'Freguesia do Ó', 'São Paulo', 'São Paulo',
    'Sala 11', '145', '2026-12-03 13:30:00', -23.51200000, -46.71500000, 29, 1
),
(
    'Daiane Lopes', 'daiane.lopes@penhacom.com.br', '11981120020',
    'Instalação de 4 Pontos de Rede Cat6A', 'Passagem de cabo em eletrocalha, crimpagem e certificação.',
    '03632-000', 'Rua Doutor João Ribeiro', 'Penha', 'São Paulo', 'São Paulo',
    'Sobreloja', '590', '2026-12-14 15:30:00', -23.52800000, -46.51600000, 30, 2
),
(
    'Adilson Borges', 'adilson.borges@interlagostech.com.br', '11981120021',
    'Manutenção em Sistema de CFTV', 'Troca de 2 câmeras queimadas, ajuste de ângulo e teste de gravação.',
    '04775-000', 'Avenida Interlagos', 'Interlagos', 'São Paulo', 'São Paulo',
    'Portaria 1', '3450', '2026-12-04 09:00:00', -23.66900000, -46.70200000, 31, 2
),
(
    'Natália Guimarães', 'natalia.guimaraes@tucuruvisaude.com.br', '11981120022',
    'Configuração de Rede Médica Isolada', 'Segmentação de rede de equipamentos médicos e PACS com VLAN.',
    '02404-000', 'Avenida Tucuruvi', 'Tucuruvi', 'São Paulo', 'São Paulo',
    '1º andar', '1120', '2026-12-04 11:00:00', -23.48100000, -46.63400000, 32, 2
),
(
    'Valdir Santana', 'valdir.santana@granjaviana.com.br', '11981120023',
    'Instalação de Roteador Mesh Externo', 'Cobertura de Wi-Fi em condomínio comercial com 3 unidades externas.',
    '06709-000', 'Estrada do Capuava', 'Granja Viana', 'Cotia', 'São Paulo',
    'Bloco C', '820', '2026-12-04 14:00:00', -23.56100000, -46.87400000, 33, 2
),
(
    'Silvana Ramos', 'silvana.ramos@capuavalog.com.br', '11981120024',
    'Revisão de Cabeamento de Galpão', 'Inspeção de cabos suspensos, troca de conectores e teste de sinal.',
    '09380-000', 'Avenida dos Estados', 'Capuava', 'Mauá', 'São Paulo',
    'Doca 7', '5400', '2026-12-04 16:00:00', -23.63850000, -46.43200000, 34, 2
),
(
    'Jorge Henrique Dias', 'jorge.dias@scsauto.com.br', '11981120025',
    'Instalação de Câmera de Pátio', 'Instalação de câmera IP com proteção IP67 e acesso local.',
    '09520-050', 'Rua Baraldi', 'Centro', 'São Caetano do Sul', 'São Paulo',
    'Pátio', '620', '2026-11-23 14:00:00', -23.61720000, -46.55900000, 3, 1
),
(
    'Luciana Prado', 'luciana.prado@abcclinic.com.br', '11981120026',
    'Configuração de Impressora Fiscal', 'Instalação de driver, configuração de rede e teste de cupom.',
    '09015-100', 'Rua Eliza Fláquer', 'Centro', 'Santo André', 'São Paulo',
    'Caixa 1', '185', '2026-11-24 09:30:00', -23.65880000, -46.53350000, 2, 1
),
(
    ' Robson Teixeira', 'robson.teixeira@diademaplast.com.br', '11981120027',
    'Troca de Cooler e Limpeza de Servidor', 'Substituição de ventoinha com falha e limpeza de filtros de poeira.',
    '09910-200', 'Avenida Antônio Piranga', 'Centro', 'Diadema', 'São Paulo',
    'Sala TI', '490', '2026-11-25 11:00:00', -23.68350000, -46.61600000, 1, 1
),
(
    'Márcia Helena Alves', 'marcia.alves@sbcmed.com.br', '11981120028',
    'Configuração de Acesso Remoto Seguro', 'Configuração de VPN e permissões para suporte remoto.',
    '09720-200', 'Rua Marechal Deodoro', 'Centro', 'São Bernardo do Campo', 'São Paulo',
    'Sala 06', '910', '2026-11-26 15:00:00', -23.70020000, -46.55380000, 4, 1
),
(
    'Otávio Augusto Barros', 'otavio.barros@vilamarianadev.com.br', '11981120029',
    'Instalação de Patch Panel 24 Portas', 'Montagem em rack, crimpagem de 18 cabos e identificação.',
    '04010-000', 'Rua Domingos de Morais', 'Vila Mariana', 'São Paulo', 'São Paulo',
    'Conjunto 302', '1120', '2026-11-27 10:30:00', -23.58800000, -46.63720000, 5, 1
),
(
    'Cláudio Roberto Nunes', 'claudio.nunes@utingsaude.com.br', '11981120030',
    'Revisão de Rede Wi-Fi Corporativa', 'Ajuste de canais, potência de transmissão e teste de roaming.',
    '09220-050', 'Rua Oratório', 'Utinga', 'Santo André', 'São Paulo',
    'Recepção', '1420', '2026-11-27 13:30:00', -23.63950000, -46.53600000, 6, 1
),
(
    'Juliana Cristina Rocha', 'juliana.rocha2@diademalog.com.br', '11981120031',
    'Substituição de Cabo Óptico Drop', 'Troca de cabo drop danificado e fusão/conectorização.',
    '09940-100', 'Rua Graciosa', 'Centro', 'Diadema', 'São Paulo',
    'Entrada', '730', '2026-11-30 11:00:00', -23.68500000, -46.61500000, 7, 1
),
(
    'Rafael Henrique Costa', 'rafael.costa@paulistacorp.com.br', '11981120032',
    'Configuração de Firewall e Proxy', 'Regras de filtragem de conteúdo e monitoramento de tráfego.',
    '01310-100', 'Avenida Paulista', 'Bela Vista', 'São Paulo', 'São Paulo',
    '16º andar', '1106', '2026-11-30 10:00:00', -23.56350000, -46.65400000, 8, 1
),
(
    'Ana Beatriz Ferreira', 'ana.ferreira@mauatech.com.br', '11981120033',
    'Instalação de Leitor Biométrico de Porta', 'Instalação de controle de acesso com cadastro de 25 digitais.',
    '09310-050', 'Rua Campos Sales', 'Centro', 'Mauá', 'São Paulo',
    'Acesso Restrito', '390', '2026-11-26 14:00:00', -23.66650000, -46.46200000, 9, 5
),
(
    'Pedro Lucas Mendes', 'pedro.mendes@tatuapeauto.com.br', '11981120034',
    'Diagnóstico de Falha em Switch PoE', 'Teste de orçamento PoE e substituição de fonte interna.',
    '03061-000', 'Rua Tuiuti', 'Tatuapé', 'São Paulo', 'São Paulo',
    'Oficina', '1210', '2026-11-27 15:30:00', -23.54050000, -46.57400000, 10, 5
),
(
    'Camila Soares Lima', 'camila.lima@santoamaro.com.br', '11981120035',
    'Configuração de Impressora de Etiquetas', 'Calibração de sensor térmico e configuração de layout ZPL.',
    '04741-000', 'Rua Borba Gato', 'Santo Amaro', 'São Paulo', 'São Paulo',
    'Expedição', '280', '2026-11-27 09:00:00', -23.65400000, -46.70600000, 11, 5
),
(
    'Thiago Augusto Prado', 'thiago.prado@lapanet.com.br', '11981120036',
    'Instalação de Roteador Duplo WAN', 'Balanceamento de carga entre dois provedores de fibra.',
    '05070-000', 'Rua Clélia', 'Lapa', 'São Paulo', 'São Paulo',
    'Sala 08', '940', '2026-11-30 16:00:00', -23.52600000, -46.69800000, 12, 5
),
(
    'Bianca Cristina Silva', 'bianca.silva@santanacorp.com.br', '11981120037',
    'Revisão de Cabeamento de Rede', 'Teste de 10 pontos de rede e substituição de conectores.',
    '02012-000', 'Rua Voluntários da Pátria', 'Santana', 'São Paulo', 'São Paulo',
    'Sala 42', '1650', '2026-11-30 14:30:00', -23.50400000, -46.62700000, 13, 5
),
(
    'Gabriel Henrique Souza', 'gabriel.souza@moocaindustria.com.br', '11981120038',
    'Instalação de Câmera Interna Full HD', 'Instalação de 2 câmeras dome na área de estoque.',
    '03105-000', 'Rua Taquari', 'Mooca', 'São Paulo', 'São Paulo',
    'Estoque', '810', '2026-11-25 16:00:00', -23.55450000, -46.59500000, 14, 4
),
(
    'Mariana Eduarda Rocha', 'mariana.rocha@osascohub.com.br', '11981120039',
    'Configuração de Servidor de Impressão', 'Centralização de filas de impressão em rede local.',
    '06013-000', 'Rua Primitiva Vianco', 'Centro', 'Osasco', 'São Paulo',
    '2º andar', '670', '2026-11-26 11:30:00', -23.53350000, -46.77800000, 15, 4
),
(
    'Lucas Gabriel Pereira', 'lucas.pereira@guarulhoslog.com.br', '11981120040',
    'Troca de Bateria de No-Break 1500VA', 'Substituição de baterias e teste de autonomia sob carga.',
    '07012-000', 'Rua Felício Marcondes', 'Centro', 'Guarulhos', 'São Paulo',
    'Sala TI', '450', '2026-11-27 13:00:00', -23.46300000, -46.53200000, 16, 4
),
(
    'Fernanda Beatriz Castro', 'fernanda.castro@alphatech.com.br', '11981120041',
    'Configuração de Wi-Fi em Sala de Reunião', 'Instalação de access point dedicado e rede convidada.',
    '06453-000', 'Alameda Araguaia', 'Alphaville', 'Barueri', 'São Paulo',
    'Conjunto 904', '2100', '2026-11-27 11:30:00', -23.50300000, -46.84700000, 17, 4
),
(
    'Rodrigo Eduardo Martins', 'rodrigo.martins2@suzanocom.com.br', '11981120042',
    'Instalação de No-Break de Mesa', 'Instalação de nobreak 1200VA para estação de caixa.',
    '08670-000', 'Rua Benjamin Constant', 'Centro', 'Suzano', 'São Paulo',
    'Caixa', '220', '2026-11-30 15:00:00', -23.54200000, -46.31200000, 18, 4
),
(
    'Patrícia Helena Gomes', 'patricia.gomes2@mogisistemas.com.br', '11981120043',
    'Configuração de Backup em HD Externo', 'Configuração de rotina automática com criptografia.',
    '08780-100', 'Rua José Bonifácio', 'Centro', 'Mogi das Cruzes', 'São Paulo',
    'Sala 03', '330', '2026-11-30 13:00:00', -23.52300000, -46.18900000, 19, 4
),
(
    'Bruno Henrique Almeida', 'bruno.almeida@ribeiraopires.com.br', '11981120044',
    'Revisão de Roteador e Modem', 'Reinicialização, atualização de firmware e ajuste de DNS.',
    '09400-100', 'Avenida Humberto de Campos', 'Centro', 'Ribeirão Pires', 'São Paulo',
    'Loja 1', '190', '2026-12-01 07:30:00', -23.71200000, -46.41300000, 20, 1
),
(
    'Larissa Beatriz Dias', 'larissa.dias@vilaprudente.com.br', '11981120045',
    'Implantação de Rede Estruturada Cat6', 'Instalação de 16 pontos de rede, rack 16U e patch panel.',
    '03126-000', 'Rua Ibitirama', 'Vila Prudente', 'São Paulo', 'São Paulo',
    'Galpão 2', '1480', '2026-12-04 09:00:00', -23.58900000, -46.58300000, 21, 2
),
(
    'Gustavo Henrique Ribeiro', 'gustavo.ribeiro@centrosp.com.br', '11981120046',
    'Configuração de Servidor de Arquivos Linux', 'Configuração de compartilhamento Samba, cotas e backup.',
    '01045-000', 'Rua Barão de Itapetininga', 'República', 'São Paulo', 'São Paulo',
    '10º andar', '255', '2026-12-04 14:00:00', -23.54750000, -46.64000000, 22, 2
),
(
    'Aline Cristina Barbosa', 'aline.barbosa@pinheirosdev.com.br', '11981120047',
    'Instalação de Câmeras em Corredor', 'Instalação de 4 câmeras dome com gravação contínua.',
    '05423-000', 'Rua Teodoro Sampaio', 'Pinheiros', 'São Paulo', 'São Paulo',
    'Andar 2', '1890', '2026-12-07 10:00:00', -23.56600000, -46.69800000, 23, 2
),
(
    'Marcelo Augusto Carvalho', 'marcelo.carvalho@itaquerashop.com.br', '11981120048',
    'Configuração de Wi-Fi em Área de Alimentação', 'Instalação de 3 access points com balanceamento de clientes.',
    '08210-100', 'Rua Sabbado D’Angelo', 'Itaquera', 'São Paulo', 'São Paulo',
    'Praça Central', '420', '2026-12-07 08:30:00', -23.54200000, -46.47150000, 24, 2
),
(
    'Tatiana Helena Monteiro', 'tatiana.monteiro@brooklinbiz.com.br', '11981120049',
    'Auditoria de Link e Latência', 'Monitoramento de jitter, perda de pacotes e rota de rede.',
    '04571-010', 'Avenida das Nações Unidas', 'Brooklin', 'São Paulo', 'São Paulo',
    '19º andar', '12900', '2026-12-07 11:00:00', -23.60900000, -46.69850000, 25, 2
),
(
    'Vinícius Eduardo Teixeira', 'vinicius.teixeira@taboaonet.com.br', '11981120050',
    'Instalação de No-Break Rack 2kVA', 'Montagem em rack, conexão de servidores e teste de falha.',
    '06764-000', 'Estrada São Francisco', 'Taboão da Serra', 'Taboão da Serra', 'São Paulo',
    'Sala Servidores', '1120', '2026-12-08 09:30:00', -23.64900000, -46.75300000, 26, 2
),
(
    'Vanessa Cristina Freitas', 'vanessa.freitas@ceramicano.com.br', '11981120051',
    'Configuração de Impressora Multifuncional', 'Instalação em rede, digitalização para pasta SMB e e-mail.',
    '09522-100', 'Rua Amazonas', 'Cerâmica', 'São Caetano do Sul', 'São Paulo',
    'Administrativo', '1450', '2026-12-08 14:00:00', -23.62450000, -46.55250000, 27, 2
),
(
    'Henrique Gabriel Barros', 'henrique.barros@assuncaoeng.com.br', '11981120052',
    'Substituição de Switch 16 Portas PoE', 'Troca de equipamento e configuração de portas PoE para câmeras.',
    '09861-100', 'Rua dos Vianas', 'Assunção', 'São Bernardo do Campo', 'São Paulo',
    'Sala 12', '890', '2026-12-09 10:00:00', -23.68050000, -46.54350000, 28, 2
),
(
    'Isabela Helena Nogueira', 'isabela.nogueira@freguesiaweb.com.br', '11981120053',
    'Configuração de Backup em Nuvem Híbrido', 'Sincronização local em NAS com envio criptografado em nuvem.',
    '02926-000', 'Avenida Nossa Senhora do Ó', 'Freguesia do Ó', 'São Paulo', 'São Paulo',
    'Sobreloja', '1740', '2026-12-09 15:00:00', -23.51300000, -46.71600000, 29, 2
),
(
    'Caio Eduardo Oliveira', 'caio.oliveira@penhacom.com.br', '11981120054',
    'Instalação de Roteador Empresarial Dual-WAN', 'Configuração de failover entre fibra e link dedicado.',
    '03630-000', 'Avenida Amador Bueno da Veiga', 'Penha', 'São Paulo', 'São Paulo',
    'Loja 5', '1560', '2026-12-10 09:00:00', -23.52900000, -46.51500000, 30, 2
),
(
    'Fernanda Cristina Lopes', 'fernanda.lopes@interlagostech.com.br', '11981120055',
    'Revisão de Cabeamento de Rede Externo', 'Inspeção de cabos em conduítes externos e troca de emendas.',
    '04776-000', 'Rua Antônio de Oliveira', 'Interlagos', 'São Paulo', 'São Paulo',
    'Bloco 2', '630', '2026-12-10 13:30:00', -23.66850000, -46.70100000, 31, 2
),
(
    'Leandro Henrique Borges', 'leandro.borges@tucuruvisaude.com.br', '11981120056',
    'Atualização de Firmware em Access Points', 'Atualização de controladora e access points com janela de teste.',
    '02405-000', 'Rua Mazzei', 'Tucuruvi', 'São Paulo', 'São Paulo',
    'Recepção', '940', '2026-12-11 10:30:00', -23.48200000, -46.63300000, 32, 2
),
(
    'Aline Beatriz Guimarães', 'aline.guimaraes@granjaviana.com.br', '11981120057',
    'Instalação de 6 Câmeras IP Externas', 'Instalação de câmeras bullet, fonte centralizada e NVR.',
    '06708-000', 'Rua José Félix de Oliveira', 'Granja Viana', 'Cotia', 'São Paulo',
    'Portaria', '2210', '2026-12-11 14:30:00', -23.56200000, -46.87300000, 33, 2
),
(
    'Marcelo Eduardo Santana', 'marcelo.santana@capuavalog.com.br', '11981120058',
    'Configuração de Rede VLAN para Logística', 'Separação de rede de coletores, câmeras e escritório.',
    '09380-100', 'Rua das Hortências', 'Capuava', 'Mauá', 'São Paulo',
    'Galpão 4', '410', '2026-12-11 09:00:00', -23.63900000, -46.43300000, 34, 2
),
(
    'Patrícia Cristina Ramos', 'patricia.ramos@scsnegocios.com.br', '11981120059',
    'Configuração de VPN Site-to-Site', 'Túnel IPsec permanente entre unidades de São Caetano e Diadema.',
    '09520-300', 'Avenida Goiás', 'Santa Paula', 'São Caetano do Sul', 'São Paulo',
    'Conjunto 201', '1120', '2026-12-14 10:00:00', -23.61900000, -46.55750000, 3, 2
),
(
    'Renato Henrique Dias', 'renato.dias@abcservicos.com.br', '11981120060',
    'Montagem de Estação de Trabalho Completa', 'Montagem de PC, instalação de sistema, Office e antivírus.',
    '09015-300', 'Rua Bernardino de Campos', 'Centro', 'Santo André', 'São Paulo',
    'Sala 19', '275', '2026-12-14 14:00:00', -23.65950000, -46.53150000, 2, 2
),
(
    'Sandra Cristina Prado', 'sandra.prado@diademaauto.com', '11981120061',
    'Instalação de Leitor de Código de Barras USB', 'Configuração de leitores em 3 caixas e teste de leitura.',
    '09910-400', 'Rua Graciosa', 'Centro', 'Diadema', 'São Paulo',
    'Caixa 1 a 3', '615', '2026-12-15 09:30:00', -23.68580000, -46.61700000, 1, 2
),
(
    'Wagner Eduardo Teixeira', 'wagner.teixeira@sbcengenharia.com', '11981120062',
    'Revisão de No-Break e Cabeamento', 'Teste de baterias, limpeza de rack e organização de cabos.',
    '09720-400', 'Avenida Pereira Barreto', 'Centro', 'São Bernardo do Campo', 'São Paulo',
    'Sala Técnica', '1340', '2026-12-15 13:30:00', -23.69800000, -46.55500000, 4, 2
),
(
    'Priscila Helena Alves', 'priscila.alves@spdigital.io', '11981120063',
    'Instalação de Access Point de Teto', 'Instalação e configuração de AP dual-band em escritório.',
    '04116-060', 'Rua Luís Góis', 'Vila Mariana', 'São Paulo', 'São Paulo',
    'Conjunto 705', '1520', '2026-12-16 10:30:00', -23.59150000, -46.63550000, 5, 2
),
(
    'Eduardo Cristina Barros', 'eduardo.barros@utingsaude.com.br', '11981120064',
    'Configuração de Impressora Fiscal e Rede', 'Configuração de IP estático, driver e teste de emissão.',
    '09220-150', 'Avenida dos Estados', 'Utinga', 'Santo André', 'São Paulo',
    'Balcão', '1950', '2026-12-16 15:00:00', -23.63750000, -46.53700000, 6, 2
),
(
    'Amanda Helena Nunes', 'amanda.nunes@diademalog.com.br', '11981120065',
    'Substituição de Cabo UTP e Conectorização', 'Troca de cabo danificado e crimpagem de conectores RJ45.',
    '09940-200', 'Rua das Paineiras', 'Conceição', 'Diadema', 'São Paulo',
    'Galpão 1', '340', '2026-12-17 09:00:00', -23.68700000, -46.60800000, 7, 2
),
(
    'José Henrique Oliveira', 'jose.oliveira@paulistacorp.com', '11981120066',
    'Configuração de Backup Automatizado', 'Agendamento de backup diário com alerta de status por e-mail.',
    '01311-100', 'Alameda Santos', 'Cerqueira César', 'São Paulo', 'São Paulo',
    '11º andar', '1800', '2026-12-17 14:00:00', -23.56500000, -46.65800000, 8, 2
),
(
    'Bruna Cristina Lopes', 'bruna.lopes@mauacomercio.com.br', '11981120067',
    'Manutenção em Terminal PDV', 'Limpeza interna, troca de cabo de alimentação e teste geral.',
    '09310-400', 'Rua General Osório', 'Centro', 'Mauá', 'São Paulo',
    'Caixa 2', '520', '2026-12-18 10:00:00', -23.66550000, -46.46080000, 9, 2
),
(
    'Thiago Eduardo Borges', 'thiago.borges@zlfitness.com.br', '11981120068',
    'Instalação de Câmera de Recepção', 'Instalação de câmera IP interna com áudio e acesso remoto.',
    '03060-100', 'Rua Serra de Bragança', 'Tatuapé', 'São Paulo', 'São Paulo',
    'Recepção', '1410', '2026-12-18 15:00:00', -23.54150000, -46.57150000, 10, 2
);
GO

-- Qualquer chamado ainda marcado como 'Pendente' (2) com data/hora anterior
-- ao momento atual passa automaticamente para 'Atrasado' (3).

DECLARE @DataReferencia DATETIME = '2026-12-03 16:34:00';

UPDATE Agendamento
SET StatusAgendamentoID = 3 -- Atrasado
WHERE StatusAgendamentoID = 2 -- Pendente
  AND DataAgendamento < @DataReferencia;
GO