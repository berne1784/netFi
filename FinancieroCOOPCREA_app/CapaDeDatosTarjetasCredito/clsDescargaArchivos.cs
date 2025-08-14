using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinSCP;

namespace CapaDeDatosTarjetasCredito
{
    public class clsDescargaArchivos
    {
        public void OpenSessionFTP(string sRutaTemp,string sRutaRes, string sHostName, int sPortNumber, string sUserName, string sPassword, string sSsHostKey,
                                    string sRemotePath, out string[] sOUTNombreArchivos,out string sMensajeError, out string sEtiqueta)
        {
            sEtiqueta = "";
            sMensajeError = "";
            sOUTNombreArchivos = null;
            try
            {
                if (Directory.Exists(sRutaTemp))
                {
                    Directory.Delete(sRutaTemp, true);
                }

                string rutaPrinTem = sRutaTemp;
                string rutaPrinRes = sRutaRes;

                Directory.CreateDirectory(rutaPrinTem);
                Directory.CreateDirectory(rutaPrinRes);

                SessionOptions sessionOptions = new SessionOptions();
                sessionOptions.Protocol = Protocol.Sftp;
                sessionOptions.HostName = sHostName;
                sessionOptions.PortNumber = sPortNumber;
                sessionOptions.UserName = sUserName;
                sessionOptions.Password = sPassword;
                sessionOptions.SshHostKeyFingerprint = sSsHostKey;
                Session session = new Session();
                session.Open(sessionOptions);
                TransferOptions transferOptions = new TransferOptions();
                transferOptions.TransferMode = TransferMode.Binary;
                TransferOperationResult transferResultTem;
                TransferOperationResult transferResultRes;

                //This is for Getting/Downloading files from SFTP  
                transferResultTem = session.GetFiles(sRemotePath, rutaPrinTem, false, transferOptions);
                transferResultRes = session.GetFiles(sRemotePath, rutaPrinRes, false, transferOptions);

                if (transferResultTem.Transfers.Count != 0)
                {
                    string[] sNombreArchivos = new string[transferResultTem.Transfers.Count];

                    for (int i = 0; i < transferResultTem.Transfers.Count; i++)
                    {
                        sNombreArchivos[i] = transferResultTem.Transfers[i].FileName;

                        session.RemoveFile(transferResultTem.Transfers[i].FileName);
                    }

                    sOUTNombreArchivos = sNombreArchivos;
                }
                else
                {
                    sMensajeError = "No existen arhivos";
                }
                
                session.Close();
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sEtiqueta = "Exception: DESCARGA DE ARCHIVOS FTP";
                sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea;
            }
        }
    }
}
