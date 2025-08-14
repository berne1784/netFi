using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.Text.RegularExpressions;

/// <summary>
/// Summary description for clsTexto
/// </summary>
public class clsTexto
{//recibe información y la prepara para imprimir o par enviar a documento de word

    public List<string> L;
    r2d2 r;

	public clsTexto()
	{
        r = new r2d2();
        L = new List<string>();
        //string s = @"{\rtf1\ansi\ansicpg1252\deff0\deflang12298{\fonttbl{\f0\fnil\fcharset0 Tahoma;}}";

        //string s = @"{\rtf1\ansi\ansicpg1252\deff0\deflang12298\deflangfe12298{\fonttbl{\f0\fswiss\fprq2\fcharset0 Tahoma;}}";

        string s = @"{\rtf1\ansi\ansicpg1252\deff0\deflang12298{\fonttbl{\f0\fnil\fcharset0 Calibri;}{\f1\fnil\fcharset0 Tahoma;}{\f2\fnil\fcharset0 Courier;}{\f3\fnil\fcharset0 Courier New;}{\f4\fnil\fcharset0 Arial;}{\f5\fnil\fcharset0 Consolas;}{\f6\fnil\fcharset0 Verdana;}{\f7\fnil\fcharset0 Times New Roman;}}";

        L.Add(s);
	}

    public void fCalibri(string s)
    {
        s = @"\f0 ";
        L.Add(s);
    }

    public void fTahoma(string s)
    {
        s = @"\f1 ";
        L.Add(s);
    }

    public void fCourier(string s)
    {
        s = @"\f2 ";
        L.Add(s);
    }

    public void fCourierNew(string s)
    {
        s = @"\f3 ";
        L.Add(s);
    }

    public void fArial(string s)
    {
        s = @"\f4 ";
        L.Add(s);
    }

    public void fConsolas(string s)
    {
        s = @"\f5 ";
        L.Add(s);
    }

    public void fVerdana(string s)
    {
        s = @"\f6 ";
        L.Add(s);
    }

    public void fTimesNewRoman(string s)
    {
        s = @"\f7 ";
        L.Add(s);
    }


    public void titulo(string s)
    {
        s = (@"{\*\generator Msftedit 5.41.21.2510;}\viewkind4\uc1\pard\sl240\slmult1\qc\lang10\b\f0\fs23 "  +  r.doku(s) + @"\par");
        L.Add(s);
        s = @"\par";
        L.Add(s);
    }

    public void cabecera(string etiq, string s)
    {
        s = @"\pard\s1240\slmult1\fs20 " + " \\b " + r.doku(etiq) + " \\b0 " + r.doku(s) + @" \par";
        L.Add(s);
    }

    public void cabecera(string etiq1, string s1, string etiq2, string s2)
    {
        string s = @"\pard\s1240\slmult1 " + " \\b " + r.doku(etiq1) + " \\b0 "  +  r.doku(s1) + " \\b " + r.doku(etiq2) + " \\b0 "  +  r.doku(s2) + @" \par";
        L.Add(s);
    }

    public void cabecera(string etiq1, string s1, string etiq2, string s2, string etiq3, string s3)
    {
        string s = @"\pard\s1240\slmult1 " + " \\b " + r.doku(etiq1) + " \\b0 "  +  r.doku(s1) + " \\b " + r.doku(etiq2) + " \\b0 "  +  r.doku(s2) + " \\b " + r.doku(etiq3) + " \\b0 "  +  r.doku(s3) + @" \par";
        L.Add(s);
    }

    public void cabecera(string etiq1, string s1, string etiq2, string s2, string etiq3, string s3, string etiq4, string s4)
    {
        string s = @"\pard\s1240\slmult1 " + " \\b " + r.doku(etiq1) + " \\b0 "  +  r.doku(s1) + " \\b " + r.doku(etiq2) + " \\b0 "  +  r.doku(s2) + " \\b " + r.doku(etiq3) + " \\b0 "  +  r.doku(s3) + " \\b " + r.doku(etiq4) + " \\b0 "  +  r.doku(s4) + @" \par";
        L.Add(s) ;
    }

    public void bloque(string s)
    {
        s = @"\pard\sa200\sl276\slmult1\qj" + " \\b0 " + r.doku(s) + @" \par";
        //s = @"\pard\sa200\sl276\slmult1\qj" + "\\b0" + r.doku(s) + @" \par";
        L.Add(s);
    }

