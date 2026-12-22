using HS_ParkControl.Models;
using Microsoft.Data.Sqlite;

namespace HS_ParkControl.Data;

public class BancoGaragem
{
    private readonly string _connectionString;
    public string CaminhoArquivo { get; }

    public BancoGaragem(string caminhoArquivoDb)
    {
        CaminhoArquivo = caminhoArquivoDb;

        var pasta = Path.GetDirectoryName(caminhoArquivoDb);
        if (!string.IsNullOrEmpty(pasta))
            Directory.CreateDirectory(pasta);

        _connectionString = $"Data Source={caminhoArquivoDb}";
        InicializarTabelas();
    }

    private void InicializarTabelas()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Configuracao (
                Id INTEGER PRIMARY KEY CHECK (Id = 1),
                NomeGaragem TEXT NOT NULL,
                TotalVagas INTEGER NOT NULL,
                PrimeiraHoraCarro REAL NOT NULL,
                HoraAdicional REAL NOT NULL,
                ToleranciaMinutos INTEGER NOT NULL,
                FatorMotoPercentual REAL NOT NULL,
                FatorCaminhonetePercentual REAL NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Registros (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Placa TEXT NOT NULL,
                Modelo TEXT NOT NULL,
                Tipo INTEGER NOT NULL,
                Vaga TEXT NOT NULL,
                HoraEntrada TEXT NOT NULL,
                HoraSaida TEXT NULL,
                FormaPagamento TEXT NULL,
                ValorPago REAL NOT NULL,
                Observacao TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Mensalistas (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nome TEXT NOT NULL,
                Telefone TEXT NOT NULL,
                Placa TEXT NOT NULL UNIQUE COLLATE NOCASE,
                Vaga TEXT NOT NULL DEFAULT '',
                Modelo TEXT NOT NULL,
                Tipo INTEGER NOT NULL,
                ValorMensal REAL NOT NULL,
                DataVencimento TEXT NOT NULL,
                Ativo INTEGER NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();

        GarantirColunaVagaMensalistas(conn);

        using var check = conn.CreateCommand();
        check.CommandText = "SELECT COUNT(1) FROM Configuracao WHERE Id = 1;";
        if (Convert.ToInt64(check.ExecuteScalar()) == 0)
            SalvarConfiguracao(new ConfiguracaoGaragem());
    }

    private static void GarantirColunaVagaMensalistas(SqliteConnection conn)
    {
        using var check = conn.CreateCommand();
        check.CommandText = "PRAGMA table_info(Mensalistas);";
        using var reader = check.ExecuteReader();
        while (reader.Read())
        {
            if (reader.GetString(1).Equals("Vaga", StringComparison.OrdinalIgnoreCase))
                return;
        }
        reader.Close();

        using var alter = conn.CreateCommand();
        alter.CommandText = "ALTER TABLE Mensalistas ADD COLUMN Vaga TEXT NOT NULL DEFAULT '';";
        alter.ExecuteNonQuery();
    }

    public ConfiguracaoGaragem CarregarConfiguracao()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT NomeGaragem, TotalVagas, PrimeiraHoraCarro, HoraAdicional, ToleranciaMinutos, FatorMotoPercentual, FatorCaminhonetePercentual FROM Configuracao WHERE Id = 1;";
        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
            return new ConfiguracaoGaragem();

        return new ConfiguracaoGaragem
        {
            NomeGaragem = reader.GetString(0),
            TotalVagas = reader.GetInt32(1),
            PrimeiraHoraCarro = Convert.ToDecimal(reader.GetDouble(2)),
            HoraAdicional = Convert.ToDecimal(reader.GetDouble(3)),
            ToleranciaMinutos = reader.GetInt32(4),
            FatorMotoPercentual = Convert.ToDecimal(reader.GetDouble(5)),
            FatorCaminhonetePercentual = Convert.ToDecimal(reader.GetDouble(6))
        };
    }

    public void SalvarConfiguracao(ConfiguracaoGaragem config)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Configuracao (Id, NomeGaragem, TotalVagas, PrimeiraHoraCarro, HoraAdicional, ToleranciaMinutos, FatorMotoPercentual, FatorCaminhonetePercentual)
            VALUES (1, $nome, $vagas, $primeira, $adicional, $tolerancia, $moto, $caminhonete)
            ON CONFLICT(Id) DO UPDATE SET
                NomeGaragem = excluded.NomeGaragem,
                TotalVagas = excluded.TotalVagas,
                PrimeiraHoraCarro = excluded.PrimeiraHoraCarro,
                HoraAdicional = excluded.HoraAdicional,
                ToleranciaMinutos = excluded.ToleranciaMinutos,
                FatorMotoPercentual = excluded.FatorMotoPercentual,
                FatorCaminhonetePercentual = excluded.FatorCaminhonetePercentual;
            """;
        cmd.Parameters.AddWithValue("$nome", config.NomeGaragem);
        cmd.Parameters.AddWithValue("$vagas", config.TotalVagas);
        cmd.Parameters.AddWithValue("$primeira", Convert.ToDouble(config.PrimeiraHoraCarro));
        cmd.Parameters.AddWithValue("$adicional", Convert.ToDouble(config.HoraAdicional));
        cmd.Parameters.AddWithValue("$tolerancia", config.ToleranciaMinutos);
        cmd.Parameters.AddWithValue("$moto", Convert.ToDouble(config.FatorMotoPercentual));
        cmd.Parameters.AddWithValue("$caminhonete", Convert.ToDouble(config.FatorCaminhonetePercentual));
        cmd.ExecuteNonQuery();
    }

    public List<RegistroEstacionamento> ListarRegistros()
    {
        var lista = new List<RegistroEstacionamento>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Placa, Modelo, Tipo, Vaga, HoraEntrada, HoraSaida, FormaPagamento, ValorPago, Observacao FROM Registros ORDER BY Id DESC;";
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new RegistroEstacionamento
            {
                Id = reader.GetInt32(0),
                Placa = reader.GetString(1),
                Modelo = reader.GetString(2),
                Tipo = (TipoVeiculo)reader.GetInt32(3),
                Vaga = reader.GetString(4),
                HoraEntrada = DateTime.Parse(reader.GetString(5)),
                HoraSaida = reader.IsDBNull(6) ? null : DateTime.Parse(reader.GetString(6)),
                FormaPagamento = reader.IsDBNull(7) ? null : reader.GetString(7),
                ValorPago = Convert.ToDecimal(reader.GetDouble(8)),
                Observacao = reader.GetString(9)
            });
        }

        return lista;
    }

    public int InserirRegistro(RegistroEstacionamento reg)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Registros (Placa, Modelo, Tipo, Vaga, HoraEntrada, HoraSaida, FormaPagamento, ValorPago, Observacao)
            VALUES ($placa, $modelo, $tipo, $vaga, $entrada, $saida, $pagamento, $valor, $obs);
            SELECT last_insert_rowid();
            """;
        cmd.Parameters.AddWithValue("$placa", reg.Placa);
        cmd.Parameters.AddWithValue("$modelo", reg.Modelo);
        cmd.Parameters.AddWithValue("$tipo", (int)reg.Tipo);
        cmd.Parameters.AddWithValue("$vaga", reg.Vaga);
        cmd.Parameters.AddWithValue("$entrada", reg.HoraEntrada.ToString("O"));
        cmd.Parameters.AddWithValue("$saida", (object?)reg.HoraSaida?.ToString("O") ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$pagamento", (object?)reg.FormaPagamento ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$valor", Convert.ToDouble(reg.ValorPago));
        cmd.Parameters.AddWithValue("$obs", reg.Observacao);

        reg.Id = Convert.ToInt32(cmd.ExecuteScalar());
        return reg.Id;
    }

