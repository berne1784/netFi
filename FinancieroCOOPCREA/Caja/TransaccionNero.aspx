<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TransaccionNero.aspx.cs" MasterPageFile="~/principal.master" Inherits="Caja_TransaccionNero" UICulture="es" Culture="es-MX" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/jscript">

        document.onkeypress = KeyPressed;

        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Información J.A.A.P y S.R Proyecto Nero" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Número de Transacciones:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtnumtransaccion" runat="server"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Monto de Transacciones:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtmontotransaccion" runat="server"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">

                        <%--botones modificacion--%>
                        <div class="col-3 caja">
                            <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardar_Click" />
                        </div>

                    </div>
                </div>
                <div class="col-6 caja">
                    <asp:Label ID="lblmovimientoselec" runat="server" Text="" Visible="false"></asp:Label>
                    <asp:Panel ID="PanelCarga" runat="server"  Height="300px" Width="100%" ScrollBars="Vertical">                        
                           <asp:GridView ID="grdBusquedaTransacciones" AutoGenerateColumns="false" CssClass="table" Width="100%" EmptyDataText="No se ha encontrado ninguna carga..."
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" runat="server" OnRowCommand="grdBusquedaTransacciones_RowCommand">
                            <Columns>                                                               

                                <asp:TemplateField HeaderText="Movimiento" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumTransaGRD" Text='<%#Eval("codigo_movimiento") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblFecTransaGRD" Text='<%# Eval("Fecha_sistema_Transa") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Número de Transacciones" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumTransaGRD" Text='<%#Eval("cantidad_transa") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Monto de Transacciones" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblMontoTransaGRD" Text='<%#Eval("valor_transa") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                               
                                <%--<asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#cc0000" />  --%>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>

            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>


