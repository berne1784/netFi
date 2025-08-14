<%@ Page Language="C#" AutoEventWireup="true" CodeFile="listadoEfectivo.aspx.cs" Inherits="listadoEfectivo" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script language="javascript" type="text/javascript">
            function mostrarMensaje(mm) {
                alert(mm)

                window.returnValue = window.document.getElementById("TotalTotal").value;
                window.close();
            }

            function concatenar() {
                var col1;
                var col2;
                var col3;
                var totalcol1 = 0;

                var grid = document.getElementById('<%=GridView1.ClientID %>');
                for (i = 0; i < grid.rows.length; i++) {
                    col1 = grid.rows[i].cells[3];
                    col2 = grid.rows[i].cells[4];
                    col3 = grid.rows[i].cells[5];
                    for (j = 0; j < col1.childNodes.length; j++) {
                        if (col2.childNodes[j].type == "text") {
                            if (!isNaN(col2.childNodes[j].value) && col2.childNodes[j].value != "") {
                                totalcol1 += parseInt(col2.childNodes[j].value) * parseInt(col1.childNodes[j].value);
                                col3.childNodes[j].value = parseInt(col2.childNodes[j].value) * parseInt(col1.childNodes[j].value);
                            }
                        }
                    }
                }
                document.getElementById('<%=TotalTotal.ClientID %>').value = totalcol1;

            }

            function Calculo(m1,m2,m3) {
                var valor = m1.value;
                m2.value = valor * m3;
                var cadena = "";
                var total = 0;
                var frm = document.getElementById("form1");
                for (i = 0; i < frm.elements.length; i++) {
                    cadena = frm.elements[i].id;
                    if (cadena.indexOf('Val_') != -1) {
                        i++;
                        if (frm.elements[i].value != "")
                            total += parseFloat(frm.elements[i].value);
                    }
                }
                document.getElementById("TotalTotal").value = total;
            }
    </script>
    <style type="text/css">
        #Val1<%# Eval("codigo_desglose")%>
        {
            width: 65px;
        }
        #Val1<%# Eval("codigo_desglose")%>
        {
            height: 23px;
            width: 69px;
        }
        #Val1<%# Eval("codigo_desglose")%>
        {
            width: 87px;
        }
        #Total<%# Eval("codigo_desglose")%>
        {
            width: 71px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div id="Panel1">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False">
                        <Columns>
                            <asp:TemplateField HeaderText="Codigo">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtCodigo" runat="server" 
                                        Text='<%# Eval("codigo_desglose") %>' Width="53px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="denominacion" HeaderText="Denominación" />
                            <asp:BoundField DataField="valor" HeaderText="Valor" />
                            <asp:TemplateField HeaderText="Valor1">
                                <ItemTemplate>
                                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Eval("valor") %>' Height="22px" Width="87px"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Cantidad">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtCantidad" onblur="concatenar()" runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtTotal" runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <asp:TextBox ID="TotalTotal" runat="server"></asp:TextBox>
                    <asp:LinkButton ID="LinkButton1" runat="server" onclick="LinkButton1_Click">Salir</asp:LinkButton>
                </ContentTemplate>
            </asp:UpdatePanel>
        <br />
        &nbsp;</div>
    </form>
</body>
</html>
