using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using RWeb6.FW.Persistence;
using RWeb.Infrastructure.Security.Authentication.Interface.Services;
using RWeb.Infrastructure.Security.Authentication.Interface;
using PDSISecurity3;    //ARS-20120214
using System.Data.SqlClient;    //ARS-20120214
using System.Data;  //ARS-20120214
using log4net;  //ARS-20120214
using NHibernate.Cfg;
using NHibernate;


using RWeb6.UI.Windows.Base;    //ARS-20120220

//ARS-20120519 ex ARS-20120430
namespace RWeb.Infrastructure.Security.RWeb6Security
{
    /// <summary>
    /// Represents RWeb 5.11.X authentication scheme.
    /// </summary>
    public class RWeb5Authenticator : IAuthenticator
    {
        #region Logging

        private static ILog logger = LogManager.GetLogger(typeof(RWeb5Authenticator));

        #endregion

        private string _sessionKey;

        #region IAuthenticator Members

        public void Authenticate(string sessionKey)
        {
            this._sessionKey = sessionKey;
            
            //ARS-20120214 -- remarked, now we use rweb5 login scheme
            //loginWithPESecurity();
            //end of ARS-20120214 -- remarked, now we use rweb5 login scheme
            loginWithRWebSecurity();
        }

        internal void Authenticate(string userName, string password)
        {
            RWeb5SecurityFacade securityFacade = new RWeb5SecurityFacade();

            // Try retrieve user by this name
            RWeb5User user = securityFacade.GetUser(this._sessionKey, userName);

            if (user == null)
            {
                throw new InvalidCredentialException();
            }

            // Validate password
            if (password != user.Password)
            {
                throw new InvalidCredentialException();
            }

            if (!user.IsCheckSumValid())
            {
                throw new CorruptedCredentialException();
            }

            user.Permissions = securityFacade.GetUserPermissions(_sessionKey, user);

            Principal.CurrentPrincipal = new RWeb5Principal(user);
        
        }

        private void loginWithPESecurity()
        {
            LoginForm login = new LoginForm(this);

            //ARS-Task99-2
            //set the login dialog in front of all form and show it in taskbar
            login.ShowInTaskbar = true;
            login.TopMost = true;

            //end or ARS-Task99-2
            login.ShowDialog();

        }

        //ARS-20120328
        internal string getRWeb5SqlConnectionstring(string cs)
        {
            if (cs.ToUpper().IndexOf(("Initial Catalog").ToUpper()) > 0)
            {
                //SQL Server. Add provider and other connection string properties
                //cs += ";Provider=SQLOLEDB";
                cs += ";Data Provider=SQLOLEDB;Provider=MSDataShape.1;";

            }
            else
            {
                //Microsoft Access
                //no need connection string manipulation for MSACCESS
            }

            return cs;
        }