    public void subtitulo(string s)
    {       
        s = @"\pard\s1240\slmult1" + " \\b " + r.doku(s) + @" \par";
        L.Add(s);
    }

    public void salto()
    {
        string s = @"\par";
        L.Add(s);
    }

    public void saltopagina()
    {
        string s = @"\tab \par \pag";
        L.Add(s);
    }

    public void lineaH(int n)
    {
        string s = "";
        for (int i = 0; i < n; i++)
        {
            s = s + "_";
        }
        L.Add(s);
    }

    public void normal(string s)
    {
        s = @"\fs19 " + " \\b0 " + r.doku(s);
        L.Add(s);
    }

    public void grande(string s)
    {
        s = @"\fs52 " + r.doku(s);
        L.Add(s);
    }

    public void peque(string s)
    {
        s = @"\fs14 " + r.doku(s);
        L.Add(s);
    }

    public void textoGris(string s)
    {
        s = @"\cf1 " + r.doku(s);
        L.Add(s);
    }

    public void resaltado(string s)
    {
        s = @"\highlight2 " + r.doku(s);
        L.Add(s);
    }

    public void negrita(string s)
    {
        s = @"\fs19 " + " \\b " + r.doku(s);
        L.Add(s);
    }

    public void negativo(string s)
    {
        s = @"\cf3 "+" \\highlight4 " +" \\b " +  r.doku(s);
        L.Add(s);
    }

    public void cierra()
    {
        string s = @"\par";
        L.Add(s);

        s = @"}";
        L.Add(s);
    }

    public void elimina(int ultimas)
    {
        L.RemoveRange(L.Count - ultimas, ultimas);
        salto();
    }

    public string numLetras(string s)
    {
        NumLetra nl = new NumLetra();
        return nl.Convertir(s, true);        
    }

    public void derecha(string s)
    {
        s = @"\qr " + r.doku(s);
        L.Add(s);
    }

    public void centro(string s)
    {
        s = @"\qc " + r.doku(s);
        L.Add(s);        
    }

    public void justificado(string s)
    {
        s = @"\qj " + r.doku(s);
        L.Add(s);
    }

    public void grilla(string s)
    {
        s = @"\pard\sl240\slmult1\qj\f1 " + r.doku(s);
        L.Add(s);
    }


    public string igualaDer(string s, int n)
    {
        string sop = s;
        if (s.Length < n)
        {
            //if (sop.Length * 2 < n)
            //    sop = sop + "   ";
            while(sop.Length != n)
            {
                sop = sop + " ";
            }
        }
        else if (s.Length > n)
        {
            while (sop.Length != n)
            {
                sop = sop.Remove(sop.Length - 1);
            }
        }
        return sop;
    }

    public string igualaIzq(string s, int n)
    {
        string sop = s;
        if (s.Length < n)
        {
            //if (sop.Length * 2 < n)
            //    sop = sop + "   ";
            while (sop.Length != n)
            {
                sop = " " + sop;
            }
        }
        else if (s.Length > n)
        {
            while (sop.Length != n)
            {
                sop = sop.Remove(sop.Length - 1);
            }
        }
        return sop;
    }

    public void fCentury(string s)
    {
        s = @"\f8 ";
        L.Add(s);
    }



    public void TL8(string s)
    {
        s = @"\fs16 " + " \\b0 " + r.doku(s);
        L.Add(s);

    }

    public void TL11(string s)
    {
        s = @"\fs22 " + " \\b0 " + r.doku(s);
        L.Add(s);

    }


    public void negritaTL11(string s)
    {
        s = @"\fs22 " + " \\b " + r.doku(s);
        L.Add(s);
    }
    public void NegritaCentroTL8(string s)
    {
        s = @"\fs16 " + " \\b " + "\\qc " + r.doku(s);
        L.Add(s);

        //otra hoja
        //string s2 = @"\tab \par \page";
        //t.normal(s2);
    }


    public void negritaTL8(string s)
    {
        s = @"\fs16 " + " \\b " + r.doku(s);
        L.Add(s);
    }




}


public class NumLetra
{
    private String[] UNIDADES = { "", "un ", "dos ", "tres ", "cuatro ", "cinco ", "seis ", "siete ", "ocho ", "nueve " };
    private String[] DECENAS = {"diez ", "once ", "doce ", "trece ", "catorce ", "quince ", "dieciseis ",
    "diecisiete ", "dieciocho ", "diecinueve", "veinte ", "treinta ", "cuarenta ",
    "cincuenta ", "sesenta ", "setenta ", "ochenta ", "noventa "};
    private String[] CENTENAS = {"", "ciento ", "doscientos ", "trecientos ", "cuatrocientos ", "quinientos ", "seiscientos ",
    "setecientos ", "ochocientos ", "novecientos "};

