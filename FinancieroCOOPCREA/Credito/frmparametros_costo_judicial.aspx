<%@ Page Title="Mantenimento Procesos Judiciales" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="frmparametros_costo_judicial.aspx.cs" Inherits="Default4" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Código:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigo" runat="server" CssClass="col-3" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Orden:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtOrden" runat="server" CssClass="col-4"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Estado: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlEstado" CssClass="col-4" runat="server" AutoPostBack="True"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-6 caja">
                    <div class="col-10 caja flex flex-wrap flex-align-items-center">
                        <div class="col-1">
                            <asp:Label ID="Label5" runat="server" Text="Nombre:"></asp:Label>
                        </div>

                        <div class="col-2">
                            <asp:TextBox ID="txtNomBus" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="cmdBuscar" runat="server" CssClass="col-10" Text="Buscar" OnClick="cmdBuscar_Click" />
                        </div>
                    </div>
                    <div class="col-10 caja">
                        <div style="width: 100%; height: 350px; overflow: scroll;" class="tablaFija">
                            <asp:GridView ID="grdCostJudiciales" runat="server" AutoGenerateColumns="False" Width="100%"
                                CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                OnRowCommand="grdCostJudiciales_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigo" Text='<%# Eval("CJ_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="50px" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CJ_DESCRIPCION" HeaderText="Descripcion" />
                                    <asp:BoundField DataField="CJ_ORDEN" HeaderText="Orden" />
                                    <asp:BoundField DataField="CJ_ESTADO" HeaderText="Estado" />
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

