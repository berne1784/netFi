using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosEmpElecAzogues.AnulacionCierreCaja
{
    public partial class CashPointClosingDocumentERPCancelNotification_OutService : System.Web.Services.Protocols.SoapHttpClientProtocol
    {
        protected NetworkCredential credentials;
        protected string guid;

        public CashPointClosingDocumentERPCancelNotification_OutService(string username, string password) : this()
        {
            credentials = new NetworkCredential(username, password);
        }
        public CashPointClosingDocumentERPCancelNotification_OutService(string username, string password, string guid) : this()
        {
            credentials = new NetworkCredential(username, password);
            this.guid = guid;
        }

        protected override WebRequest GetWebRequest(Uri uri)
        {
            HttpWebRequest request = (HttpWebRequest)base.GetWebRequest(uri);

            request.Headers.Add("X-Global-Transaction-ID", guid);

            if (this.PreAuthenticate)
            {
                string svcCredentials = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(
                    credentials.UserName + ":" + credentials.Password));
                request.Headers.Add("Authorization", "Basic " + svcCredentials);
            }
            return request;
        }
    }
}