    private Regex r;

    public String Convertir(String numero, bool mayusculas)
    {

        String literal = "";
        String parte_decimal;
        //si el numero utiliza (.) en lugar de (,) -> se reemplaza
        numero = numero.Replace(".", ",");

        //si el numero no tiene parte decimal, se le agrega ,00
        if (numero.IndexOf(",") == -1)
        {
            numero = numero + ",00";
        }
        //se valida formato de entrada -> 0,00 y 999 999 999,00
        r = new Regex(@"\d{1,9},\d{1,2}");
        MatchCollection mc = r.Matches(numero);
        if (mc.Count > 0)
        {
            //se divide el numero 0000000,00 -> entero y decimal
            String[] Num = numero.Split(',');

            //de da formato al numero decimal
            parte_decimal = Num[1] + "/100 Dólares.";
            //se convierte el numero a literal
            if (int.Parse(Num[0]) == 0)
            {//si el valor es cero                
                literal = "cero ";
            }
            else if (int.Parse(Num[0]) > 999999)
            {//si es millon
                literal = getMillones(Num[0]);
            }
            else if (int.Parse(Num[0]) > 999)
            {//si es miles
                literal = getMiles(Num[0]);
            }
            else if (int.Parse(Num[0]) > 99)
            {//si es centena
                literal = getCentenas(Num[0]);
            }
            else if (int.Parse(Num[0]) > 9)
            {//si es decena
                literal = getDecenas(Num[0]);
            }
            else
            {//sino unidades -> 9
                literal = getUnidades(Num[0]);
            }
            //devuelve el resultado en mayusculas o minusculas
            if (mayusculas)
            {
                return (literal + parte_decimal).ToUpper();
            }
            else
            {
                return (literal + parte_decimal);
            }
        }
        else
        {//error, no se puede convertir
            return literal = null;
        }
    }
    
    /* funciones para convertir los numeros a literales */

    private String getUnidades(String numero)
    {   // 1 - 9            
        //si tuviera algun 0 antes se lo quita -> 09 = 9 o 009=9
        String num = numero.Substring(numero.Length - 1);            
        return UNIDADES[int.Parse(num)];
    }

    private String getDecenas(String num)
    {// 99                        
        int n = int.Parse(num);
        if (n < 10)
        {//para casos como -> 01 - 09
            return getUnidades(num);
        }
        else if (n > 19)
        {//para 20...99
            String u = getUnidades(num);
            if (u.Equals(""))
            { //para 20,30,40,50,60,70,80,90
                return DECENAS[int.Parse(num.Substring(0, 1)) + 8];
            }
            else
            {
                return DECENAS[int.Parse(num.Substring(0, 1)) + 8] + "y " + u;
            }
        }
        else
        {//numeros entre 11 y 19
            return DECENAS[n - 10];
        }
    }

    private String getCentenas(String num)
    {// 999 o 099
        if (int.Parse(num) > 99)
        {//es centena
            if (int.Parse(num) == 100)
            {//caso especial
                return " cien ";
            }
            else
            {
                return CENTENAS[int.Parse(num.Substring(0, 1))] + getDecenas(num.Substring(1));
            }
        }
        else
        {//por Ej. 099 
            //se quita el 0 antes de convertir a decenas
            return getDecenas(int.Parse(num) + "");
        }
    }

    private String getMiles(String numero)
    {// 999 999
        //obtiene las centenas
        String c = numero.Substring(numero.Length - 3);
        //obtiene los miles
        String m = numero.Substring(0, numero.Length - 3);
        String n = "";
        //se comprueba que miles tenga valor entero
        if (int.Parse(m) > 0)
        {
            n = getCentenas(m);
            return n + "mil " + getCentenas(c);
        }
        else
        {
            return "" + getCentenas(c);
        }

    }

    private String getMillones(String numero) 
    { //000 000 000        
        //se obtiene los miles
        String miles = numero.Substring(numero.Length - 6); 
        //se obtiene los millones
        String millon = numero.Substring(0, numero.Length - 6);
        String n = "";
        if (millon.Length > 1) 
        {
            n = getCentenas(millon) + "millones ";
        }
        else
        {
            n = getUnidades(millon) + "millon ";
        }
        return n + getMiles(miles);
    }



}

