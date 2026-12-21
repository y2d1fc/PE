using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using Microsoft.Samples.AppUpdater;
using System.Windows.Forms;
using System.Reflection;

namespace RWeb.AppStart
{
    public class DatabaseUpgrade
    {

        public static void Run()
        {
            string connStr = getConnectionStr();
            if (connStr == null)
                return;

            AppStartConfig conf = Microsoft.Samples.AppUpdater.AppStart.LoadConfig();
            string upgradeScriptFileName = string.Format("Upgrade_To_{0}.sql", conf.AppFolderName.Replace('.', '_'));
            string upgradeScriptPath = Path.Combine(conf.AppPath, upgradeScriptFileName);

            if (!File.Exists(upgradeScriptPath))
                return;
            ExecuteSqlServerScript(upgradeScriptPath, connStr);

            MessageBox.Show(string.Format("Database Upgraded to version:{0}", conf.AppFolderName), "Upgrade Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            tryDelTemporarySqlStrFile();
        }

        private static string getConnectionStr()
        {
            string filePath = connStrTemporaryStorage();
            if (!File.Exists(filePath))
                return null;
            FileStream fs = new FileStream(filePath, FileMode.Open);

            byte[] salt = Encoding.Default.GetBytes("RWeb_ConnectionString");
            string password = "1234567890";
            Rfc2898DeriveBytes key = new Rfc2898DeriveBytes(password, salt);

            RijndaelManaged algorithm = new RijndaelManaged();
            algorithm.Key = key.GetBytes(algorithm.KeySize / 8);
            algorithm.IV = key.GetBytes(algorithm.BlockSize / 8);

            CryptoStream cs = new CryptoStream(fs, algorithm.CreateDecryptor(), CryptoStreamMode.Read);
            StreamReader sr = new StreamReader(cs);
            string conn = sr.ReadToEnd();
            sr.Close();
            cs.Close();

            return conn;
        }

        private static void tryDelTemporarySqlStrFile()
        {
             string filePath = connStrTemporaryStorage();
             if (File.Exists(filePath))
                 File.Delete(filePath);
        }

        private static string connStrTemporaryStorage()
        {
            string startupPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            string filePath = Path.Combine(startupPath,  @"\ConnStr.dat");
            return filePath;
        }

        public static void ExecuteSqlServerScript(string sScriptFile, string connectionString)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            ExecuteSqlServerScript(sScriptFile, conn);
        }

        public static void ExecuteSqlServerScript(string sScriptFile, SqlConnection connection)
        {
            connection.Open();
            string sScript = null;
            try
            {
                using (System.IO.StreamReader file = new System.IO.StreamReader(sScriptFile))
                {
                    sScript = file.ReadToEnd() + "\r\n";
                    file.Close();
                }
            }
            catch (System.IO.FileNotFoundException)
            {
                return;
            }
            catch (Exception x)
            {
                throw new Exception("Failed to read " + sScriptFile, x);
            }

            string[] statements = System.Text.RegularExpressions.Regex.Split(sScript, "\\sGO\\s", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            using (SqlConnection conn = connection)
            {
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    foreach (string sql0 in statements)
                    {
                        string sql = sql0.Trim();

                        try
                        {
                            if (sql.ToLower().IndexOf("setuser") >= 0)
                                continue;

                            if (sql.Length > 0)
                            {
                                using (SqlCommand cmd = new SqlCommand())
                                {
                                    cmd.Transaction = trans;
                                    cmd.Connection = conn;
                                    cmd.CommandType = CommandType.Text;
                                    cmd.CommandText = sql.Trim();
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                        catch (Exception x)
                        {
                            trans.Rollback();
                            throw new Exception(String.Format("FILE:\n{0}\n\nERROR:\n{2}\n\nSTATEMENT:\n{1}", sScriptFile, sql, x.Message));
                        }
                    }
                    trans.Commit();
                }
            }

            connection.Close();
        }
    }
}
