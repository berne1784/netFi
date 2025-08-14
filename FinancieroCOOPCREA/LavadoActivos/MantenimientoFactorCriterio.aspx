<%@ Page Language="C#" Title="Mantenimiento Factor Crietrio" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoFactorCriterio.aspx.cs" Inherits="LavadoActivos_MantenimientoFactorCriterio" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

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
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosFactorCriterio();
        }

        //************************************************************************************
        function saveScrollPosFactorCriterio() {
            try {
                document.getElementById("<%=scrollPosFactorCriterio.ClientID%>").value = document.getElementById("divFactorCriterio").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosFactorCriterio() {
            try {
                document.getElementById("divFactorCriterio").scrollTop = document.getElementById("<%=scrollPosFactorCriterio.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************
    </script>
    <input type="hidden" id="scrollPosFactorCriterio" name="scrollPosFactorCriterio" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label4" runat="server" Text="ASIGNACIÓN DE CRITERIOS DE FACTORES" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Factor:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoFactor" runat="server" Enabled="false" CssClass="col-1"></asp:TextBox>
                            <asp:DropDownList ID="ddlFactor" runat="server" CssClass="col-8" AutoPostBack="true" OnSelectedIndexChanged="ddlFactor_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Criterio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoCriterio" runat="server" Enabled="false" CssClass="col-1"></asp:TextBox>
                            <asp:DropDownList ID="ddlCriterio" runat="server" CssClass="col-8" AutoPostBack="true" OnSelectedIndexChanged="ddlCriterio_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </div>

                <div style="display: none">
                    <asp:Label ID="lblNumRegistro" runat="server" Text="0"></asp:Label>
                </div>

                <div class="col-6 caja">
                    <div class="col-10 flex flex-wrap caja flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Tipo de Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" runat="server">
                                <asp:ListItem Value="T" Selected="True">Todo</asp:ListItem>
                                <asp:ListItem Value="C">Por Código Factor</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                        <div class="col-2">
                            <asp:TextBox ID="txtFiltro" CssClass="col-9" runat="server"></asp:TextBox>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                        </div>
                    </div>

                    <div class="col-10">
                        <div id="divFactorCriterio" onscroll="saveScrollPosFactorCriterio();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                            <asp:GridView ID="grdFactorCriterio" AutoGenerateColumns="false" CssClass="table" Width="100%" EmptyDataText="No existen registros..."
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnRowCommand="grdFactorCriterio_RowCommand" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Factor">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoFactorGRDFACTCRI" Text='<%# Eval("CODIGO_FACTOR") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreFactorGRDFACTCRI" Text='<%# Eval("NOMBRE_FACTOR") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Criterio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoCriterioGRDFACTCRI" Text='<%# Eval("CODIGO_CRITERIO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreCriterioGRDFACTCRI" Text='<%# Eval("NOMBRE_CRITERIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Selecionar">
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>

                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                        <ItemStyle ForeColor="#cc0000" />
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
