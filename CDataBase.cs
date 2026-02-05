namespace YCBackupTool
{
    using System;
    using System.Data;
    using System.Data.SqlClient;
    using System.IO;
    using System.Threading;
    public class SqlServerDb
    {
        private readonly string connectionString;

        public SqlServerDb(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public void ClearALLPool()
        {
            SqlConnection.ClearAllPools();
        }

        public int ExecuteNoneQuery(string sql, int timeout = 0)
        {
            int res = 0;

            try
            {
                using (SqlConnection con = new SqlConnection(this.connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.CommandTimeout = timeout;
                        res = cmd.ExecuteNonQuery();
                    }

                }
            }
            catch (Exception e)
            {

                try
                {
                    if (!(System.IO.Directory.Exists(Config.DbErrorPath)))
                    {
                        System.IO.Directory.CreateDirectory(Config.DbErrorPath);
                    }

                    string errDetials = e.HResult + "\r\n" + e.Message;

                    string filePath = Config.DbErrorPath + $"\\DbErr@{DateTime.Now.ToString("yyyyMMddHHmmss_")}" + System.Environment.TickCount.ToString() + ".txt";
                    System.IO.File.AppendAllText(
                        filePath
                        ,
                        errDetials
                        ,
                        System.Text.Encoding.UTF8
                        );
                }
                catch { }

            }

            return res;
        }

        public int ExecuteQuery(string sql, ref DataTable dataTable, int timeout = 0)
        {
            int res = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(this.connectionString))
                {
                    using (SqlDataAdapter adp = new SqlDataAdapter(sql, conn))
                    {
                        adp.SelectCommand.CommandTimeout = timeout;
                        adp.Fill(dataTable);
                        res = dataTable.Rows.Count;
                    }
                }
            }
            catch (Exception e)
            {

                try
                {
                    if (!(System.IO.Directory.Exists(Config.DbErrorPath)))
                    {
                        System.IO.Directory.CreateDirectory(Config.DbErrorPath);
                    }

                    string errDetials = e.HResult + "\r\n" + e.Message;

                    string filePath = Config.DbErrorPath + $"\\DbErr@{DateTime.Now.ToString("yyyyMMddHHmmss_")}" + System.Environment.TickCount.ToString() + ".txt";
                    System.IO.File.AppendAllText(
                        filePath
                        ,
                        errDetials
                        ,
                        System.Text.Encoding.UTF8
                        );
                }
                catch { }

            }

            return res;
        }
    }

    class CDataBase
    {
        public bool OpenYear(int year, int unitNumber)
        {
            bool res = false;
            try
            {
                string cs = $"Data Source=(LocalDB)\\v11.0;Initial Catalog={year.ToString()}{unitNumber.ToString()};Persist Security Info=True;Connect Timeout=0";
                if (!(CUtilities.ChecDataBaseConnection(cs)))
                {

                    string srcPath = System.IO.Directory.GetCurrentDirectory() + "\\ydb.dll";
                    string dirPath = Path.GetPathRoot(Environment.SystemDirectory) + "\\YDB";

                    if (!(System.IO.Directory.Exists(dirPath)))
                    {
                        System.IO.Directory.CreateDirectory(dirPath);
                    }

                    int count = 0;
                    while ((res == false) && (count < 5))
                    {
                        cs = $"Data Source=(LocalDB)\\v11.0;Persist Security Info=True;Connect Timeout=0";
                        SqlServerDb SqlServerDb = new SqlServerDb(cs);
                        /********************************************/
                        SqlServerDb.ExecuteNoneQuery($"RESTORE DATABASE \"{year}{unitNumber}\" FROM DISK = '{srcPath}' WITH MOVE 'YDb1' TO '{dirPath}\\{year}{unitNumber}.mdf',MOVE 'YDb1_log' TO '{dirPath}\\{year}{unitNumber}_log.ldf'");
                        cs = $"Data Source=(LocalDB)\\v11.0;Initial Catalog={year}{unitNumber};Persist Security Info=True;Connect Timeout=0";
                        /********************************************************************************************************************/
                        Thread.Sleep(3000);
                        if (CUtilities.ChecDataBaseConnection(cs))
                        {
                            res = true;
                        }
                        count++;
                    }
                }

                if (res)
                {
                    LogManager.AddNewEvent(new Event($"تم فتح السنة المالية {year},للنشاط رقم {unitNumber}", DateTime.Now));
                }
                else
                {
                    LogManager.AddNewEvent(new Event($"تعذر فتح السنة المالية {year} ,للنشاط رقم {unitNumber}", DateTime.Now));
                }
            }

            catch { }
            return res;
        }
    }
}
