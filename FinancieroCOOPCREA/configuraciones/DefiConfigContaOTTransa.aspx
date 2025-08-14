<%@ Page Language="C#" Title="Definición de Contabilización de Otras Transacciones" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="DefiConfigContaOTTransa.aspx.cs" Inherits="configuraciones_DefiConfigContaOTTransa" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function Cancelari() {
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= cmdCargarCuenta.UniqueID %>", "");
        }

        function Cancelar() {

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
            setScrollPosTransaOT();
            setScrollPosConceptoOT();
            setScrollPosContaUtiliza();
            setScrollPosDetalleConta();
            setScrollPosProcesoConta();
            setScrollPosContaProConta();
        }

        function saveScrollPosTransaOT() {
            try {
                document.getElementById("<%=scrollPosTransaOT.ClientID%>").value = document.getElementById("divScrollTransaOT").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosTransaOT() {
            try {
                document.getElementById("divScrollTransaOT").scrollTop = document.getElementById("<%=scrollPosTransaOT.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/
        function saveScrollPosConceptoOT() {
            try {
                document.getElementById("<%=scrollPosConceptoOT.ClientID%>").value = document.getElementById("divScrollConceptoOT").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosConceptoOT() {
            try {
                document.getElementById("divScrollConceptoOT").scrollTop = document.getElementById("<%=scrollPosConceptoOT.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/
        function saveScrollPosContaUtiliza() {
            try {
                document.getElementById("<%=scrollPosContaUtiliza.ClientID%>").value = document.getElementById("divScrollContaUtiliza").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosContaUtiliza() {
            try {
                document.getElementById("divScrollContaUtiliza").scrollTop = document.getElementById("<%=scrollPosContaUtiliza.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/
        function saveScrollPosDetalleConta() {
            try {
                document.getElementById("<%=scrollPosDetalleConta.ClientID%>").value = document.getElementById("divScrollDetalleConta").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalleConta() {
            try {
                document.getElementById("divScrollDetalleConta").scrollTop = document.getElementById("<%=scrollPosDetalleConta.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/

        /******************************************/
        function saveScrollPosProcesoConta() {
            try {
                document.getElementById("<%=scrollPosProcesoConta.ClientID%>").value = document.getElementById("divScrollProcesoConta").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosProcesoConta() {
            try {
                document.getElementById("divScrollProcesoConta").scrollTop = document.getElementById("<%=scrollPosProcesoConta.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /*****************************************/

        /******************************************/
        function saveScrollPosContaProConta() {
            try {
                document.getElementById("<%=scrollPosContaProConta.ClientID%>").value = document.getElementById("divScrollContaProConta").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosContaProConta() {
            try {
                document.getElementById("divScrollContaProConta").scrollTop = document.getElementById("<%=scrollPosContaProConta.ClientID%>").value;
            }
            catch (ex1) { };
        }

    </script>
    <input type="hidden" id="scrollPosTransaOT" name="scrollPosTransaOT" value="0" runat="server" />
    <input type="hidden" id="scrollPosConceptoOT" name="scrollPosConceptoOT" value="0" runat="server" />
    <input type="hidden" id="scrollPosContaUtiliza" name="scrollPosContaUtiliza" value="0" runat="server" />
    <input type="hidden" id="scrollPosDetalleConta" name="scrollPosDetalleConta" value="0" runat="server" />
    <input type="hidden" id="scrollPosProcesoConta" name="scrollPosProcesoConta" value="0" runat="server" />
    <input type="hidden" id="scrollPosContaProConta" name="scrollPosContaProConta" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <asp:TabContainer ID="TabContainer2" Font-Size="9px" runat="server" ActiveTabIndex="2" Height="450px"
                Width="100%" CssClass="tabs flex flex-wrap col-10">
                <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Transacciones y Conceptos">
                    <ContentTemplate>
                        <div class="col-10 flex flex-wrap" style="display: none">
                            <div class="col-1">
                                <asp:Label ID="Label28" runat="server" Text="Moneda:"></asp:Label>
                            </div>
                            <div class="col-2">
                                <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="True" CssClass="col-10" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div>
                                <asp:Label ID="lblCodOtrTransa" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblCodConceptoOT" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblCodContaUtiliza" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-items-center">
                            <div class="col-5 caja">
                                <div class="col-10">
                                    <asp:Label ID="Label12" runat="server" Text="Transacciones" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10">
                                    <div id="divScrollTransaOT" onscroll="saveScrollPosTransaOT();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdOtrasTransacciones" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnSelectedIndexChanged="grdOtrasTransacciones_SelectedIndexChanged" EmptyDataText="No hay Registro de Transacciones...">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod. Transac.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodOtrTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_OT_TRANSACCION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Desc. Transac.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescOtrTransaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="D/C">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDebCredGRDOTRTRANSA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DEB_CRE") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />
                                            </Columns>
                                            <SelectedRowStyle BackColor="Yellow" />
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnMantenimientoTransaOT" CssClass="col-10" runat="server" Text="Mantenimiento" OnClick="btnMantenimientoTransaOT_Click" />
                                    </div>
                                </div>
                            </div>

                            <div class="col-5 caja">
                                <div class="col-10">
                                    <asp:Label ID="Label1" runat="server" Text="Conceptos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-10">
                                    <div id="divScrollConceptoOT" onscroll="saveScrollPosConceptoOT();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdOtrasTransaConceptos" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No hay Registro de Conceptos..." OnSelectedIndexChanged="grdOtrasTransaConceptos_SelectedIndexChanged">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Cod. Concepto">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CONCEPTO_OT") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Desc. Concepto.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Afecta Caja">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAfecCajaOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"AFECTA_CAJA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Contabiliza">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblContaOtrTransacConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CONTABILIZA") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />

                                            </Columns>
                                            <SelectedRowStyle BackColor="Yellow" />
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                    <div class="col-3 caja">
                                        <asp:Button ID="btnMantenimeintoConceptos" CssClass="col-10" runat="server" Text="Mantenimiento" OnClick="btnMantenimeintoConceptos_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 caja flex flex-just-center">
                            <div class="col-5 caja">
                                <div class="col-10">
                                    <asp:Label ID="Label2" runat="server" Text="Contabilidad que Utiliza" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10">
                                    <div id="divScrollContaUtilizaOT" onscroll="saveScrollPosContaUtiliza();" class="tablaFija" style="height: 100px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                        <asp:GridView ID="grdContaUtiliza" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                            EmptyDataText="No hay Datos..." AutoGenerateColumns="False" OnSelectedIndexChanged="grdContaUtiliza_SelectedIndexChanged">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Codigo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodGRDCONTAUTI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDesGRDCONTAUTI" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />

                                            </Columns>
                                            <SelectedRowStyle BackColor="Yellow" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>

                <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Configuración Contabilidad">
                    <ContentTemplate>
                        <div class="col-10">
                            <asp:Panel ID="pnlCabDet" runat="server">
                                <div class="col-10 flex flex-wrap flex-just-center">
                                    <div class="col-5">
                                        <div class="col-10 caja">
                                            <div class="col-10">
                                                <asp:Label ID="Label13" runat="server" Text="Cabecera" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                                <div class="col-1">
                                                    <asp:Label ID="Label3" runat="server" Text="Concepto: "></asp:Label>
                                                </div>
                                                <div class="col-9">
                                                    <asp:TextBox ID="txtConcepto" runat="server" Height="60px" TextMode="MultiLine" CssClass="col-10"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnGuardarOTCab" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarOTCab_Click" />
                                                </div>

                                                <div class="col-2 caja">
                                                    <asp:Button ID="btnEliminarOTCab" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminarOTCab_Click" />
                                                </div>
                                            </div>

                                        </div>

                                        <div class="col-10 caja">
                                            <div class="col-10">
                                                <asp:Label ID="Label8" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                            </div>

                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-1">
                                                    <asp:Label ID="Label43" runat="server" Text="R"></asp:Label>
                                                    <br />
                                                    <asp:CheckBox ID="chkR" CssClass="txt-small" runat="server" />
                                                </div>

                                                <div class="col-3">

                                                    <asp:Label ID="Label39" runat="server" Text="Tipo Cuenta"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCodTipCuenta" runat="server" CssClass="col-2"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlTipoCuenta" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoCuenta_SelectedIndexChanged" CssClass="col-7">
                                                    </asp:DropDownList>

                                                </div>

                                                <div class="col-3">

                                                    <asp:Label ID="Label40" runat="server" Text="Cuenta"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCodCuenta" runat="server" CssClass="col-5" AutoPostBack="True" OnTextChanged="txtCodCuenta_TextChanged"></asp:TextBox>
                                                    <asp:Button ID="btnCargaCuentas" runat="server" CssClass="botonesAbrePopUp" OnClick="btnCargaCuentas_Click" Text="..." />
                                                    <br />
                                                    <asp:Label ID="lblNomCuenta" CssClass="col-10" runat="server"></asp:Label>

                                                    <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                                                        BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel" Drag="true"
                                                        OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                                        OnOkScript="NewExpanseOkay();" PopupControlID="pnlListado"
                                                        TargetControlID="btnCargaCuentas">
                                                    </asp:ModalPopupExtender>
                                                    <input id="Hidden1" type="hidden" />
                                                    <asp:Label ID="lblMenCuenta" runat="server"></asp:Label>

                                                </div>
                                                <div class="col-3">

                                                    <asp:Label ID="Label41" runat="server" Text="Concepto"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtConceptoDet" CssClass="col-10" runat="server"></asp:TextBox>

                                                </div>
                                            </div>

                                            <div class="col-10 flex flex-wrap">
                                                <div class="col-1">
                                                    <asp:Label ID="Label4" runat="server" Text="D/C"></asp:Label>
                                                    <br />
                                                    <asp:DropDownList ID="ddlDCDetalle" runat="server" AutoPostBack="True" CssClass="col-9">
                                                        <asp:ListItem>D</asp:ListItem>
                                                        <asp:ListItem>C</asp:ListItem>
                                                    </asp:DropDownList>


                                                </div>
                                                <div class="col-1">
                                                    <asp:Label ID="Label5" runat="server" Text="C"></asp:Label>
                                                    <br />
                                                    <asp:CheckBox ID="chkC" runat="server" />

                                                </div>

                                                <div class="col-1">
                                                    <asp:Label ID="Label6" runat="server" Text="DG"></asp:Label>
                                                    <br />
                                                    <asp:CheckBox ID="chkDG" runat="server" />

                                                </div>
                                                <div class="col-1">
                                                    <asp:Label ID="Label7" runat="server" Text="DI"></asp:Label>
                                                    <br />
                                                    <asp:CheckBox ID="chkDI" runat="server" />
                                                </div>

                                                <div class="col-3">
                                                    <asp:Label ID="Label42" runat="server" Text="Cod Campo"></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCodCampo" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                                                    <asp:DropDownList ID="ddlCodCampo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCodCampo_SelectedIndexChanged" CssClass="col-7">
                                                    </asp:DropDownList>


                                                </div>
                                                <div class="col-2 caja">

                                                    <asp:Button ID="btnAgregarDet" runat="server" OnClick="btnAgregarDet_Click" Text="Agregar" CssClass="col-10" />
                                                    <asp:Label ID="lblNewMod" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="lblNumGrid" runat="server" Visible="False"></asp:Label>

                                                </div>
                                            </div>

                                            <div class="col-10">
                                                <div id="divScrollDetalleConta" onscroll="saveScrollPosDetalleConta();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                    <asp:GridView ID="grdDetalleConta" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                                        AutoGenerateColumns="False" OnRowCommand="grdDetalleConta_RowCommand" EmptyDataText="No hay Datos...">
                                                        <Columns>

                                                            <asp:TemplateField HeaderText="R">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblReingresoRGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_REINGRESO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="TC">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodTipCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIP_CUE_CODIGO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Left" />
                                                            </asp:TemplateField>

                                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="T. C. Descripción">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblTipCuentaDesGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIP_CUE_DESCRIPCION")%> '></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Left" />
                                                            </asp:TemplateField>


                                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Cuenta">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodCueContGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUE_CODIGO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Left" />
                                                            </asp:TemplateField>

                                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Cuenta Descripción">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNomCuetaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUE_DESCRIPCION")%> '></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Left" />
                                                            </asp:TemplateField>

                                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Concepto">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblConceptoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_CONCEPTO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Left" />
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="D/C">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDevCredGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_CRE_DEB")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="C">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCompromisoCGRS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_COMPROMISO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="DG">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDevenGACGRS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_DEVEN_GA")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="DI">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDevenINGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_DEVEN_IN")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod. Campo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodCampoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_CAMPO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar">

                                                                <ItemStyle ForeColor="Red" />
                                                            </asp:ButtonField>

                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-5">
                                        <asp:Panel ID="pnlProConta" CssClass="col-10 flex flex-wrap" runat="server">
                                            <div class="col-10 caja">
                                                <div class="col-10 flex flex-just-center">
                                                    <asp:Label ID="Label9" runat="server" Text="Procesos Contables" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10 flex flex-wrap">
                                                    <div class="col-6">
                                                        <asp:Label ID="Label36" runat="server" Text="Des. Proc. Conta:"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtCodDescProcConta" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlDescProcContable" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlDescProcContable_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                    </div>

                                                    <div class="col-2 caja">
                                                        <asp:Button ID="btnGuardarProContaOT" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardarProContaOT_Click" />
                                                    </div>

                                                    <div class="col-2 caja">
                                                        <asp:Button ID="btnEliminarProContaOT" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminarProContaOT_Click" />
                                                    </div>
                                                </div>

                                                <div class="col-10">
                                                    <div id="divScrollProcesoConta" onscroll="saveScrollPosProcesoConta();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                        <asp:GridView ID="grdProcesosConta" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                                                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" EmptyDataText="No hay Datos de Procesos Contables..." OnRowCommand="grdProcesosConta_RowCommand">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Código">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCodProcContGRDPROCONTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_PROC_CONTABLE") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Descripción">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDescripGRDPROCONTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION_PROC_CONTABLE") %>'></asp:Label>
                                                                        <%--DESCRIPCION--%>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Tipo">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTipoGRDPROCONTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Tipo Des.">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTipoDesGRDPROCONTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_DESCRIPCION") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                                            </Columns>
                                                            <SelectedRowStyle BackColor="Yellow" />
                                                        </asp:GridView>
                                                    </div>
                                                </div>

                                                <div style="display: none">
                                                    <asp:Label ID="lblCodProConta" runat="server" Visible="False"></asp:Label>

                                                    <asp:Label ID="lblAccionConta" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="lblAccionProConta" runat="server" Visible="False"></asp:Label>
                                                    <asp:Label ID="lblEliminaProConta" runat="server" Visible="False"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-10 caja">
                                                <div class="col-10 flex flex-just-center">
                                                    <asp:Label ID="Label10" runat="server" Text="Contabilización del Proceso Contable" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                                </div>

                                                <div class="col-10 flex flex-wrap">
                                                    <div class="col-6">
                                                        <asp:Label ID="Label33" runat="server" Text="T. DOC."></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtCodTipDocConta" runat="server" CssClass="col-2"></asp:TextBox>
                                                        <asp:TextBox ID="txtTipDesConConta" runat="server" CssClass="col-7"></asp:TextBox>
                                                    </div>

                                                    <div class="col-2">
                                                        <asp:Label ID="Label34" runat="server" Text="Periodo"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtPeriodoConta" runat="server" CssClass="col-9"></asp:TextBox>
                                                    </div>

                                                    <div class="col-2">
                                                        <asp:Label ID="Label35" runat="server" Text="Estado"></asp:Label>
                                                        <br />
                                                        <asp:TextBox ID="txtEstadoConta" runat="server" Width="60px"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-10" style="margin-top:5px">
                                                    <div id="divScrollContaProConta" onscroll="saveScrollPosContaProConta();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                                        <asp:GridView ID="grdContabilizaProConta" runat="server" CssClass="table" Width="100%"
                                                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" AutoGenerateColumns="False" EmptyDataText="No hay Datos...">
                                                            <Columns>

                                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="T.C.">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCodTipCueGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIP_CUE_CODIGO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                </asp:TemplateField>

                                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="T.C. Des.">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblNomTipCuetaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIP_CUE_DESCRIPCION")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                </asp:TemplateField>


                                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Cuenta">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCodCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUE_CODIGO")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                </asp:TemplateField>

                                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Cuenta Des.">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblNomCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUE_DESCRIPCION")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" />
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="D/C">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDCContaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "COM_CRE_DEB")%> '></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </div>
                                </div>

                                <div class="col-10" style="display: none">
                                    <asp:Button ID="cmdCargarCuenta" runat="server" Text="Cargar Cuenta" Style="display: none;" OnClick="cmdCargarCuenta_Click" />
                                </div>
                            </asp:Panel>
                        </div>
                    </ContentTemplate>
                </asp:TabPanel>
            </asp:TabContainer>

            <asp:Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none" />
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            </div>


            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>

            <div id="pnlListado" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="listadoPlanCuentas.aspx?tipoCuenta=<%= txtCodTipCuenta.Text %>&codigomoneda=<%= ddlMoneda.SelectedValue %>&textoretorno=Hidden1"
                    style="height: 500px; width: 900px;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