    public void FinalizarSaida(RegistroEstacionamento reg)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            UPDATE Registros
            SET HoraSaida = $saida,
                FormaPagamento = $pagamento,
                ValorPago = $valor
            WHERE Id = $id;
            """;
        cmd.Parameters.AddWithValue("$saida", reg.HoraSaida?.ToString("O") ?? DateTime.Now.ToString("O"));
        cmd.Parameters.AddWithValue("$pagamento", reg.FormaPagamento ?? "Pix");
        cmd.Parameters.AddWithValue("$valor", Convert.ToDouble(reg.ValorPago));
        cmd.Parameters.AddWithValue("$id", reg.Id);
        cmd.ExecuteNonQuery();
    }

    public List<Mensalista> ListarMensalistas()
    {
        var lista = new List<Mensalista>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Nome, Telefone, Placa, Vaga, Modelo, Tipo, ValorMensal, DataVencimento, Ativo FROM Mensalistas ORDER BY Nome ASC;";
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Mensalista
            {
                Id = reader.GetInt32(0),
                Nome = reader.GetString(1),
                Telefone = reader.GetString(2),
                Placa = reader.GetString(3),
                Vaga = reader.GetString(4),
                Modelo = reader.GetString(5),
                Tipo = (TipoVeiculo)reader.GetInt32(6),
                ValorMensal = Convert.ToDecimal(reader.GetDouble(7)),
                DataVencimento = DateTime.Parse(reader.GetString(8)),
                Ativo = reader.GetInt32(9) == 1
            });
        }

        return lista;
    }

    public (bool Sucesso, string Mensagem) InserirMensalista(Mensalista m)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using (var check = conn.CreateCommand())
        {
            check.CommandText = "SELECT COUNT(1) FROM Mensalistas WHERE Placa = $placa;";
            check.Parameters.AddWithValue("$placa", m.Placa);
            if (Convert.ToInt64(check.ExecuteScalar()) > 0)
                return (false, $"Já existe um mensalista cadastrado com a placa {m.Placa}.");
        }

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Mensalistas (Nome, Telefone, Placa, Vaga, Modelo, Tipo, ValorMensal, DataVencimento, Ativo)
            VALUES ($nome, $tel, $placa, $vaga, $modelo, $tipo, $valor, $venc, $ativo);
            SELECT last_insert_rowid();
            """;
        cmd.Parameters.AddWithValue("$nome", m.Nome);
        cmd.Parameters.AddWithValue("$tel", m.Telefone);
        cmd.Parameters.AddWithValue("$placa", m.Placa);
        cmd.Parameters.AddWithValue("$vaga", m.Vaga);
        cmd.Parameters.AddWithValue("$modelo", m.Modelo);
        cmd.Parameters.AddWithValue("$tipo", (int)m.Tipo);
        cmd.Parameters.AddWithValue("$valor", Convert.ToDouble(m.ValorMensal));
        cmd.Parameters.AddWithValue("$venc", m.DataVencimento.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("$ativo", m.Ativo ? 1 : 0);

        m.Id = Convert.ToInt32(cmd.ExecuteScalar());
        return (true, "Mensalista cadastrado com sucesso!");
    }

