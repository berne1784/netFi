using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Autor: J.Chacho
/// Asunto: Ip y puerto para impresiones
/// cambie aquí para cambiar en toda la aplicación
/// </summary>
public class r2d2
{
    public r2d2()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    string ip = "192.168.1.91";//vimasistem
                               //string ip = "192.168.30.3";//gañansol
                               //string ip = "192.168.0.100";//coopcrea

    string port = "8080";//glassfish
                         //string port = "8084";//tomcat

    //    public string pathTemp = @"C:\VimaSistemCREA\financiero\";//path miguelv en vimasistem
    public string pathTemp = @"C:\vimasistem\VimacoopCrea\FinancieroCOOPCREA\";//path server en vimasistem

    public string c3p0()
    {
        return ip + ":" + port;
    }

    public List<string> sith(string todo)
    {
        List<string> L = new List<string>();
        while (true)
        {
            int i = todo.IndexOf('^');
            if (i < 0)
            {
                L.Add(todo);
                break;
            }
            else
            {
                string s = todo.Remove(i, todo.Length - i);
                L.Add(s);
                todo = todo.Remove(0, i + 1);
                if (todo.Length == 0)
                    break;
            }
        }
        return L;
    }

    public List<string> sith2(string todo)
    {
        List<string> L = new List<string>();
        while (true)
        {
            int i = todo.IndexOf('-');
            if (i < 0)
            {
                L.Add(todo);
                break;
            }
            else
            {
                string s = todo.Remove(i, todo.Length - i);
                L.Add(s);
                todo = todo.Remove(0, i + 1);
                if (todo.Length == 0)
                    break;
            }
        }
        return L;
    }

    public List<string> sith3(string todo)
    {
        List<string> L = new List<string>();
        while (true)
        {
            int i = todo.IndexOf('/');
            if (i < 0)
            {
                L.Add(todo);
                break;
            }
            else
            {
                string s = todo.Remove(i, todo.Length - i);
                L.Add(s);
                todo = todo.Remove(0, i + 1);
                if (todo.Length == 0)
                    break;
            }
        }
        return L;
    }


    public string yoda(string n)
    {
        try
        {
            decimal d = decimal.Parse(n);
            n = n.Replace('.', ',');
            return n;
        }
        catch
        {
            return "0";
        }
    }

    public string adoy(string n)
    {
        try
        {
            decimal d = decimal.Parse(n);
            n = n.Replace(',', '.');
            return n;
        }
        catch
        {
            return "0";
        }
    }


    public string leia(string n)
    {//se puede usar en vez de yoda
        n = yoda(n);
        if (!n.Equals("0"))
        {
            decimal f = decimal.Parse(n);
            f = f * 100;
            f = Math.Floor(f);
            f = f / 100;
            return f.ToString();
        }
        return "0";
    }

    public string solo(string n, string pc)
    {
        try
        {
            decimal d = decimal.Parse(n);
            d = d * 100;
            d = Math.Floor(d);
            d = d / 100;

            if (d - Math.Floor(d) == 0)
                return d.ToString() + pc + "00";
            else
                return d.ToString();
        }
        catch { }
        return "0.00";
    }

    public string chew(string s)
    {
        s = s.Replace('á', 'a');
        s = s.Replace('é', 'e');
        s = s.Replace('í', 'i');
        s = s.Replace('ó', 'o');
        s = s.Replace('ú', 'u');
        s = s.Replace('ü', 'u');
        s = s.Replace('Á', 'A');
        s = s.Replace('É', 'E');
        s = s.Replace('Í', 'I');
        s = s.Replace('Ó', 'O');
        s = s.Replace('Ú', 'U');
        s = s.Replace('Ü', 'U');
        s = s.Replace('ñ', 'n');
        s = s.Replace('Ñ', 'N');

        return s;
    }

    public string doku(string s)
    {
        s = s.Replace("á", "\\'e1");
        s = s.Replace("é", "\\'e9");
        s = s.Replace("í", "\\'ed");
        s = s.Replace("ó", "\\'f3");
        s = s.Replace("ú", "\\'fa");
        s = s.Replace("ü", "\\'fc");
        s = s.Replace("Á", "\\'c1");
        s = s.Replace("É", "\\'c9");
        s = s.Replace("Í", "\\'cd");
        s = s.Replace("Ó", "\\'d3");
        s = s.Replace("Ú", "\\'da");
        s = s.Replace("Ü", "\\'dc");
        s = s.Replace("ñ", "\\'f1");
        s = s.Replace("Ñ", "\\'d1");

        return s;
    }






}

