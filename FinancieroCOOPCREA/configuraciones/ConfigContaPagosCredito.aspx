<%@ Page Language="C#" AutoEventWireup="true" Title="Configuración Contable para Pagos de Crédito" MasterPageFile="~/principal.master" CodeFile="ConfigContaPagosCredito.aspx.cs" Inherits="configuraciones_MantenimientoPagosCredito" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;

        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }


        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCuentaConta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }

        function Cancelar() {

        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        $(document).ready(function () {
            tablaFija();
        });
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
            setScrollPosPagosCred();
        }

        function saveScrollPosPagosCred() {
            try {
                document.getElementById("<%=scrollPosPagosCred.ClientID%>").value = document.getElementById("divScrollPagosCred").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPagosCred() {
            try {
                document.getElementById("divScrollPagosCred").scrollTop = document.getElementById("<%=scrollPosPagosCred.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosPagosCred" name="scrollPosPagosCred" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Configuración Contable para Pagos de Crédito" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 caja flex flex-just-center">
                <div class="col-5">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-5">
                            <asp:Label ID="Label2" runat="server" Text="Grupo"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCodGrupo" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtCodGrupo_FilteredTextBoxExtender1" FilterType="Numbers"
                                runat="server" TargetControlID="txtCodGrupo" Enabled="True">
                            </asp:FilteredTextBoxExtender>
                            <asp:DropDownList ID="ddlGrupSegmentos" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlGrupSegmentos_SelectedIndexChanged" CssClass="col-7"></asp:DropDownList>
                        </div>
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Estado Cartera"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCodEstCartera" runat="server" CssClass="col-2" Enabled="False"></asp:TextBox>
                            <asp:DropDownList ID="ddlEstadoCartera" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlEstadoCartera_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="col-10" />
                        </div>
                    </div>
                    <div style="display: none">
                        <asp:Label ID="Label4" runat="server" Text="Moneda: "></asp:Label>
                        <asp:TextBox ID="txtCodMoneda" runat="server" Width="30px" Enabled="False"></asp:TextBox>
                        <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged" Enabled="False">
                        </asp:DropDownList>
                        <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta" Style="display: none;" OnClick="cmdCargarCuenta_Click" />
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label12" runat="server" Text="Configuración Contable" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Concepto:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtConcepto" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Cod. Transa.Ven. a Vigen.: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodTransa" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtCodTransa_FilteredTextBoxExtender1" FilterType="Numbers"
                                runat="server" TargetControlID="txtCodTransa" Enabled="True">
                            </asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Cuenta Contable:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCuentaConta" runat="server" AutoPostBack="True" OnTextChanged="txtCuentaConta_TextChanged" CssClass="col-4"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtCuentaConta_FilteredTextBoxExtender1" FilterType="Numbers"
                                runat="server" TargetControlID="txtCuentaConta" Enabled="True">
                            </asp:FilteredTextBoxExtender>

                            <asp:Button ID="btnCargaCuentas" runat="server" CssClass="botonesAbrePopUp" OnClick="btnCargaCuentas_Click" Text="..." />
                            <br />
                            <asp:Label ID="lblNomCuenta" runat="server"></asp:Label>
                            <asp:Label ID="lblMenCuenta" runat="server"></asp:Label>

                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado"
                                TargetControlID="btnCargaCuentas">
                            </asp:ModalPopupExtender>
                            <input id="Hidden1" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="D/C:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlDebitoCredito" CssClass="col-4" runat="server" AutoPostBack="True">
                                <asp:ListItem Value="D">Débito</asp:ListItem>
                                <asp:ListItem Value="C">Crédito</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label10" runat="server" Text="Nro. Linea:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNumLinea" runat="server" CssClass="col-2 txt-align-right"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtNumLinea_FilteredTextBoxExtender1" FilterType="Numbers"
                                runat="server" TargetControlID="txtNumLinea" Enabled="True">
                            </asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label11" runat="server" Text="Cod. Proc. Recla.Ven. a Vigen.:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodProRecla" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlDescProcContable" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlDescProcContable_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                        <div class="col-3 caja">
                            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" CssClass="col-10" />
                        </div>
                    </div>
                </div>

                <div class="col-7 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label5" runat="server" Text="Lista Configuración Contable" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollPagosCred" onscroll="saveScrollPosPagosCred();" class="tablaFija" style="height: 250px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdPagosCred" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnRowCommand="grdPagosCred_RowCommand" EmptyDataText="No hay Datos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Concepto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblConceptoGRDPAGCRED" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"COM_CONCEPTO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Grupo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodGrupoGRDPAGCRED" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_GRUPO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Est. Cartera">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEstCarteraGRDPAGCRED" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ESTADO_CARTERA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Transa.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodTransaGRDPAGCRED" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_TRANSACCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Campo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodCampoGRDPAGCRED" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_CAMPO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Des. Campo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDesCampoGRDPAGCRED" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DESCRIPCION_CAMPO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cuenta Conta.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCuentaContaGRDPAGCRED" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CUENTA_CONTABLE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="D/C">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDebCredGRDPAGCRED" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DEBITO_CREDITO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# Línea">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumLineaGRDPAGCRED" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NUMERO_LINEA_CONTA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Pro. Recla.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodProReclaGRDPAGCRED" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CODIGO_PROCESO_RECLA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                    <div style="display: none">
                        <asp:Label ID="lblCodCampo" runat="server" Visible="False"></asp:Label>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 10px">
                        <asp:Label ID="Label13" runat="server" Text="Detalle Contabilización de Proceso Contable" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel2" runat="server" CssClass="tablaFija" Height="160px" ScrollBars="Vertical">
                            <asp:GridView ID="grdDetProCont" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" EmptyDataText="No hay datos...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Reingreso">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReingreso" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_REINGRESO") %>'></asp:Label>
                                        </ItemTemplate>
                                        <%--<HeaderStyle Width="70px" />--%></asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cód. Tipo Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodTipoCuenta" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIP_CUE_CODIGO") %>'></asp:Label>
                                        </ItemTemplate>
                                        <%--<HeaderStyle Width="170px" />--%></asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cód. Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodCuenta" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUE_CODIGO") %>'></asp:Label>
                                        </ItemTemplate>
                                        <%--<HeaderStyle Width="100px" />--%></asp:TemplateField>
                                    <asp:TemplateField HeaderText="Concepto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblConceptoDet" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_CONCEPTO") %>'></asp:Label>
                                        </ItemTemplate>
                                        <%--<HeaderStyle Width="300px" />--%></asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cred. Deb.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCredDeb" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_CRE_DEB") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <%--<asp:TemplateField HeaderText="COM_COMPROMISO" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComCompromiso" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_COMPROMISO") %>'></asp:Label>
                                                </ItemTemplate>
                                           </asp:TemplateField>--%>

                                    <%--<asp:TemplateField HeaderText="COM_DEVEN_GA" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComDevenga" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_DEVEN_GA") %>'></asp:Label>
                                                </ItemTemplate>
                                                </asp:TemplateField>--%>

                                    <%--<asp:TemplateField HeaderText="COM_DEVEN_IN" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComDevenIn" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"COM_DEVEN_IN") %>'></asp:Label>
                                                </ItemTemplate>
                                                </asp:TemplateField>--%>

                                    <asp:TemplateField HeaderText="Num. Linea">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumLinea" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NUMERO_LINEA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CODIGO_EMPRESA" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoEmp" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CODIGO_PROC_CONTABLE" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProcCont" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PROC_CONTABLE") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CODIGO_MONEDA" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoMoneda" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MONEDA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <%--<asp:TemplateField HeaderText="PER_CODIGO" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoPeriodo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PER_CODIGO") %>'></asp:Label>
                                                </ItemTemplate>
                                                </asp:TemplateField>--%>

                                    <asp:TemplateField HeaderText="Rango Dias Ini.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDiasIni" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"RANGO_DIAS_INI") %>'></asp:Label>
                                        </ItemTemplate>
                                        <%-- <HeaderStyle Width="150px" />--%></asp:TemplateField>
                                    <asp:TemplateField HeaderText="Rango Dias Fin.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDiasFin" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"RANGO_DIAS_FIN") %>'></asp:Label>
                                        </ItemTemplate>
                                        <%--<HeaderStyle Width="150px" />--%></asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cód. Campo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodCampo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CAMPO") %>'></asp:Label>
                                        </ItemTemplate>
                                        <%--<HeaderStyle Width="100px" />--%></asp:TemplateField>
                                    <%--<asp:ButtonField CommandName="eliminar" Text="Eliminar" >
                                            <ItemStyle ForeColor="Red" />
                                            </asp:ButtonField>--%>
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>

            <div id="pnlListado" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=<%= ddlMoneda.SelectedValue %>&textoretorno=Hidden1"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
