using System.Security.Cryptography;
using Microsoft.Data.Sqlite;

namespace HS_ParkControl.Data;

public record UsuarioAutenticado(int Id, string Login, string CaminhoBanco);

public class GerenciadorUsuarios
{
    private readonly string _pastaDados;
    private readonly string _caminhoUsuariosDb;

    public GerenciadorUsuarios()
    {
        _pastaDados = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "HS ParkControl");

        Directory.CreateDirectory(_pastaDados);
        _caminhoUsuariosDb = Path.Combine(_pastaDados, "usuarios.db");
        InicializarBancoCentral();
    }

    private string ConnectionString => $"Data Source={_caminhoUsuariosDb}";

    private void InicializarBancoCentral()
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Usuarios (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Login TEXT NOT NULL UNIQUE COLLATE NOCASE,
                SenhaHash TEXT NOT NULL,
                Salt TEXT NOT NULL,
                BancoArquivo TEXT NOT NULL,
                CriadoEm TEXT NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();
    }

    public bool ExisteAlgumUsuario()
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(1) FROM Usuarios;";
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }

    public (bool Sucesso, string Mensagem, UsuarioAutenticado? Usuario) Cadastrar(string login, string senha)
    {
        login = login.Trim();

        if (login.Length < 3)
            return (false, "O usuário precisa ter pelo menos 3 caracteres.", null);

        if (senha.Length < 4)
            return (false, "A senha precisa ter pelo menos 4 caracteres.", null);

        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();

        using (var check = conn.CreateCommand())
        {
            check.CommandText = "SELECT COUNT(1) FROM Usuarios WHERE Login = $login;";
            check.Parameters.AddWithValue("$login", login);
            if (Convert.ToInt64(check.ExecuteScalar()) > 0)
                return (false, "Esse usuário já está cadastrado.", null);
        }

        var (hash, salt) = GerarHash(senha);
        var arquivoBanco = $"garagem_{Guid.NewGuid():N}.db";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Usuarios (Login, SenhaHash, Salt, BancoArquivo, CriadoEm)
            VALUES ($login, $hash, $salt, $banco, $criadoEm);
            SELECT last_insert_rowid();
            """;
        cmd.Parameters.AddWithValue("$login", login);
        cmd.Parameters.AddWithValue("$hash", hash);
        cmd.Parameters.AddWithValue("$salt", salt);
        cmd.Parameters.AddWithValue("$banco", arquivoBanco);
        cmd.Parameters.AddWithValue("$criadoEm", DateTime.Now.ToString("O"));

        var id = Convert.ToInt32(cmd.ExecuteScalar());
        var caminhoBanco = Path.Combine(_pastaDados, arquivoBanco);

        // Já cria o banco exclusivo do novo usuário com as tabelas prontas
        _ = new BancoGaragem(caminhoBanco);

        return (true, "Conta criada com sucesso!", new UsuarioAutenticado(id, login, caminhoBanco));
    }

    public (bool Sucesso, string Mensagem, UsuarioAutenticado? Usuario) Autenticar(string login, string senha)
    {
        login = login.Trim();

        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(senha))
            return (false, "Preencha usuário e senha.", null);

        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT Id, Login, SenhaHash, Salt, BancoArquivo
            FROM Usuarios
            WHERE Login = $login
            LIMIT 1;
            """;
        cmd.Parameters.AddWithValue("$login", login);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return (false, "Usuário ou senha inválidos.", null);

        var id = reader.GetInt32(0);
        var loginDb = reader.GetString(1);
        var hashDb = reader.GetString(2);
        var saltDb = reader.GetString(3);
        var arquivoBanco = reader.GetString(4);

        if (!VerificarSenha(senha, hashDb, saltDb))
            return (false, "Usuário ou senha inválidos.", null);

        var caminhoBanco = Path.Combine(_pastaDados, arquivoBanco);
        return (true, "Login realizado!", new UsuarioAutenticado(id, loginDb, caminhoBanco));
    }

    private static (string Hash, string Salt) GerarHash(string senha)
    {
        var saltBytes = RandomNumberGenerator.GetBytes(16);
        var hashBytes = Rfc2898DeriveBytes.Pbkdf2(senha, saltBytes, 100_000, HashAlgorithmName.SHA256, 32);
        return (Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes));
    }

    private static bool VerificarSenha(string senha, string hashBase64, string saltBase64)
    {
        var saltBytes = Convert.FromBase64String(saltBase64);
        var hashEsperado = Convert.FromBase64String(hashBase64);
        var hashDigitado = Rfc2898DeriveBytes.Pbkdf2(senha, saltBytes, 100_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(hashEsperado, hashDigitado);
    }
}