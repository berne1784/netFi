using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using iTextSharp.text.pdf.security;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.X509;

namespace CapaDeDatosFirmaDigital
{
    public class clsFirmaDigital
    {
        public void crearCamposFirmas(string rutaPDF, string sFirma, string dest, int llx, int lly, int urx, int ury, out string sMensajeError, out string sEtiqueta)
        {
            sEtiqueta = "";
            sMensajeError = "";

            try
            {
                PdfReader reader = new PdfReader(rutaPDF);
                MemoryStream outputStream = new MemoryStream();
                PdfStamper stamper = new PdfStamper(reader, new FileStream(dest, FileMode.Create));

                int n = reader.NumberOfPages;
                Rectangle pageSize = reader.GetPageSize(n);
                Rectangle rect = getOutputPageSize(pageSize, reader, 1);

                float marginBottom = rect.Bottom;

                if (sFirma == "F1")
                {
                    //Margen inferior
                    //Campo de firma 1
                    if (!comprobarEspacio(marginBottom))
                    {
                        // No hay espacio, se debe agregar una nueva hoja para campo firma 1
                        stamper.InsertPage(n + 1, pageSize);
                        marginBottom = 800;
                    }

                    PdfFormField firma1 = PdfFormField.CreateSignature(stamper.Writer);

                    firma1.FieldName = "F1";
                    firma1.SetWidget(new Rectangle(llx, lly, urx, ury), PdfAnnotation.HIGHLIGHT_OUTLINE);
                    firma1.SetFieldFlags(PdfAnnotation.FLAGS_PRINT);
                    stamper.AddAnnotation(firma1, reader.NumberOfPages);
                }


                if (sFirma == "F2")
                {
                    PdfFormField firma2 = PdfFormField.CreateSignature(stamper.Writer);
                    firma2.FieldName = "F2";
                    //firma2.SetWidget(new Rectangle(220, 70, 390, 40), PdfAnnotation.HIGHLIGHT_OUTLINE);
                    firma2.SetWidget(new Rectangle(llx, lly, urx, ury), PdfAnnotation.HIGHLIGHT_OUTLINE);
                    firma2.SetFieldFlags(PdfAnnotation.FLAGS_PRINT);
                    stamper.AddAnnotation(firma2, reader.NumberOfPages);
                }

                if (sFirma == "F3")
                {
                    PdfFormField firma3 = PdfFormField.CreateSignature(stamper.Writer);
                    firma3.FieldName = "F3";
                    //firma3.SetWidget(new Rectangle(400, 70, 570, 40), PdfAnnotation.HIGHLIGHT_OUTLINE);
                    firma3.SetWidget(new Rectangle(llx, lly, urx, ury), PdfAnnotation.HIGHLIGHT_OUTLINE);
                    firma3.SetFieldFlags(PdfAnnotation.FLAGS_PRINT);
                    stamper.AddAnnotation(firma3, reader.NumberOfPages);
                }

                stamper.Close();
                reader.Close();
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception CAPA: CREA CAMPOS";
                sMensajeError = "" + ex;
            }
        }

        private Rectangle getOutputPageSize(Rectangle pageSize, PdfReader reader, int page)
        {
            PdfReaderContentParser parser = new PdfReaderContentParser(reader);
            TextMarginFinder finder = parser.ProcessContent(page, new TextMarginFinder());
            Rectangle result = new Rectangle(finder.GetLlx(), finder.GetLly(), finder.GetUrx(), finder.GetUry());
            return result;
        }

        private Boolean comprobarEspacio(float marginBottom)
        {
            Boolean espacio = true;

            if (marginBottom < 20)
                espacio = false;

            return espacio;
        }

        public void SignPDF(string keystore, string password, int level, string rutaArchivo, string name, string rutaDestino, out string sMensajeError, out string sEtiqueta)
        {
            sEtiqueta = "";
            sMensajeError = "";

            try
            {
                FileStream storeFileStream = new FileStream(keystore, FileMode.Open);
                Pkcs12Store store = new Pkcs12Store(storeFileStream, password.ToCharArray());
                String alias = "";
                ICollection<X509Certificate> chain = new List<X509Certificate>();

                // searching for private key
                foreach (string al in store.Aliases)
                    if (store.IsKeyEntry(al) && store.GetKey(al).Key.IsPrivate)
                    {
                        alias = al;
                        break;
                    }
                AsymmetricKeyEntry pk = store.GetKey(alias);
                foreach (X509CertificateEntry c in store.GetCertificateChain(alias))
                    chain.Add(c.Certificate);
                RsaPrivateCrtKeyParameters parameters = pk.Key as RsaPrivateCrtKeyParameters;

                // Creating the reader and the stamper
                PdfReader reader = new PdfReader(rutaArchivo);
                FileStream os = new FileStream(rutaDestino, FileMode.Create);
                PdfStamper stamper = PdfStamper.CreateSignature(reader, os, '\0', null, true);

                // Creating the appearance
                PdfSignatureAppearance appearance = stamper.SignatureAppearance;
                appearance.SetVisibleSignature(name);
                appearance.SignatureRenderingMode = PdfSignatureAppearance.RenderingMode.DESCRIPTION;
                //Image obj_pic = Image.getInstance(pathFirma);
                //appearance.setSignatureGraphic(obj_pic);
                appearance.CertificationLevel = level;

                // Creating the signature
                IExternalSignature pks = new PrivateKeySignature(parameters, DigestAlgorithms.SHA256);
                MakeSignature.SignDetached(appearance, pks, chain, null, null, null, 0, CryptoStandard.CMS);

                stamper.Close();
                reader.Close();
                storeFileStream.Close();

                //deleteFile(src);
                //File.Move(dest, src);
            }
            catch (Exception ex)
            {
                sEtiqueta = "Exception CAPA: FIRMA DOCUMENTO";
                sMensajeError = "" + ex;
            }
        }
    }
}
