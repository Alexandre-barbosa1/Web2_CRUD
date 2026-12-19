namespace Web2_CRUD.Infrastructure;

public static class ConnectionStringFactory {
    public static string Build()
    {
        var explicitConnStr = Environment.GetEnvironmentVariable("CRUD_CONNECTION_STRING");
        if (explicitConnStr != null) return explicitConnStr;

        LoadDotEnvIfPresent();

        var user = Environment.GetEnvironmentVariable("POSTGRES_USER");
        var password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");
        var db = Environment.GetEnvironmentVariable("POSTGRES_DB");
        var port = Environment.GetEnvironmentVariable("POSTGRES_PORT") ?? "5432";

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(db))
        {
            throw new InvalidOperationException(
                "Variáveis de banco não configuradas. Copie .env.example para .env e preencha, " +
                "ou defina CRUD_CONNECTION_STRING no ambiente.");
        }

        return $"Host=localhost;Port={port};Database={db};Username={user};Password={password}";
    }

    private static void LoadDotEnvIfPresent()
    {
        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (dir != null)
        {
            var path = Path.Combine(dir.FullName, ".env");
            if (File.Exists(path))
            {
                foreach (var line in File.ReadAllLines(path))
                {
                    var trimmed = line.Trim();
                    if (trimmed.Length == 0 || trimmed.StartsWith('#')) continue;

                    var idx = trimmed.IndexOf('=');
                    if (idx <= 0) continue;

                    var key = trimmed[..idx].Trim();
                    var value = trimmed[(idx + 1)..].Trim();
                    if (Environment.GetEnvironmentVariable(key) == null)
                        Environment.SetEnvironmentVariable(key, value);
                }
                return;
            }
            dir = dir.Parent;
        }
    }
}
