<%@ Page Language="C#" Title="Generar Transferencia SPI 1" EnableEventValidation="false" ValidateRequest="false" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="DebitarSPI.aspx.cs" Inherits="SPI_DebitarSPI" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        function cancelEE() {
            window.parent.document.getElementById('btnCancelEE').click();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="50000"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCuentasSocio();
            setScrollPosSecuencias();
        }

        function saveScrollPosCuentasSocio() {
            try {
                document.getElementById("<%=scrollPosCuentasSocio.ClientID%>").value = document.getElementById("divScrollCuentasSocio").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCuentasSocio() {
            try {
                document.getElementById("divScrollCuentasSocio").scrollTop = document.getElementById("<%=scrollPosCuentasSocio.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //****************

        //***************
        function saveScrollPosSecuencias() {
            try {
                document.getElementById("<%=scrollPosSecuencias.ClientID%>").value = document.getElementById("divScrollSecuencias").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosSecuencias() {
            try {
                document.getElementById("divScrollSecuencias").scrollTop = document.getElementById("<%=scrollPosSecuencias.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosCuentasSocio" name="scrollPosCuentasSocio" value="0" runat="server" />
    <input type="hidden" id="scrollPosSecuencias" name="scrollPosSecuencias" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center caja">
                <asp:Label ID="Label1" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="GENERAR TRANSFERENCIAS SPI1"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10 flex flex-just-center">
                        <asp:RadioButtonList ID="rblTipoBusqueda" RepeatDirection="Horizontal" CssClass="txt-small col-10" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" AutoPostBack="true" runat="server">
                            <asp:ListItem Selected="True" Value="SEC">Por Secuencia</asp:ListItem>
                            <asp:ListItem Value="FEC">Por fechas</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>

                    <div class="col-10 flex flex-wrap flex flex-just-center" style="margin-top: 5px" id="divFechas" runat="server">
                        <div class="col-5">
                            <asp:Label ID="Label2" runat="server" Text="Fecha Incial"></asp:Label>
                            <br />
                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                        </div>
                        <div class="col-5">
                            <asp:Label ID="Label3" runat="server" Text="Fecha Final"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                        </div>

                        <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                            <div class="col-3 caja">
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                            </div>
                        </div>
                    </div>

                    <div style="display: none">
                        <asp:Label ID="lblSecuencia" runat="server"></asp:Label>
                        <asp:Label ID="lblNUMREGSEC" runat="server"></asp:Label>
                        <asp:Label ID="lblaux" runat="server"></asp:Label>
                    </div>

                    <div class="col-10" id="divSecuencias" runat="server" style="margin-top: 5px">
                        <div id="divScrollSecuencias" onscroll="saveScrollPosSecuencias();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdSecuencias" Width="100%" AutoGenerateColumns="false" CssClass="table" OnRowCommand="grdSecuencias_RowCommand"
                                HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No hay Datos..." runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Secuencia">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSecuenciaGRDSEC" Text='<%# Eval("SECUENCIA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaGRDSEC" Text='<%# Convert.ToDateTime(Eval("FECHA")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                        <ItemStyle ForeColor="#000066" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-7 caja">
                    <div class="col-10 flex flex-wrap" style="margin-bottom: 5px">
                        <div id="divTipoBusquedaSec" runat="server" class="col-5 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <asp:Panel ID="pnlTipoBusqueda" CssClass="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" runat="server">
                                <div class="col-3">
                                    <div style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                        <asp:Label ID="Label4" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                    </div>
                                    <asp:RadioButtonList ID="rblTipoBusquedaSec" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusquedaSec_SelectedIndexChanged" CssClass="txt-small" runat="server">
                                        <asp:ListItem Value="CTA" Selected="True">Por Cuenta</asp:ListItem>
                                        <asp:ListItem Value="BEN">Por Beneficiario</asp:ListItem>
                                        <asp:ListItem Value="BAN">Por Banco</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-3">
                                    <asp:TextBox ID="txtFiltro" CssClass="col-9" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-2 caja">
                                    <asp:Button ID="btnBuscarFiltro" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarFiltro_Click" />
                                </div>
                            </asp:Panel>
                        </div>
                        <div class="col-3 flex flex-just-end">
                        </div>
                        <div class="col-2 flex flex-just-end">
                            <asp:LinkButton ID="lnkbtnAgregarTodo" runat="server" CssClass="txt-small" OnClick="lnkbtnAgregarTodo_Click">Agregar Todo</asp:LinkButton>
                        </div>
                    </div>
                    <div id="divScrollCuentasSocio" onscroll="saveScrollPosCuentasSocio();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdCuentasSociosSPI" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                            AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdCuentasSociosSPI_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod. Movi.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodMoviGRD" Text='<%# Eval("CODIGO_MOVIMIENTO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Cuenta Dep.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumCuentaDepGRD" Text='<%# Eval("CUENTA_DEP") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nom. Cuenta Dep.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNomDuenioGRD" Text='<%# Eval("DUENIO_DEP") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Banco">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodBancoGRD" Text='<%# Eval("CODIGO_BANCO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nom. Banco">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNomBancoGRD" Text='<%# Eval("NOMBRE_BANCO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipCueDepGRD" Text='<%# Eval("TIPCUE_DEP") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha val.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaValorGRD" Text='<%# Eval("FECHA_VALOR") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="SucursalS" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSucurSGRD" Text='<%# Eval("SUCURSALS") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="SucursalT" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSucurTGRD" Text='<%# Eval("SUCURSALT") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Prod." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodProdGRD" Text='<%# Eval("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Transa." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodTransaGRD" Text='<%# Eval("CODIGO_TRANSACCION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Concepto" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodConcepGRD" Text='<%# Eval("CODIGO_CONCEPTO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# Cuenta">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumCuentaGRD" Text='<%# Eval("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Transa.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFecTransaGRD" Text='<%# Eval("MOVI_FECHA_TRANSA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tot. Efectivo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotEfectivoGRD" Text='<%# Eval("MOVI_TOTAL_EFEC") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tot. Cheque">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotChequeGRD" Text='<%# Eval("MOVI_TOTAL_CHEQ") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSocioGRD" Text='<%# Eval("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Mov. Num. Comprob." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMovNUmComprobGRD" Text='<%# Eval("MOVI_NUMERO_COMPROB") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Moneda" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodMonedaGRD" Text='<%# Eval("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Movi. Obser." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMoviObserGRD" Text='<%# Eval("MOVI_OBSERVAC") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Maquina" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodMaquinaGRD" Text='<%# Eval("CODIGO_MAQUINA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Agencia" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodAgenciaGRD" Text='<%# Eval("CODIGO_AGENCIA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Usuario" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodUsuarioGRD" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Costo Tran.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCostoTransaGRD" Text='<%# Eval("COSTO_TRAN") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="agregar" Text="Agregar" ControlStyle-ForeColor="#000066" />
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-10">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                            <asp:Label ID="Label5" runat="server" Text="Transferencia Seleccionadas" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-just-end">
                            <asp:LinkButton ID="lnkbtnEliminarTodos" runat="server" CssClass="txt-small" OnClick="lnkbtnEliminarTodos_Click" ForeColor="#990033">Eliminar Todo</asp:LinkButton>
                        </div>
                        <asp:Panel ID="Panel1" runat="server" Height="200px" ScrollBars="Vertical">
                            <asp:GridView ID="grdTransaSeleccionadas" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                AutoGenerateColumns="False" EmptyDataText="No hay Datos..." OnRowCommand="grdTransaSeleccionadas_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod. Movi.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodMoviGRDTRX" Text='<%# Eval("CODIGO_MOVIMIENTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Cuenta Dep.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCuentaDepGRDTRX" Text='<%# Eval("CUENTA_DEP") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nom. Cuenta Dep.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNomDuenioGRDTRX" Text='<%# Eval("DUENIO_DEP") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Banco">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodBancoGRDTRX" Text='<%# Eval("CODIGO_BANCO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Nom. Banco">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNomBancoGRDTRX" Text='<%# Eval("NOMBRE_BANCO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tipo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipCueDepGRDTRX" Text='<%# Eval("TIPCUE_DEP") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha val.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaValorGRDTRX" Text='<%# Eval("FECHA_VALOR") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="SucursalS" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodSucurSGRDTRX" Text='<%# Eval("SUCURSALS") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="SucursalT" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodSucurTGRDTRX" Text='<%# Eval("SUCURSALT") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Prod." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodProdGRDTRX" Text='<%# Eval("CODIGO_PRODUCTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Transa." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodTransaGRDTRX" Text='<%# Eval("CODIGO_TRANSACCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Concepto" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodConcepGRDTRX" Text='<%# Eval("CODIGO_CONCEPTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCuentaGRDTRX" Text='<%# Eval("CUEN_NUMERO_CUENTA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Transa.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFecTransaGRDTRX" Text='<%# Eval("MOVI_FECHA_TRANSA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tot. Efectivo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotEfectivoGRDTRX" Text='<%# Eval("MOVI_TOTAL_EFEC") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Tot. Cheque">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotChequeGRDTRX" Text='<%# Eval("MOVI_TOTAL_CHEQ") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Socio">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodSocioGRDTRX" Text='<%# Eval("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Mov. Num. Comprob." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMovNUmComprobGRDTRX" Text='<%# Eval("MOVI_NUMERO_COMPROB") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Movi." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoMonedaGRDTRX" Text='<%# Eval("CODIGO_MONEDA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Costo Tran.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCostoTransaGRDTRX" Text='<%# Eval("COSTO_TRAN") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Movi. Obser." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblMoviObserGRDTRX" Text='<%# Eval("MOVI_OBSERVAC") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Agencia" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodAgenciaGRDTRX" Text='<%# Eval("CODIGO_AGENCIA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Usuario" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodUsuarioGRDTRX" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Maquina" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodMaquinaGRDTRX" Text='<%# Eval("CODIGO_MAQUINA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" />
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnDebitar" runat="server" CssClass="col-10" Text="CONFIRMACIÓN" OnClick="btnDebitar_Click" />
                        </div>
                        <div class="col-3 caja">
                            <asp:Button ID="btnEliminaOrdenante" runat="server" CssClass="col-10" Text="RECHAZADO" OnClick="btnEliminaOrdenante_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
