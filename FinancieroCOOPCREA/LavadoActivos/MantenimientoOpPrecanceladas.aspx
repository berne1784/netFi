<%@ Page Language="C#" Title="Operaciones Precanceladas" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoOpPrecanceladas.aspx.cs" Inherits="LavadoActivos_MantenimientoOpPrencaceladas" UICulture="es" Culture="es-MX" %>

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
            setScrollPosOpPrecanceladas();
        }

        //************************************************************************************
        function saveScrollPosOpPrecanceladas() {
            try {
                document.getElementById("<%=scrollPosOpPrecanceladas.ClientID%>").value = document.getElementById("divOpPrecanceladas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosOpPrecanceladas() {
            try {
                document.getElementById("divOpPrecanceladas").scrollTop = document.getElementById("<%=scrollPosOpPrecanceladas.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************
    </script>
    <input type="hidden" id="scrollPosOpPrecanceladas" name="scrollPosOpPrecanceladas" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label7" runat="server" Text="PARAMETRIZACIÓN DE OPERACIONES PRECANCELADAS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Código:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoOpPrecan" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="% Desde:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtPorcentajeDesde" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txtPorcentajeDesde" TargetControlID="txtPorcentajeDesde"
                                FilterType="Custom, Numbers" runat="server" ValidChars="."
                                BehaviorID="_content_FilteredTextBoxExtender3_txtPorcentajeDesde">
                            </asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="% Hasta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtPorcentajeHasta" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txtPorcentajeHasta" TargetControlID="txtPorcentajeHasta"
                                FilterType="Custom, Numbers" runat="server" ValidChars="."
                                BehaviorID="_content_FilteredTextBoxExtender3_txtPorcentajeHasta">
                            </asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Nivel:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlNivelRiesgo" CssClass="col-2" runat="server">
                                <asp:ListItem Value="1">1</asp:ListItem>
                                <asp:ListItem Value="2">2</asp:ListItem>
                                <asp:ListItem Value="3">3</asp:ListItem>
                            </asp:DropDownList>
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
                            <asp:Label ID="Label6" runat="server" Text="Tipo de Busqueda"></asp:Label>
                            <br />
                            <asp:RadioButtonList ID="rblTipoBusqueda" CssClass="txt-small" runat="server">
                                <asp:ListItem Value="T" Selected="True">Todo</asp:ListItem>
                                <asp:ListItem Value="C">Por Código</asp:ListItem>
                                <asp:ListItem Value="D">Por Descripción</asp:ListItem>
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
                        <div id="divOpActivas" onscroll="saveScrollPosOpActivas();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                            <asp:GridView ID="grdNumeroOpePrecanceladas" AutoGenerateColumns="false" CssClass="table" Width="100%" EmptyDataText="No existen registros..."
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnRowCommand="grdNumeroOpePrecanceladas_RowCommand" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGRDOPPRECAN" Text='<%# Eval("CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="% Desde">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPorceDesdeGRDOPACT" Text='<%# Eval("PORCENTAJE_DESDE") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="% Hasta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPorceHastaGRDOPPRECAN" Text='<%# Eval("PORCENTAJE_HASTA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDOPPRECAN" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Niv.Riesgo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNivelRiesgoGRDOPPRECAN" Text='<%# Eval("NIVEL_RIESGO") %>' runat="server"></asp:Label>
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
