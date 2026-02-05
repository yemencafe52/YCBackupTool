namespace YCBackupTool
{
    using System;
    using System.IO;

    class Config
    {
        internal static string dbPath;
        public static string DbErrorPath = System.IO.Directory.GetCurrentDirectory() + "\\DbError";
        public static string GetLogPath = System.IO.Directory.GetCurrentDirectory() + "\\Log";
        public static string dirPath = Path.GetPathRoot(Environment.SystemDirectory) + "\\YDB";
        private static string connectionString = YcDbConfg.BuildConnectionString();
        public static string ConnectionString => connectionString;
    }
}