        //ARS-20120214
        private void loginWithRWebSecurity()
        {
            ////ARS-20120220
            //SplashScreen ss = SplashScreen.GetCurrent();
            SplashScreen ss = null;

            clsLogin currentUser = null;
            bool isConnectionSet = false;       //ARS-20120328
            bool isParamRWEB5 = false; //YFC20260212 =Buat flag untuk mengetahui ada passingan dari rweb5

            //string connectionString;
            //string cs;  //rweb5 connectionstring

            //ARS-20120310 get connection string from RWeb5ConnectionStringProvider
            RWeb5ConnectionStringProvider csp = new RWeb5ConnectionStringProvider();
            string connectionString = csp.ConnectionString;
            string cs = getRWeb5SqlConnectionstring(connectionString);  //rweb5 connectionstring

            ////ARS-20120328 - get PE connectionstring and rweb5 connectionstring
            //string connectionString = csp.ConnectionString;
            //string cs = getRWeb5SqlConnectionstring(connectionString);  //rweb5 connectionstring

            //YFC202612 - Get Parameter form RWEB5
            //string[] param = Infrastructure.Interface.CommandLineParser.GetParameterRWEB5;
            //System.Windows.Forms.MessageBox.Show(Infrastructure.Interface.CommandLineParser.GetParameterRWEB5);
            
            //string[] sParamRWEB5 = "";
            //sParamRWEB5 = "Server=PEDEV-XP\\SQL2005;initial catalog=RWEB_Cloud_Test;User ID=sa;Password=P@ssw0rd \n Operations \n Ops";
            //string[] param = sParamRWEB5.Split('\n');

            //string sParamRWEB5 = "";
            //sParamRWEB5 = "IDAY-FC\\SQLEXPRESS RWEB_CLOUD_NEW sa P@ssw0rd Operations Ops";
            //string[] param = sParamRWEB5.Split(' ');

           

            clsSecurityFacade objFacade = new clsSecurityFacade();
            objFacade.Init(cs, "", "");

            try
            {
                //if (param.Length == 7)
                if (RWeb.Infrastructure.Interface.CommandLineParser.ConnectionStringRWEB5 != null)
                {
                    RWeb5SecurityFacade securityFacade = new RWeb5SecurityFacade();
                    
                    RWeb5User user = securityFacade.GetUser(this._sessionKey, RWeb.Infrastructure.Interface.CommandLineParser.UserApps.ToString().Trim()); //    param[5].ToString().Trim());
                    this.Authenticate(user.UserName, user.Password); // RWeb.Infrastructure.Interface.CommandLineParser.PasswordApps.ToString().Trim()); // param[6].ToString().Trim());

                    isParamRWEB5 = true;
                }
                else
                {
                    //YFC2026 == Splash Show if not param passing din RWEB 5
                    SplashScreen.StartSplashScreen();
                    //YFC2026 == Splash Show if not param passing din RWEB 5
                    Thread.Sleep(2000);
                    //YFC2026 == Splash Show if not param passing din RWEB 5
                    ss = SplashScreen.GetCurrent();

                    if (ss != null)
                        ss.HideSplashScreen();

                    currentUser = objFacade.Login("");
                    isConnectionSet = true;

                    if (ss != null)
                        ss.ShowSplashScreen();
                }
                
            }
            catch (Exception ex)
            {
                
                string errMsg = ex.Message;
                System.Windows.Forms.MessageBox.Show(errMsg, "Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);

                logger.Error("Error in loginWithRWebSecurity", ex);

                if (ex.Source == "SecurityFacade")   //login cancelled by user
                     System.Environment.Exit(-1);

                //show connection setting dialog window
                isConnectionSet = Module.connectionStringNotSet();
                if (!isConnectionSet)
                    System.Environment.Exit(-1);
            }

            //YFC20260212 == Add flag passing param from rweb5
            if (!isParamRWEB5)
            {
                if (currentUser == null)
                {
                    try
                    {
                        objFacade.Init(cs, "", "");

                        if (ss != null)
                            ss.HideSplashScreen();

                        currentUser = objFacade.Login("");

                        if (ss != null)
                            ss.ShowSplashScreen();
                    }
                    catch (Exception ex)
                    {
                        string errMsg = ex.Message;


                        //login cancelled
                        System.Windows.Forms.MessageBox.Show(errMsg, "Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);

                        logger.Error("Error in loginWithRWebSecurity", ex);
                        System.Environment.Exit(-1);
                    }
                }

                if (currentUser != null)
                {
                    if (currentUser.LoginSucceeded)
                    {
                        RWeb5SecurityFacade securityFacade = new RWeb5SecurityFacade();
                        RWeb5User user = securityFacade.GetUser(this._sessionKey, currentUser.User);
                        this.Authenticate(user.UserName, user.Password);
                    }
                    else
                    {
                        System.Environment.Exit(-1);
                    }


                }
            }


            //if (updateDatabase(connectionString))
            //{
            //    //string msg = "Database has been upgraded, this application will be closed";
            //    //System.Windows.Forms.MessageBox.Show(msg, "Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
            //    //Environment.Exit(0);
            //}

            //ARS-20120220
            //reshowing splash screen, so user can see the application loading progress
            if (ss != null)
                ss.ShowSplashScreen();  //ARS-20120224


            //YFC20260301 Jika tidak ada parameter maka Check License PE
            if (!isParamRWEB5)
            {
                //ARS-20120823 ex ARS-20120430
                SplashScreen.SetSplashScreenState("Licensing module");
                Module.LoadLicensingModule();
            }
            

        }



        //ARS-20120214
        //note:
        //temporarily, the upgrade procedure was located here
        //TODO: move these procedure to other class
        private bool updateDatabase(string connectionString)
        {
            //string cs = RWeb5Setting.GetConnectionString();
            string sql = string.Empty;

            //WLPView_Attribute
            sql = getSqlScriptWLPView_Attribute();

            try
            {
                ExecuteSqlServerScript(sql, connectionString);
                return true;
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("already an object"))
                    return false;
                else
                {
                    //throw new Exception("Fail to update database", ex);
                    logger.Error("Fail to update database", ex);
                    return false;
                }
            }
        }

        private string getSqlScriptWLPView_Attribute()
        {
            //5.12.1 - create table WLPView_Attribute
            string sqlWLPView_Attribute = string.Empty;
            //sqlWLPView_Attribute += "SET ANSI_NULLS ON ";
            //sqlWLPView_Attribute += "GO ";
            //sqlWLPView_Attribute += "SET QUOTED_IDENTIFIER ON ";
            //sqlWLPView_Attribute += "GO ";
            //sqlWLPView_Attribute += "SET ANSI_PADDING ON ";
            //sqlWLPView_Attribute += "GO ";
            sqlWLPView_Attribute += "CREATE TABLE [dbo].[WLPView_Attribute]( ";
            sqlWLPView_Attribute += "	[PVAtAuto] [uniqueidentifier] NOT NULL CONSTRAINT [DF_WLPView_Attribute_PVAtAuto]  DEFAULT (newid()), ";
            sqlWLPView_Attribute += "	[PVAuto] [uniqueidentifier] NULL, ";
            sqlWLPView_Attribute += "	[Xml] [ntext] NULL, ";
            sqlWLPView_Attribute += " CONSTRAINT [PK_WLPView_Attribute] PRIMARY KEY CLUSTERED ";
            sqlWLPView_Attribute += "( [PVAtAuto] ASC ) ON [PRIMARY] ) ON [PRIMARY]; ";
            //sqlWLPView_Attribute += "GO ";
            //sqlWLPView_Attribute += "SET ANSI_PADDING OFF ";
            //sqlWLPView_Attribute += "GO ";
            sqlWLPView_Attribute += "ALTER TABLE [dbo].[WLPView_Attribute]  WITH NOCHECK ADD  CONSTRAINT [FK_WLPView_Attribute_WLPView] FOREIGN KEY([PVAuto]) ";
            sqlWLPView_Attribute += "REFERENCES [dbo].[WLPView] ([PVAuto]) ";
            sqlWLPView_Attribute += "NOT FOR REPLICATION; ";
            //sqlWLPView_Attribute += "GO ";
            sqlWLPView_Attribute += "ALTER TABLE [dbo].[WLPView_Attribute] CHECK CONSTRAINT [FK_WLPView_Attribute_WLPView]; ";

            return sqlWLPView_Attribute;
        }

        private void ExecuteSqlServerScript(string sqlScript, string connectionString)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            ExecuteSqlServerScript(sqlScript, conn);
        }

        private void ExecuteSqlServerScript(string sqlScript, SqlConnection connection)
        {
            connection.Open();

            using (SqlConnection conn = connection)
            {
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        if (sqlScript.Length > 0)
                        {
                            using (SqlCommand cmd = new SqlCommand())
                            {
                                cmd.Transaction = trans;
                                cmd.Connection = conn;
                                cmd.CommandType = CommandType.Text;
                                cmd.CommandText = sqlScript.Trim();
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    catch (Exception x)
                    {
                        trans.Rollback();
                        throw new Exception(x.Message);
                    }

                    trans.Commit();
                }
            }

            connection.Close();
        }

        #endregion
    }
}
