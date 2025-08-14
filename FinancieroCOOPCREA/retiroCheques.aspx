<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="retiroCheques.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/jscript">



        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="lbltitulo" runat="server" Text="ENTREGA DE CHEQUES" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Ofi.Origen:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblOfiOrigen" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Suc.Origen:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblSucOrigen" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Sucursal Destino:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtSucDestinoCod" runat="server" AutoPostBack="True" ReadOnly="True" CssClass="col-1"></asp:TextBox>
                            <asp:DropDownList ID="ddlSucDestino" runat="server" AutoPostBack="True" CssClass="col-8" OnSelectedIndexChanged="ddlSucDestino_SelectedIndexChanged" Enabled="false">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Oficina Destino:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtOfiDestinoCod" runat="server" AutoPostBack="True" ReadOnly="True" CssClass="col-1"></asp:TextBox>
                            <asp:DropDownList ID="ddlOfiDestino" runat="server" AutoPostBack="True" CssClass="col-8" OnSelectedIndexChanged="ddlOfiDestino_SelectedIndexChanged" Enabled="false">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Cuenta Banco"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodBanco" runat="server" AutoPostBack="True" CssClass="col-1" Enabled="false"></asp:TextBox>
                            <asp:DropDownList ID="ddlNomBanco" runat="server" AutoPostBack="True" CssClass="col-8" OnSelectedIndexChanged="ddlNomBanco_SelectedIndexChanged"></asp:DropDownList>
                            <br />
                            <asp:TextBox ID="txtNumCuenta" runat="server" ReadOnly="True" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label8" runat="server" Text="Secuencia"></asp:Label>
                            <br />
                            <asp:DropDownList ID="cmbSecuencia" runat="server" CssClass="col-9"></asp:DropDownList>
                        </div>
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" Text="Rango Inicial"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtRangoInicio" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                        <div class="col-3">
                            <asp:Label ID="Label7" runat="server" Text="Rango Final"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtRangoFinal" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                         <div class="col-2 caja">
                            <asp:Button ID="cmdNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="cmdNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="cmdTrae" runat="server" Text="Buscar" CssClass="col-10" OnClick="cmdTrae_Click" />
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="cmdGrabar" runat="server" CssClass="col-10" OnClick="cmdGrabar_Click" Text="Grabar" />
                        </div>
                    </div>
                </div>
                <div class="col-6 caja">
                    <asp:Label ID="lblchequeselec" runat="server" Text="" Visible="false"></asp:Label>
                    <asp:Panel ID="vegrill" runat="server" Height="300px" Width="100%" ScrollBars="Vertical">
                        <asp:GridView ID="grdCheques"
                            runat="server"
                            AutoGenerateColumns="False"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue"
                            EmptyDataText="No se ha encontrado ningun registro."
                            Width="100%"
                            CssClass="table" OnRowCommand="grdCheques_RowCommand">
                            <Columns>
                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#cc0000" />
                                <asp:BoundField HeaderText="Número de Cheque" DataField="NUMERO_CHEQUE" ItemStyle-HorizontalAlign="Center">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Fecha" DataField="fecha_ingreso" ItemStyle-HorizontalAlign="Center">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Estado" DataField="desc_estado" ItemStyle-HorizontalAlign="Center">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:BoundField>
                            </Columns>
                        </asp:GridView>


                    </asp:Panel>
                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

