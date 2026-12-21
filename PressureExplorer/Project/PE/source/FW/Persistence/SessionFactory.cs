using System;
using System.Globalization;
using System.Data.Common;
using System.Threading;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.Services;
using NHibernate.Cfg;
using NHibernate;


namespace RWeb6.FW.Persistence
{
    /// <summary>
    /// Manage NHibernate session used by whole application, implements Singleton pattern
    /// <remarks>
    /// 8 Dec 2005 : Originally created by DI
    /// </remarks>
    /// </summary>
    public class SessionFactory
    {
        /*#region Logging
        private static ILog logger = LogManager.GetLogger(typeof(SessionFactory));
        #endregion*/

        #region Private members

        private Configuration configuration;
        private ISessionFactory sessionFactory;
        private static SessionFactory instance;
        private Boolean initialized;
        private string connectionString;
        private string database;
        private string server;
        private DatabaseType databaseDialect;

        #endregion

        #region Constructor

        /// <summary>
        /// Constructor to this class is private so that only one instance is created.
        /// </summary>
        private SessionFactory()
        {
            //YFC 20260518 === Jika di panggil di RWEB passing database dari RWEB
            if (RWeb.Infrastructure.Interface.CommandLineParser.ConnectionStringRWEB5 != null)
                connectionString = RWeb.Infrastructure.Interface.CommandLineParser.ConnectionStringRWEB5;
            else
                connectionString = getConnectionString();
            //connectionString = getConnectionString();
            decodeConnectionString();
        }

        #endregion

        #region Accessor

        public Configuration Configuration
        {
            get
            {
                if (!initialized)
                {
                    Initialize();
                    initialized = true;
                }
                return configuration;
            }
        }

        public string ConnectionString
        {
            get
            {
                return connectionString;
            }
            set { connectionString = value; }   //TODO:wahyu, uncommented to allow open Access database
        }

        public DatabaseType DatabaseDialect
        {
            get { return databaseDialect; }
        }
        public string Database
        {
            get { return database; }
        }

        public string Server
        {
            get { return server; }
        }
        #endregion

        #region Public methods

        /// <summary>
        /// Create one instance of this object 
        /// </summary>
        /// <returns>An instance of SessionFactory</returns>
        public static SessionFactory Instance()
        {
            if (instance == null)
            {
                instance = new SessionFactory();
            }
            return instance;
        }

        /// <summary>
        /// Get new NHibernate session
        /// </summary>
        /// <returns>NHibernate session</returns>
        public ISession GetSession()
        {
            if (!initialized)
            {
                Initialize();
                initialized = true;
            }
            //session = sessionFactory.OpenSession();
            //return session;
            return sessionFactory.OpenSession();
        }

        /// <summary>
        /// Create database connection and open a ISession on it, specifying an interceptor
        /// </summary>
        /// <param name="interceptor"></param>
        /// <returns></returns>
        public ISession GetSession(IInterceptor interceptor)
        {
            if (!initialized)
            {
                Initialize();
                initialized = true;
            }
            return sessionFactory.OpenSession(interceptor);
        }
   
        #endregion

        #region Private methods

        /// <summary>
        /// NHibernate configuration initialization
        /// </summary>
        private void Initialize()
        {
            configuration = new Configuration();
            configuration.SetProperty("hibernate.connection.connection_string", connectionString);

            setNhibernateDialect();

            WorkItem workItem = SessionManager.GetInstance().WorkItem;
            IModuleLoaderService objModuleLoaderService = workItem.Services.Get<IModuleLoaderService>();
            foreach (LoadedModuleInfo loaded in objModuleLoaderService.LoadedModules)
            {
                configuration.AddAssembly(loaded.Assembly, true);
            }

            sessionFactory = configuration.BuildSessionFactory();
        }

        /// <summary>
        /// Get connection string from available connection string provider.
        /// </summary>
        /// <returns></returns>
        private string getConnectionString()
        {
            IConnectionStringProvider csp = ConnectionStringProviderFactory.GetConnectionStringProvider();
            return csp.ConnectionString;
        }

        /// <summary>
        /// Get server and database portion from connection string.
        /// </summary>
        private void decodeConnectionString()
        {
            // Use connection string parser to get server name and database
            DbConnectionStringBuilder csb = new DbConnectionStringBuilder();
            csb.ConnectionString = connectionString;
            object serverName, databaseName;

            //SQL
            if (csb.TryGetValue("Server", out serverName))
            {
                server = serverName.ToString();
                

                if (csb.TryGetValue("Initial Catalog", out databaseName))
                {
                    database = databaseName.ToString();
                }
            }
            else
            {
                //Access
                if (csb.TryGetValue("Data Source", out databaseName))
                {
                    database = databaseName.ToString();
                }
            }
        }

        private void setNhibernateDialect()
        {
            string strDialect;

            //Set appropiate dialect base on the Database Type.
            if (!String.IsNullOrEmpty(Server))
            {
                //SQL2000 DB
                strDialect = "NHibernate.Dialect.MsSql2000Dialect";
                databaseDialect = DatabaseType.MsSql2000;
            }
            else
            {
                CultureInfo currentCultureInfo = Thread.CurrentThread.CurrentCulture;
                CultureInfo newCultureInfo = (CultureInfo)currentCultureInfo.Clone();

                String[] usAbbreviatedMonthNames = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec", "" };
                newCultureInfo.DateTimeFormat.AbbreviatedMonthNames = usAbbreviatedMonthNames;

                Thread.CurrentThread.CurrentCulture = newCultureInfo;

                //Access DB
                strDialect = "NHibernate.JetDriver.JetDialect, NHibernate.JetDriver";
                databaseDialect = DatabaseType.MsAccess;
            }

            configuration.SetProperty("hibernate.dialect", strDialect);
        }



        #endregion
    }
}
