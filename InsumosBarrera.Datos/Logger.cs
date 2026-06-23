namespace InsumosBarrera.Datos
{
    public static class Logger
    {
        private static readonly string RutaLog = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "InsumosBarrera", "error.log");

        static Logger()
        {
            var dir = Path.GetDirectoryName(RutaLog);
            if (dir != null && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }

        public static void Error(string contexto, Exception ex)
        {
            try
            {
                var linea = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {contexto}: {ex.Message}{Environment.NewLine}{ex.StackTrace}{Environment.NewLine}";
                File.AppendAllText(RutaLog, linea);
            }
            catch
            {
                // Silencioso — no queremos que un fallo de logging rompa la app
            }
        }

        public static void Info(string mensaje)
        {
            try
            {
                var linea = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] INFO: {mensaje}{Environment.NewLine}";
                File.AppendAllText(RutaLog, linea);
            }
            catch { }
        }
    }
}
