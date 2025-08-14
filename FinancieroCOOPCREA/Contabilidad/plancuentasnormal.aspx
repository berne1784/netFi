<%@ Page Title="Plan de Cuentas" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="plancuentasnormal.aspx.cs" Inherits="_Default" UICulture="es" Culture="es-MX" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function CargarDatos() {
            if (document.getElementById('<%=txtNumeroCuenta.ClientID %>').value != '')
                __doPostBack("<%= cmdBuscarPlanCuentas.UniqueID %>", "");
        }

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
            setScrollPosDatos();
        }

        function saveScrollPosDatos() {
            try {
                document.getElementById("<%=scrollPosDatos.ClientID%>").value = document.getElementById("divScrollDatos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDatos() {
            try {
                document.getElementById("divScrollDatos").scrollTop = document.getElementById("<%=scrollPosDatos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPosDatos" name="scrollPosDatos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
            <div class="col-10 flex flex-wrap flex-align-content-start flex-just-start">

                <div class="col-4 caja flex flex-wrap flex-align-items-center">
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label1" runat="server" Text="Tipo de Cuenta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="cmbTipoCuenta" runat="server" CssClass="col-10" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoCuenta_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Número de la Cuenta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNumeroCuenta" runat="server" CssClass="col-9" OnBlur="CargarDatos()"></asp:TextBox>
                            <asp:Label ID="lblNuevo" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Descripción de la Cuenta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNombreCuenta" runat="server" CssClass="col-10"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-5 caja">
                            <asp:RadioButton ID="optGrupo" runat="server" GroupName="a" Text="Grupo" CssClass="txt-small" AutoPostBack="True" OnCheckedChanged="optGrupo_CheckedChanged" />
                        </div>
                        <div class="col-5 caja">
                            <asp:RadioButton ID="optMovimiento" runat="server" GroupName="a" Text="Movimiento" CssClass="txt-small" AutoPostBack="True" OnCheckedChanged="optMovimiento_CheckedChanged" />
                        </div>
                    </div>

                    <asp:Panel ID="Panel1" runat="server" CssClass="col-10">

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label4" runat="server" Text="Moneda:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:DropDownList ID="cmbMoneda" runat="server" CssClass="col-9"></asp:DropDownList>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Actividad:"></asp:Label>
                            </div>

                            <div class="col-3">
                                <asp:DropDownList ID="cmbActividad" runat="server" CssClass="col-10"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label6" runat="server" Text="Banco:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:DropDownList ID="cmbBanco" runat="server" CssClass="col-9"></asp:DropDownList>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="Label7" runat="server" Text="Num Cuenta:"></asp:Label>
                            </div>

                            <div class="col-3">
                                <asp:TextBox ID="txtNumCuenta" runat="server" CssClass="col-10"></asp:TextBox>
                            </div>
                        </div>
                    </asp:Panel>

                </div>

                <div class="col-4 caja">
                    <asp:GridView ID="grdNiveles" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                        AutoGenerateColumns="False" Width="100%">
                        <Columns>
                            <asp:BoundField DataField="par_descripcion" ItemStyle-CssClass="txt-align-left" HeaderText="Niveles" />
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="col-2 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="cmdNuevo" runat="server" OnClick="cmdNuevo_Click" Text="Nuevo" CssClass="col-10" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdGrabar" runat="server" OnClick="cmdGrabar_Click" Text="Grabar" CssClass="col-10" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="cmdEliminar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdImprimir" runat="server" Text="Imprimir" CssClass="col-10" OnClick="cmdImprimir_Click" />
                    </div>
                    <div class="col-10">
                        <asp:Label ID="lblMensajeGrabado" runat="server" Style="font-size: small"></asp:Label>
                    </div>
                </div>

            </div>
            <div class="col-10 flex flex-wrap flex-just-center">
                <asp:Label ID="lblMensaje" runat="server" Style="font-size: medium; font-weight: 700;"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-8 caja">

                    <asp:Panel ID="pnlPanelGrilla" runat="server" CssClass="col-10">
                        <div id="divScrollDatos" onscroll="saveScrollPosDatos();" class="tablaFija" style="height: 250px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdDatos" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="table"
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnRowCommand="grdDatos_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="txtNumCuenta" runat="server" Height="25px" ReadOnly="true"
                                                Text='<%# Eval("cue_codigo") %>' Width="87px"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="cue_descripcion" HeaderText="Descripcion" />
                                    <asp:BoundField DataField="cue_grup_mov" HeaderText="Tipo" />
                                    <asp:ButtonField CommandName="salir" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="pnlPanelImprimir" runat="server">
                        <div class="col-10">
                            <iframe id="frameImprRete" runat="server" style="height: 250px;" class="col-10"></iframe>
                        </div>
                    </asp:Panel>

                </div>

                <div class="col-2 caja">

                    <div class="col-10 flex flex-just-center">
                        <asp:Label ID="Label8" runat="server" Text="Número de la Cuenta"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-just-center">
                        <asp:TextBox ID="txtNumCuentaBus" CssClass="col-8" runat="server"></asp:TextBox>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <asp:Label ID="Label9" runat="server" Text="Nombre de la Cuenta"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-just-center">
                        <asp:TextBox ID="txtNombreCuentaBus" CssClass="col-8" runat="server"></asp:TextBox>
                    </div>

                    <div class="col-10 caja" style="margin-top:5px">
                        <asp:Button ID="cmdBuscarCuentas" runat="server" OnClick="cmdBuscarCuentas_Click" Text="Buscar Cuentas" CssClass="col-10" />
                    </div>

                    <div class="col-10 caja" style="margin-top: 5px">
                        <asp:Button ID="cmdImprimirCuentas" runat="server" OnClick="cmdImprimirCuentas_Click" Text="Imprimir Cuentas" CssClass="col-10" />
                    </div>

                    <div class="col-10">
                        <asp:Button ID="cmdBuscarPlanCuentas" runat="server" OnClick="cmdBuscarPlanCuentas_Click" Text="Buscar" Style="display: none;" />
                    </div>
                </div>
            </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

