<%@ Page Language="C#" Title="Operaciones Pasivas" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoOperacionesPasivas.aspx.cs" Inherits="LavadoActivos_MantenimientoOperacionesPasivas" UICulture="es" Culture="es-MX" %>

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
            setScrollPosOpPasivas();
        }

        //************************************************************************************
        function saveScrollPosOpPasivas() {
            try {
                document.getElementById("<%=scrollPosOpPasivas.ClientID%>").value = document.getElementById("divOpPasivas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosOpPasivas() {
            try {
                document.getElementById("divOpPasivas").scrollTop = document.getElementById("<%=scrollPosOpPasivas.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*************************************************************************************
    </script>
    <input type="hidden" id="scrollPosOpPasivas" name="scrollPosOpPasivas" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap">
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label7" runat="server" Text="PARAMETRIZACIÓN DE OPERACIONES PASIVAS (CAPTACIONES)" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>
                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Código:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoOpPasivas" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Día Desde:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDiaDesde" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txtDiaDesde" TargetControlID="txtDiaDesde"
                                FilterType="Custom, Numbers" runat="server"
                                BehaviorID="_content_FilteredTextBoxExtender3_txtDiaDesde">
                            </asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 10px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Día Hasta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDiasHasta" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender_txtDiasHasta" TargetControlID="txtDiasHasta"
                                FilterType="Custom, Numbers" runat="server"
                                BehaviorID="_content_FilteredTextBoxExtender3_txtDiasHasta">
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
                        <div id="divOpPasivas" onscroll="saveScrollPosOpPasivas();" class="col-10 tablaFija" style="overflow-y: scroll; height: 370px">
                            <asp:GridView ID="grdOperacionesPasivas" AutoGenerateColumns="false" CssClass="table" Width="100%" EmptyDataText="No existen registros..."
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnRowCommand="grdOperacionesPasivas_RowCommand" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoGRDOPPAS" Text='<%# Eval("CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Días Desde">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDiasDesdeGRDOPPAS" Text='<%# Eval("DIAS_DESDE") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Días Hasta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDiasHastaGRDOPPAS" Text='<%# Eval("DIAS_HASTA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDOPPAS" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Niv.Riesgo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNivelRiesgoGRDOPPAS" Text='<%# Eval("NIVEL_RIESGO") %>' runat="server"></asp:Label>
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
