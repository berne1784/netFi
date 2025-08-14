<%@ Page Title="Confirmación de Notificaciones" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="confirmacionnotificacion.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">

        function CheckOtherIsCheckedByGVID(spanChk) {

            var IsChecked = spanChk.checked;
            if (IsChecked) {
                spanChk.parentElement.parentElement.style.backgroundColor = 'yellow'; //#228b22
                spanChk.parentElement.parentElement.style.color = 'white';
            }
            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=grdNotificaciones.ClientID%>");
            var items = Parent.getElementsByTagName('input');
            for (i = 0; i < items.length; i++) {
                if (items[i].id != CurrentRdbID && items[i].type == "radio") {
                    if (items[i].select) {
                        items[i].select = false;
                        items[i].parentElement.parentElement.style.backgroundColor = 'white'

                        items[i].parentElement.parentElement.style.color = 'black';
                    }
                }
            }
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosNotificaciones();
        }

        //************************************************************************************
        function saveScrollPostNotificaciones() {
            try {
                document.getElementById("<%=scrollPosNotificaciones.ClientID%>").value = document.getElementById("divNotificaciones").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosNotificaciones() {
            try {
                document.getElementById("divNotificaciones").scrollTop = document.getElementById("<%=scrollPosNotificaciones.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosNotificaciones" name="scrollPosNotificaciones" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Confirmación de Notificaciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap" style="margin-top: 10px">
                <div class="col-9 caja">
                    <div id="divNotificaciones" onscroll="saveScrollPostNotificaciones();" class="col-10 tablaFija" style="overflow-y: scroll; height: 400px">
                        <asp:GridView ID="grdNotificaciones" runat="server" EmptyDataText="No hay notificaciones por confirmar...." AutoGenerateColumns="False" Width="100%" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue">
                            <Columns>
                                <asp:TemplateField HeaderText="# Not">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumNot" Text='<%# Eval("NUMERO_NOTIFICACION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="FECHA" HeaderText="Fecha" />
                                <asp:TemplateField HeaderText="# Credito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumCredito" Text='<%# Eval("NUMERO_CREDITO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="SOCIO" HeaderText="Socio" />
                                <asp:TemplateField HeaderText="Estado">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="cmdEstado" DataValueField='<%# Eval("ESTADO") %>' runat="server" Width="150px">
                                            <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                            <asp:ListItem Value="R">Recibidas</asp:ListItem>
                                            <asp:ListItem Value="A">Anulada</asp:ListItem>
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Valor">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValorGRDt" Text='<%# Eval("VALOR") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fecha Pago">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFecha" Text='<%# Eval("FECHA_COMP_PAGO") %>' Width="60px" runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Observaciones">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtObservaciones" Text='<%# Eval("OBSERVACIONES_R") %>' runat="server" Width="300px"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="cmdGrabar" runat="server" Text="Grabar" OnClick="cmdGrabar_Click" CssClass="col-10" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

