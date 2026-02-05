namespace YCBackupTool
{
    using System;
    using System.Data;
    using System.Data.SqlClient;
    using System.IO;
    using System.Threading;

    internal class CUtilities
    {
        public bool RestoreDatabase(string srcPath)
        {
            bool res = false;
            try
            {
                string dirPath = YcDbConfg.GetDbDir();
                string dirPath2 = YcDbConfg.GetDbDir() + "\\Backup\\YC@" + DateTime.Now.ToString("yyyyMMddHHmmss") + Environment.TickCount + ".bak";
                string tempName = DateTime.Now.ToString("yyyyMMddHHmmss") + Environment.TickCount.ToString();

                string cs = $"Data Source=(LocalDB)\\v11.0;Initial Catalog={YcDbConfg.GetDbName1()};Persist Security Info=True;Connect Timeout=0";

                if (!((CUtilities.ChecDataBaseConnection(cs))))
                {
                    LogManager.AddNewEvent(new Event($"تعذر الاتصال بقاعدة البيانات ", DateTime.Now));
                    return res;
                }

                if (!(System.IO.Directory.Exists(YcDbConfg.GetDbDir() + "\\Backup")))
                {
                    System.IO.Directory.CreateDirectory(YcDbConfg.GetDbDir() + "\\Backup");
                }


                while (!(Backup(dirPath2))) { Thread.Sleep(1000); }

                int count = 0;
                while ((res == false) && (count < 5))
                {
                    cs = $"Data Source=(LocalDB)\\v11.0;Persist Security Info=True;Connect Timeout=0";
                    SqlServerDb SqlServerDb = new SqlServerDb(cs);
                    /********************************************/
                    DropDataBase(YcDbConfg.GetDbName1());
                    /******************************/
                    Thread.Sleep(1000);
                    /*****************/
                    SqlServerDb.ExecuteNoneQuery($"RESTORE DATABASE \"{tempName}\" FROM DISK = '{srcPath}' WITH MOVE 'ycdb23' TO '{YcDbConfg.GetDbDir()}\\YCDB.mdf',MOVE 'ycdb23_log' TO '{YcDbConfg.GetDbDir()}\\YCDB_log.ldf'");
                    /******************************************************************************************************************************************************************************************************************/
                    Thread.Sleep(3000);
                    /******************/
                    cs = $"Data Source=(LocalDB)\\v11.0;Initial Catalog={tempName};Persist Security Info=True;Connect Timeout=0";
                    if (CUtilities.ChecDataBaseConnection(cs))
                    {
                        SqlServerDb.ClearALLPool();
                        SqlServerDb.ExecuteNoneQuery($"EXEC sp_detach_db '{tempName}';");
                        res = true;
                    }
                    count++;
                }

                if (res)
                {
                    LogManager.AddNewEvent(new Event($"تم استعادة النسخة الاحتياطية بنجاح", DateTime.Now));
                }
                else
                {
                    LogManager.AddNewEvent(new Event($"تعذر استعادة النسخة الاحتياطية .", DateTime.Now));
                }
            }

            catch { }
            return res;
        }

        static public bool CheckServer()
        {
            bool res = false;
            try
            {
                string constring = @"Data Source=(LocalDB)\v11.0;Connect Timeout=60";
                using (SqlConnection con = new SqlConnection(constring))
                {
                    con.Open();
                    con.Close();
                }
                res = true;

            }
            catch
            {
            }
            return res;
        }


        private bool DropDataBase(string dbName)
        {
            bool res = false;
            /***************/
            string dirPath = YcDbConfg.GetDbPath();
            /************************************************************************/
            while (!(res))
            {
                string cs = $"Data Source=(LocalDB)\\v11.0;Persist Security Info=True;Connect Timeout=30";
                SqlServerDb SqlServerDb = new SqlServerDb(cs);
                /*********************************************/
                SqlServerDb.ClearALLPool();
                /**************************/
                SqlServerDb.ExecuteNoneQuery($"ALTER DATABASE \"{dbName}\" SET SINGLE_USER WITH ROLLBACK IMMEDIATE;");
                /************************************************************************************************************/
                Thread.Sleep(1000);
                /*****************/
                SqlServerDb.ExecuteNoneQuery($"DROP DATABASE \"{dbName}\";");
                /**********************************************************************/
                Thread.Sleep(1000);
                /*****************/
                if (!(System.IO.File.Exists(dirPath + $"\\{dbName}.mdf")))
                {
                    res = true;
                }
            }

            return res;
        }

        public static bool Backup(string dstPath)
        {
            bool res = false;
            try
            {
                string path0 = Environment.GetFolderPath(Environment.SpecialFolder.Templates) + "\\YCBP";
                string path1 = Environment.GetFolderPath(Environment.SpecialFolder.Templates) + "\\YCBP";
                path0 = path0.Replace("\'", "\'\'");

                if (!Directory.Exists(path1))
                {
                    Directory.CreateDirectory(path1);
                }

                string dbName = "YB@" + DateTime.Now.ToString("yyyyMMddHHmmss") + Environment.TickCount;

                if (File.Exists(path1 + $"\\{dbName}.tmp"))
                {
                    File.Delete(path1 + $"\\{dbName}.tmp");
                }

                SqlServerDb db = new SqlServerDb(Config.ConnectionString);
                db.ExecuteNoneQuery($"backup database \"{YcDbConfg.GetDbName1()}\" to disk='" + path0 + $"\\{dbName}.tmp'");

                if (File.Exists(path1 + $"\\{dbName}.tmp"))
                {
                    File.Copy(path1 + $"\\{dbName}.tmp", dstPath, true);
                    File.Delete(path1 + $"\\{dbName}.tmp");
                    LogManager.AddNewEvent(new Event($"تم عمل نسخة قاعدة بيانات أحتياطية بنجاح ;مسار الحفظ='{dstPath}'", DateTime.Now));
                    res = true;
                }
            }
            catch
            {
                LogManager.AddNewEvent(new Event($"تعذر عمل نسخة قاعدة بيانات أحتياطية", DateTime.Now));
            }

            return res;
        }

        internal static bool ChecDataBaseConnection(string connectionString)
        {
            bool res = false;

            try
            {
                int count = 0;
                while ((res == false) && (count < 3))
                {
                    SqlServerDb SqlServerDb = new SqlServerDb(connectionString);
                    DataTable dt = new DataTable();
                    /******************************/
                    if (SqlServerDb.ExecuteQuery("select * from tblUsers", ref dt) > 0)
                    {
                        res = true;
                    }
                    count++;
                }
            }
            catch { }

            return res;
        }
    }
}
