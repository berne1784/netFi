using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosSqlServer
{
    public class clsSqlServerVarSession
    {
        string user, password, server, nameBase;

        public clsSqlServerVarSession(string userServ, string passwordServ, string serverServ, string baseServ)
        {
            user = userServ;
            password = passwordServ;
            server = serverServ;
            nameBase = baseServ;
        }
        public clsSqlServerVarSession()
        { }

        public string serverSql
        {
            get { return server; }
            set { server = value; }
        }

        public string passwordSql
        {
            get { return password; }
            set { password = value; }
        }

        public string userSql
        {
            get { return user; }
            set { user = value; }
        }

        public string baseSql
        {
            get { return nameBase; }
            set { nameBase = value; }
        }
    }
}
