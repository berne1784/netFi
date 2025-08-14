<%@ Page Title="Mantenimiento de Abogados" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="frmAbogados.aspx.cs" Inherits="Default3" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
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
            setScrollPosAbogados();
        }

        function saveScrollPosAbogados() {
            try {
                document.getElementById("<%=scrollPosAbogados.ClientID%>").value = document.getElementById("divAbogados").scrollTop;
            }
            catch (ex) { };
        }

        function setScrollPosAbogados() {
            try {
                document.getElementById("divAbogados").scrollTop = document.getElementById("<%=scrollPosAbogados.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosAbogados" name="scrollPosAbogados" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-align-content-center flex-align-items-center flex-just-center">
                <asp:Label ID="Label3" runat="server" Text="Mantenimiento de Abogados" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>
            <div class="col-10 flex flex-wrap">
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>

                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" CssClass="col-10" Text="Eliminar" OnClick="btnEliminar_Click" />
                    </div>
                </div>

                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1Cod" runat="server" Text="Código:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigo" runat="server" CssClass="col-2"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Nombre:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Dirección:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDireccion" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Teléfono:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtTelefono" runat="server" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5ced" runat="server" Text="Cédula: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCedulaAbo" runat="server" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5ver" runat="server" Text="Ver Todos los Tramites:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlTodosTramites" CssClass="col-3" runat="server">
                                <asp:ListItem Value="N">NO</asp:ListItem>
                                <asp:ListItem Value="S">SI</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Nombre:"></asp:Label>
                        </div>

                        <div class="col-3">
                            <asp:TextBox ID="txtNomBus" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="cmdBuscar" runat="server" CssClass="col-10" Text="Buscar" OnClick="cmdBuscar_Click" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top:5px">
                        <div id="divAbogados" onscroll="saveScrollPosAbogados();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                            <asp:GridView ID="grdAbogados" runat="server" AutoGenerateColumns="False" CssClass="table" 
                                HeaderStyle-CssClass="table-header tableHeader bg-high-blue color-white" Width="100%" OnRowCommand="grdAbogados_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigo" Text='<%# Eval("ABO_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="50px" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="ABO_NOMBRE" HeaderText="Nombre" />
                                    <asp:BoundField DataField="ABO_DIRECCION" HeaderText="Direccion" />
                                    <asp:BoundField DataField="ABO_TELEFONO" HeaderText="Telefono" />
                                    <asp:BoundField DataField="ABO_CEDULA" HeaderText="Cédula" />
                                    <asp:BoundField DataField="ABO_GENERAL" HeaderText="S/N" />
                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                        <ItemStyle Width="50px" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

