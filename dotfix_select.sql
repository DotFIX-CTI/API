-- Execute conectado ao banco DotFix (Database=DotFix); Azure SQL não suporta USE

-- SELECT para conferência rápida dos totais por status e agendamentos após o ajuste
SELECT
    SA.StatusAgendamentoID,
    SA.NomeStatus,
    COUNT(A.AgendamentoID) AS TotalAgendamentos
FROM StatusAgendamento SA
LEFT JOIN Agendamento A ON A.StatusAgendamentoID = SA.StatusAgendamentoID
GROUP BY SA.StatusAgendamentoID, SA.NomeStatus
ORDER BY SA.StatusAgendamentoID;
GO

-- SELECT dos agendamentos, com nome da equipe e status
SELECT
    a.AgendamentoID,
    a.DataAgendamento,
    a.NomeCliente,
    a.NomeServico,
    a.Cidade,
    a.Bairro,
    ISNULL(e.NomeEquipe, 'Sem Equipe') AS NomeEquipe,
    sa.NomeStatus AS StatusAgendamento
FROM Agendamento a
LEFT JOIN Equipe e ON a.EquipeID = e.EquipeID
INNER JOIN StatusAgendamento sa ON a.StatusAgendamentoID = sa.StatusAgendamentoID
ORDER BY a.DataAgendamento DESC, a.AgendamentoID DESC;

-- SELECT de funcionários, tipo e equipe
SELECT
    f.FuncionarioID,
    f.Nome,
    f.Email,
    tf.NomeTipo AS TipoFuncionario,
    ISNULL(e.NomeEquipe, 'Reserva / Sem Equipe') AS NomeEquipe
FROM Funcionario f
INNER JOIN TipoFuncionario tf ON f.TipoFuncionarioID = tf.TipoFuncionarioID
LEFT JOIN Equipe e ON f.EquipeID = e.EquipeID
ORDER BY CASE WHEN f.EquipeID IS NULL THEN 1 ELSE 0 END, f.EquipeID, f.FuncionarioID;