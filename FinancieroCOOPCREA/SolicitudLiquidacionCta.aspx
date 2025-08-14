<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SolicitudLiquidacionCta.aspx.cs" Inherits="SolicitudLiquidacionCta" UICulture="es" Culture="es-MX"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        /*
        function NewExpanseOkay() {
            document.getElementById('<=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<= Button1.UniqueID %>", "");
        }

        function NewExpanseOkay1() {

        }

        function Cancelar() {
            document.getElementById('<=txtNumeroCuenta.ClientID %>').value = "";
            __doPostBack("<= Button1.UniqueID %>", "");
        }

        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hidden1').value = me;
            window.parent.document.getElementById('btnOkay').click();
        }

        function cancel() {
            window.parent.document.getElementById('btnCancel1').click();
        }
        */

        document.onkeypress = KeyPressed;

        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {

            document.getElementById('<%= txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelari() {
            document.getElementById('<%= txtCodigoSocio.ClientID %>').value = "";

        }



         <%--////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ///////CODIGO AGREGADO ME PERMITE LIMPIAR LAS CAJAS DE TEXTO Y GRILLAS/////////
        ///////////////////////////////////////////////////////////////////////////////--%>
        function limpiar() {
            document.getElementById('<%=txtNombreCuenta.ClientID%>').value = '';

            document.getElementById('<%=tabla1.ClientID%>').style.display = 'none';
            document.getElementById('<%=tabla2.ClientID %>').style.display = 'none';
            document.getElementById('<%=tab3.ClientID%>').style.display = 'none';
            document.getElementById('<%=tab4.ClientID%>').style.display = 'none';

        }
        <%--////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////--%>

        function CargarDatos() {
            if (document.getElementById('<%=txtCodigoSocio.ClientID %>').value != '')
                __doPostBack("<%= Button1.UniqueID %>", "");

        }



    </script>
    <style type="text/css">
        .dontShow {display: none;}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>

<uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        
    <ContentTemplate>

    <div id="Div1" style="display: none; width: 100%; height: 100vh;">

        <iframe id="Iframe4"
            frameborder="0"
            src="ListadoSocioPopupIngre.aspx?tipo=1"
            style="width: 100%; height: 100vh;"
            scrolling="auto"></iframe>

    </div>

    <fieldset class="col-10">
        <legend>Datos del Socio</legend>
                
        <div class="col-10 flex flex-just-s-between flex-wrap">
            <div class="flex flex-align-items-center" style="margin-right: 7px; margin-bottom: 8px;">
                <p style="margin-right: 5px;">Socio:</p>
                <asp:TextBox ID="txtCodigoSocio" style="margin-right: 5px;" runat="server" Width="60px" CssClass="configuracionControles" AutoPostBack="True" onClick="limpiar();" OnBlur="CargarDatos()" Enabled="False"></asp:TextBox>
                <asp:FilteredTextBoxExtender ID="txtCodigoSocio_FilteredTextBoxExtender" FilterType="Numbers"
                    runat="server" TargetControlID="txtCodigoSocio">
                </asp:FilteredTextBoxExtender>
                <asp:Label ID="lblCodigoSocio" runat="server" Visible="False"></asp:Label>
                <asp:TextBox ID="txtNombreCuenta" runat="server" Width="200px" style="margin-right: 5px;" CssClass="configuracionControles" ReadOnly="True"></asp:TextBox>
                <asp:LinkButton ID="lnkSocio" runat="server" CssClass="fa fa-ellipsis-v txt-big color-blue-grey" style="text-decoration: none;"></asp:LinkButton>

                <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                    CancelControlID="btnCanceli" OkControlID="btnOkayi"
                    PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                    TargetControlID="lnkSocio">
                </asp:ModalPopupExtender>

                <div class="popup_Buttons" style="display: none">
                    <input id="btnOkay_1" value="Done" type="button" />
                    <input id="btnCancel_1" value="Cancel" type="button" />
                    <input id="btnCanceli" value="Cancel" type="button" />
                    <input id="btnOkayi" value="Cancel" type="button" />
                </div>
                <input id="Hiddeni" type="hidden" />
                <input id="Nombre" type="hidden" />
            </div>

            <div class="flex flex-align-items-center" style="margin-right: 7px; margin-bottom: 8px;">
                <p style="margin-right: 5px;">Cedula:</p>
                <asp:TextBox ID="txtCedula" runat="server" ReadOnly="True" Width="90px"></asp:TextBox>
            </div>

            <div class="flex flex-align-items-center" style="margin-right: 7px; margin-bottom: 8px;">
                <p style="margin-right: 5px;">Moneda:</p>
                <asp:TextBox ID="txtMoneda0" runat="server" Width="35px" style="margin-right: 4px;" AutoPostBack="True" OnTextChanged="txtMoneda0_TextChanged" CssClass="configuracionControles" ReadOnly="True"></asp:TextBox>
                <asp:FilteredTextBoxExtender ID="txtMoneda0_FilteredTextBoxExtender" runat="server" TargetControlID="txtMoneda0" FilterType="Numbers">
                </asp:FilteredTextBoxExtender>
                <asp:DropDownList ID="cmbMoneda" runat="server" Width="110px" AutoPostBack="True" OnTextChanged="cmbMoneda_TextChanged" CssClass="configuracionControles"></asp:DropDownList>
                <asp:TextBox ID="oculto" runat="server" Visible="false" Text="1"></asp:TextBox>
            </div>

            <div class="flex flex-align-items-center" style="margin-right: 7px; margin-bottom: 8px;">
                <p style="margin-right: 5px;">Sucursal:</p>
                <asp:TextBox ID="txtCodSucursal" runat="server" Width="40px" ReadOnly="True" style="margin-right: 4px;"></asp:TextBox>
                <asp:TextBox ID="txtNomSucursal" runat="server" ReadOnly="True"></asp:TextBox>
            </div>

            <div class="flex flex-align-items-center" style="margin-right: 7px; margin-bottom: 8px;">
                <p style="margin-right: 5px;">Agencia:</p>
                <asp:TextBox ID="txtCodAgencia" runat="server" Width="40px" ReadOnly="True" style="margin-right: 4px;"></asp:TextBox>
                <input id="Hidden1" type="hidden" />
                <asp:TextBox ID="txtNomAgencia" runat="server" ReadOnly="True"></asp:TextBox>
            </div>

            <div class="flex flex-align-items-center" style="margin-right: 7px; margin-bottom: 8px;">
                <p style="margin-right: 5px;">Motivo de Salida:</p>
                <asp:DropDownList ID="ddlMotivos" runat="server" Width="160px" AutoPostBack="True" OnSelectedIndexChanged="ddlMotivos_SelectedIndexChanged">
                    <asp:ListItem Value="1">Fallecimiento</asp:ListItem>
                    <asp:ListItem Value="2">Mal Servicio</asp:ListItem>
                    <asp:ListItem Value="3">Necesidad Económica</asp:ListItem>
                    <asp:ListItem Value="4">Pago de Deudas</asp:ListItem>
                    <asp:ListItem Value="5">Otros</asp:ListItem>
                </asp:DropDownList>
                <asp:Label ID="Label6" runat="server" Text=""></asp:Label>

                <p Visible="false" runat="server" id="lblOtroMot" style="margin-left: 10px; margin-right: 5px;">Otro Motivo:</p>
                <asp:TextBox ID="txtMotivosalida" runat="server" CssClass="configuracionControles" Width="400px" Height="40px" TextMode="MultiLine" Visible="False">Por motivo:</asp:TextBox>

                <p Visible="false" runat="server" id="lblNombreSolicitante" style="margin-left: 10px; margin-right: 5px;">Nombre Completo Solicitante:</p>
                <asp:TextBox ID="txtNombreSoli" runat="server" CssClass="configuracionControles" Width="400px" Height="40px" TextMode="MultiLine" Visible="False"></asp:TextBox>

                <p Visible="false" runat="server" id="lblCedulaSolicitante" style="margin-left: 10px; margin-right: 5px;">Cédula Solicitante:</p>
                <asp:TextBox ID="txtCedulaSoli" runat="server" CssClass="configuracionControles" Width="400px" Height="40px" TextMode="MultiLine" Visible="False"></asp:TextBox>

            </div>

            <div>
                <asp:Label ID="lblNroCuentaAhorroVista" runat="server" Visible="False"></asp:Label>
            </div>

            <div>
                <asp:Label ID="lblNroCuentaCertificados" runat="server" Visible="False"></asp:Label>
            </div>

            <div>
                <asp:Label ID="lblValorCuentaCertficado" runat="server" Visible="False"></asp:Label>
            </div>

            <div>
                <asp:Label ID="lblMensajeria" runat="server" Visible="False"></asp:Label>
            </div>

        </div>

        <div class="flex flex-wrap flex-align-items-center">
            <asp:Button ID="cmdGrabaSoliLiq" runat="server" CssClass="botonesFormularios" style="margin-right: 10px;" Text="Guardar Solicitud" OnClick="cmdGrabaSoliLiq_Click" />
            <asp:Button ID="cmdImpSolicitudPDF" runat="server" CssClass="botonesFormularios" Text="Imp. Solicitud" OnClick="cmdImpSolicitudPDF_Click" Visible="False" />
        </div>

    </fieldset>

    <!--CUENTAS DE AHORROS DEL SOCIO-->
    <div class="col-10" id="tabla1" runat="server">
        <div>
            <asp:Label ID="lblCuentaSo" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblProductoCod" runat="server" Visible="False"></asp:Label>

                <br />

                <asp:Label ID="lblCU" runat="server" Visible="False"></asp:Label>

            <asp:Label ID="lblCodEnviSocio" runat="server" Visible="False"></asp:Label>
        </div>

        <div>
            <asp:LinkButton ID="lnkCuentaCu" runat="server" CssClass="botonesAbrePopUp" Text="Ver Cuenta" Visible="False"></asp:LinkButton>
                <asp:ModalPopupExtender ID="lnkCuentaCu_ModalPopupExtender" runat="server"
                    Drag="true" CancelControlID="btnCancel1"
                    OnOkScript="NewExpanseOkay1();" PopupControlID="vPanel2"
                    TargetControlID="lnkCuentaCu">
                </asp:ModalPopupExtender>

                <asp:Label ID="lbl" runat="server" Visible="False"></asp:Label>
        </div>

        <h2 class="col-10 txt-align-center color-blue-horizon" style="margin: 15px 0;">CUENTAS DE AHORROS DEL SOCIO</h2>

        <asp:Panel ID="Panel5" runat="server" style="max-height: 250px; overflow-x: hidden;" CssClass="col-10 scroll-y">
            <asp:GridView ID="gbPrueba"
                GridLines="None"
                CssClass="table col-10"
                runat="server" AutoGenerateColumns="False" EmptyDataText="No hay Datos que Mostrar..." OnSelectedIndexChanged="gbPrueba_SelectedIndexChanged" >
                <Columns>
                    <asp:BoundField DataField="DESCRIPCION" HeaderText="Producto"></asp:BoundField>
                    <asp:BoundField DataField="DESCRIPCION_MONEDA" HeaderText="Moneda"></asp:BoundField>
                    <asp:BoundField DataField="CUEN_NUMERO_CUENTA" HeaderText="Cuenta"></asp:BoundField>
                    <asp:BoundField DataField="CUEN_SALDO_TOTAL" HeaderText="Saldo Total"></asp:BoundField>
                    <asp:BoundField DataField="CUEN_SALDO_DISP" HeaderText="Saldo Disp"></asp:BoundField>
                    <asp:BoundField DataField="CUEN_SALDO_BLOQUEADO" HeaderText="Saldo Bloq"></asp:BoundField>
                    <asp:BoundField DataField="CODIGO_PRODUCTO" HeaderText="Pro Codigo" />
                    <asp:CommandField ShowSelectButton="false" ControlStyle-CssClass="dontShow" HeaderStyle-CssClass="dontShow" ItemStyle-CssClass="dontShow" SelectText="Seleccionar">
                        <ControlStyle ForeColor="#000099" />
                    </asp:CommandField>
                </Columns>
                <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                <SelectedRowStyle CssClass="filaSeleccionada" BackColor="#FFFF66" />
                <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />

            </asp:GridView>
        </asp:Panel>
    </div>

    <!--CREDITOS CONCEDIDOS AL SOCIO-->
    <div class="col-10" id="tabla2" runat="server">
        <div>
            <asp:Label ID="lblNumCre" runat="server"></asp:Label>
            <asp:Label ID="lblCP" runat="server"></asp:Label>
            <asp:Label ID="lblPC" runat="server"></asp:Label>
        </div>

        <h2 class="col-10 txt-align-center color-blue-horizon" style="margin-bottom: 15px;">CREDITOS CONCEDIDOS AL SOCIO</h2>

        <asp:Panel ID="Panel1" runat="server" style="max-height: 120px;" CssClass="col-10 scroll-y">
            <asp:GridView ID="gvCreConSocio"
                CssClass="col-10 table" runat="server" AutoGenerateColumns="False" OnRowCommand="gvCreConSocio_RowCommand">
                <Columns>
                    <asp:BoundField DataField="DESCRIPCION" HeaderText="Producto"></asp:BoundField>
                    <asp:BoundField DataField="CODIGO_MONEDA" HeaderText="Moneda"></asp:BoundField>
                    <asp:BoundField DataField="NUMERO_CREDITO" HeaderText="# Cred"></asp:BoundField>
                    <asp:BoundField DataField="FECHA_CREDITO" HeaderText="Fec. Cred."></asp:BoundField>
                    <asp:BoundField DataField="MONTO_REAL" HeaderText="Valor Cred."></asp:BoundField>
                    <asp:BoundField DataField="CAPITAL_PORPAG" HeaderText="Saldo Cred."></asp:BoundField>
                    <asp:BoundField DataField="TOT_DIAS_MORA" HeaderText="Dias Mora"></asp:BoundField>
                    <asp:BoundField DataField="ESTADO_CRED" HeaderText="Estado Cred."></asp:BoundField>
                    <asp:BoundField DataField="NUM_CUOTAS" HeaderText="# Cuot"></asp:BoundField>
                    <asp:BoundField DataField="TASA_INTERES" HeaderText="T.I."></asp:BoundField>
                    <asp:BoundField DataField="JUDICIAL" HeaderText="Jud." />
                    <asp:BoundField DataField="COSTO_JUDICIAL" HeaderText="Cos. Jud"></asp:BoundField>
                    <asp:BoundField DataField="NOTIFICACIONES" HeaderText="Notif."></asp:BoundField>
                    <asp:BoundField DataField="GESTION_COBRO" HeaderText="Gest. Co"></asp:BoundField>
                    <asp:TemplateField HeaderText="Datos" Visible="false">
                        <ItemTemplate>
                            <asp:Label ID="lblNumCre1" Text='<%# Eval("NUMERO_CREDITO") %>' Visible="false" runat="server"></asp:Label>
                            <asp:Label ID="lblCodPro" Text='<%# Eval("CODIGO_PRODUCTO") %>' Visible="false" runat="server"></asp:Label>

                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:ButtonField CommandName="PC" Text="PagCred." Visible="false">
                        <ItemStyle ForeColor="#000099" />
                    </asp:ButtonField>
                    <asp:ButtonField CommandName="SC" Text="SoliCred." Visible="false">
                        <ItemStyle ForeColor="#000099" />
                    </asp:ButtonField>
                </Columns>
                <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                <SelectedRowStyle CssClass="filaSeleccionada" BackColor="#FFFF66" />
            </asp:GridView>
        </asp:Panel>
    </div>

    <!--INVERSIONES-->
    <div class="col-10" id="tab3" runat="server">
        <div><asp:Label ID="lblCodcer" runat="server"></asp:Label></div>

        <h2 class="col-10 txt-align-center color-blue-horizon" style="margin-bottom: 15px;">INVERSIONES</h2>

        <asp:Panel ID="Panel3" runat="server" style="max-height: 100px;" CssClass="scroll-y col-10" ScrollBars="Vertical">
            <asp:GridView ID="grdInversiones"
                AutoGenerateColumns="False"
                GridLines="None"
                CssClass="table col-10"
                runat="server" OnSelectedIndexChanged="grdInversiones_SelectedIndexChanged">
                <Columns>
                    <asp:BoundField HeaderText="Cod. Cerdept." DataField="CODIGO_PLAZO"></asp:BoundField>
                    <asp:BoundField HeaderText="Capital" DataField="CAPITAL"></asp:BoundField>
                    <asp:BoundField HeaderText="Interés" DataField="INTERES"></asp:BoundField>
                    <asp:BoundField HeaderText="Plazo Días" DataField="DIASPLAZO"></asp:BoundField>
                    <asp:BoundField HeaderText="Total" DataField="TOTAL"></asp:BoundField>
                    <asp:BoundField HeaderText="Fec. Capta." DataField="FECHA_CAPTACION"></asp:BoundField>
                    <asp:BoundField HeaderText="Fec. Venc." DataField="FECHA_VENCIMIENTO"></asp:BoundField>
                    <asp:CommandField SelectText="Seleccionar" ShowSelectButton="false">
                        <ControlStyle ForeColor="#000099" />
                    </asp:CommandField>
                </Columns>
                <HeaderStyle CssClass="table-header color-white bg-high-blue" />

            </asp:GridView>
        </asp:Panel>
    </div>

    <!--GARANTÍAS DEL SOCIO-->
    <div class="col-10" id="tab4" runat="server">
        <h2 class="col-10 txt-align-center color-blue-horizon" style="margin: 15px 0;">GARANTÍAS DEL SOCIO</h2>

        <asp:Panel ID="Panel4" runat="server" style="max-height: 100px;" CssClass="scroll-y col-10">
            <asp:GridView ID="grdGarantias"
                AutoGenerateColumns="False"
                CssClass="col-10 table"
                runat="server">

                <Columns>
                    <asp:BoundField HeaderText="# Crédito" DataField="NUMERO_CREDITO"></asp:BoundField>
                    <asp:BoundField HeaderText="Fecha Cred." DataField="FECHA_CREDITO"></asp:BoundField>
                    <asp:BoundField HeaderText="Deudor" DataField="CODIGO_SOCIO_DEUDOR"></asp:BoundField>
                    <asp:BoundField HeaderText="Monto Cred." DataField="MONTO_REAL"></asp:BoundField>
                    <asp:BoundField HeaderText="Capital Pag." DataField="CAPITAL_PAGADO"></asp:BoundField>
                    <asp:BoundField HeaderText="Capital Pend." DataField="SALDO_CAPITAL"></asp:BoundField>
                    <asp:BoundField HeaderText="Fec. Prim. Cuota" DataField="FECHA_PRIMERA_CUOTA"></asp:BoundField>
                    <asp:BoundField HeaderText="Dias Mora" DataField="DIAS_MORA"></asp:BoundField>
                    <asp:BoundField HeaderText="Mora" DataField="MORA"></asp:BoundField>

                    <asp:BoundField HeaderText="Estado Cred." DataField="ESTADO_CRED"></asp:BoundField>

                </Columns>
                <HeaderStyle CssClass="table-header color-white bg-high-blue" />

            </asp:GridView>
        </asp:Panel>
    </div>


        <div id="vPanel1" style="display: none;">
            <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=0&producto=<%=1 %>&moneda=<%= txtMoneda0.Text %>&tipopersona=1"
                height="380px" width="900px" scrolling="auto"></iframe>
        </div>
        <div id="vPanel2" style="display: none;">

            <div class="popup_Titlebar" id="PopupHeader">
                <div class="TitlebarLeft">
                    Estado de la Cuenta
                </div>
                <div class="TitlebarRight" onclick="cancel();">
                </div>
            </div>
            <iframe id="Iframe1" frameborder="3" src="estadocuentapopup.aspx?tipo=0&producto=<%=oculto.Text %>&moneda=<%= txtMoneda0.Text %>&tipopersona=1&cuenta=<%=txtCodigoSocio.Text%>"
                height="600px" width="1100px" scrolling="auto"></iframe>
        </div>
        <div class="popup_Buttons" style="display: none">
            <input id="btnOkay" value="Done" type="button" />
            <input id="btnCancel" value="Cancel" type="button" />
            <input id="btnCancel1" value="Cancel" type="button" />
        </div>

    <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click"
        Style="Display: none; height: 26px" />
         </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdImpSolicitudPDF" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