    public (bool Sucesso, string Mensagem) AtualizarMensalista(Mensalista m)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using (var check = conn.CreateCommand())
        {
            check.CommandText = "SELECT COUNT(1) FROM Mensalistas WHERE Placa = $placa AND Id <> $id;";
            check.Parameters.AddWithValue("$placa", m.Placa);
            check.Parameters.AddWithValue("$id", m.Id);
            if (Convert.ToInt64(check.ExecuteScalar()) > 0)
                return (false, $"Já existe outro mensalista cadastrado com a placa {m.Placa}.");
        }

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            UPDATE Mensalistas
            SET Nome = $nome,
                Telefone = $tel,
                Placa = $placa,
                Vaga = $vaga,
                Modelo = $modelo,
                Tipo = $tipo,
                ValorMensal = $valor,
                DataVencimento = $venc,
                Ativo = $ativo
            WHERE Id = $id;
            """;
        cmd.Parameters.AddWithValue("$nome", m.Nome);
        cmd.Parameters.AddWithValue("$tel", m.Telefone);
        cmd.Parameters.AddWithValue("$placa", m.Placa);
        cmd.Parameters.AddWithValue("$vaga", m.Vaga);
        cmd.Parameters.AddWithValue("$modelo", m.Modelo);
        cmd.Parameters.AddWithValue("$tipo", (int)m.Tipo);
        cmd.Parameters.AddWithValue("$valor", Convert.ToDouble(m.ValorMensal));
        cmd.Parameters.AddWithValue("$venc", m.DataVencimento.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("$ativo", m.Ativo ? 1 : 0);
        cmd.Parameters.AddWithValue("$id", m.Id);
        cmd.ExecuteNonQuery();

        return (true, "Mensalista atualizado com sucesso!");
    }

    public void AtualizarVencimentoMensalista(int id, DateTime novaDataVencimento)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Mensalistas SET DataVencimento = $venc, Ativo = 1 WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$venc", novaDataVencimento.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public void RemoverMensalista(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Mensalistas WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public void FazerBackup(string caminhoDestino)
    {
        using var origem = new SqliteConnection(_connectionString);
        origem.Open();

        using var destino = new SqliteConnection($"Data Source={caminhoDestino}");
        destino.Open();

        origem.BackupDatabase(destino);
    }

    public (bool Sucesso, string Mensagem) RestaurarBackup(string caminhoOrigem)
    {
        if (!File.Exists(caminhoOrigem))
            return (false, "Arquivo de backup não encontrado.");

        try
        {
            // Valida se o arquivo é um banco SQLite do HS ParkControl
            using (var teste = new SqliteConnection($"Data Source={caminhoOrigem};Mode=ReadOnly"))
            {
                teste.Open();
                using var cmd = teste.CreateCommand();
                cmd.CommandText = """
                    SELECT COUNT(1) FROM sqlite_master
                    WHERE type = 'table' AND name IN ('Configuracao', 'Registros', 'Mensalistas');
                    """;
                if (Convert.ToInt64(cmd.ExecuteScalar()) < 3)
                    return (false, "O arquivo selecionado não parece ser um backup válido do HS ParkControl.");
            }

            SqliteConnection.ClearAllPools();
            File.Copy(caminhoOrigem, CaminhoArquivo, overwrite: true);
            InicializarTabelas();

            return (true, "Backup restaurado com sucesso!");
        }
        catch (Exception ex)
        {
            return (false, $"Erro ao restaurar backup: {ex.Message}");
        }
    }
}