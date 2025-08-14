<%@ Page Language="C#" Title="Mantenimiento Criterio Caracter" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoCriterioCaracter.aspx.cs" Inherits="LavadoActivos_MantenimientoCriterioCaracter" UICulture="es" Culture="es-MX" %>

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
            setScrollPosCriterioCaracter();
            setScrollPosCriterioCaracterAdd();
        }

        //************************************************************************************
        function saveScrollPosCriterioCaracter() {
            try {
                document.getElementById("<%=scrollPosCriterioCaracter.ClientID%>").value = document.getElementById("divCriterioCaracter").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCriterioCaracter() {
            try {
                document.getElementById("divCriterioCaracter").scrollTop = document.getElementById("<%=scrollPosCriterioCaracter.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************

        //************************************************************************************
        function saveScrollPosCriterioCaracterAdd() {
            try {
                document.getElementById("<%=scrollPosCriterioCaracterAdd.ClientID%>").value = document.getElementById("divCriterioCaracterAdd").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCriterioCaracterAdd() {
            try {
                document.getElementById("divCriterioCaracterAdd").scrollTop = document.getElementById("<%=scrollPosCriterioCaracterAdd.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************
    </script>
    <input type="hidden" id="scrollPosCriterioCaracter" name="scrollPosCriterioCaracter" value="0" runat="server" />
    <input type="hidden" id="scrollPosCriterioCaracterAdd" name="scrollPosCriterioCaracterAdd" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label8" runat="server" Text="ASIGNACIÓN DE CARACTERISTICAS A CRITERIOS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>
                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Criterio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoCriterio" runat="server" Enabled="false" CssClass="col-1"></asp:TextBox>
                            <asp:DropDownList ID="ddlCriterio" runat="server" CssClass="col-8" AutoPostBack="true" OnSelectedIndexChanged="ddlCriterio_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescripcionCaracter" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Nivel:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:DropDownList ID="ddlNivelRiesgo" CssClass="col-9" runat="server">
                                <asp:ListItem Value="1">1</asp:ListItem>
                                <asp:ListItem Value="2">2</asp:ListItem>
                                <asp:ListItem Value="3">3</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Cod.Prod.Act.Eco.:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtCodProdActEco" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Rango Ini."></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtRangoIncial" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Rango Final"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtRangoFinal" runat="server" CssClass="col-9 txt-align-right"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="col-10" OnClick="btnAgregar_Click" />
                        </div>
                    </div>
                    <div style="display: none">
                        <asp:Label ID="lblNewCriterioCaracter" runat="server"></asp:Label>
                       <asp:Label ID="lblEditaDatos" runat="server"></asp:Label>
                    </div>

                    <div class="col-10">
                        <div id="divCriterioCaracterAdd" onscroll="saveScrollPosCriterioCaracterAdd();" class="col-10 tablaFija" style="overflow-y: scroll; height: 150px">
                            <asp:GridView ID="grdCaracterCriterio" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                Width="100%" AutoGenerateColumns="false" runat="server" OnRowCommand="grdCaracterCriterio_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Criterio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoFactorGRDCARACCRI" Text='<%# Eval("CODIGO_CRITERIO") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblNombreCriterio" Text='<%# Eval("NOMBRE_CRITERIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCarateristicaGRDCARACCRI" Text='<%# Eval("CARACTERISTICA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nivel">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNivelGRDCARACCRI" Text='<%# Eval("NIVEL_RIESGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Prod.Act.Eco.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProdActEcoGRDCARACCRI" Text='<%# Eval("CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Rango Ini.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRangoIniGRDCARACCRI" Text='<%# Eval("RANGO_INI") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Rango Fin.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRangoFinGRDCARACCRI" Text='<%# Eval("RANGO_FIN") %>' runat="server"></asp:Label>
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

                <div class="col-5 caja">
                    <div class="col-10 flex flex-wrap caja flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Tipo de Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" runat="server">
                                <asp:ListItem Value="T" Selected="True">Todo</asp:ListItem>
                                <asp:ListItem Value="C">Por Código Criterio</asp:ListItem>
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
                        <div id="divCriterioCaracter" onscroll="saveScrollPosCriterioCaracter();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                            <asp:GridView ID="grdCriterioCaracter" AutoGenerateColumns="false" CssClass="table" Width="100%" EmptyDataText="No existen registros..."
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnRowCommand="grdCriterioCaracter_RowCommand" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod.Criterio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoCriterioGRDCRICARAC" Text='<%# Eval("CODIGO_CRITERIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDCRICARAC" Text='<%# Eval("CARACTERISTICA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nivel de Riesgo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNivelRiesgoGRDCRICARAC" Text='<%# Eval("NIVEL_RIESGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod.Prod.Act.Eco.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProdActEcoGRDCRICARAC" Text='<%# Eval("CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Rango Ini">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRangoIniGRDCRICARAC" Text='<%# Eval("RANGO_INI") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Rango Fin">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRangoFinGRDCRICARAC" Text='<%# Eval("RANGO_FIN") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Selecionar" Visible="true">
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
