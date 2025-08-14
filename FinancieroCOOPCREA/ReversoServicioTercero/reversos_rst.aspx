<%@ Page Language="C#" Title="REVERSOS DE RECAUDACIONES" EnableEventValidation="false" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="~/ReversoServicioTercero/reversos_rst.aspx.cs" Inherits="ReversoServicioTercero_reversos_rst" UICulture="es" Culture="ex-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="36000"></asp:ScriptManager>


    <script type="text/javascript">


        function check(e) {
            tecla = (document.all) ? e.keyCode : e.which;

            //Tecla de retroceso para borrar, siempre la permite
            if (tecla == 8) {
                return true;
            }

            // Patrón de entrada, en este caso solo acepta numeros y letras
            patron = /[A-Za-z0-9 ]/;
            tecla_final = String.fromCharCode(tecla);
            return patron.test(tecla_final);
        }

        function letras(e) {
            tecla = (document.all) ? e.keyCode : e.which;

            //Tecla de retroceso para borrar, siempre la permite
            if (tecla == 8) {
                return true;
            }

            // Patrón de entrada, en este caso solo acepta numeros y letras
            patron = /[A-Za-z ]/;
            tecla_final = String.fromCharCode(tecla);
            return patron.test(tecla_final);
        }

    </script>


   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />

        <div class="col-10 flex flex-just-center flex-align-content-center" >

                    <asp:Label ID="Label1" runat="server" Text="REVERSOS SERVICIOS DE TERCEROS" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-just-center flex-align-content-center" >

                <div class="col-4 caja" style="style="text-align: right; padding-right: 3%;">

                    <table>
                        <tr>
                            <td>
                                <asp:Label ID="lblUsrReverso" CssClass="fa-text-width: 50%">Usuario: </asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlUsuarioReverso" runat="server" AutoPostBack="true" Style="width: 100%;" CssClass="chzn-select input" OnSelectedIndexChanged="ddlUsuarioReverso_SelectedIndexChanged"></asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblBqdTransaccion">Busqueda Transaccion: </asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlBqdTransaccion" runat="server" AutoPostBack="true" Style="width: 100%;" CssClass="chzn-select input" OnSelectedIndexChanged="ddlBqdTransaccion_SelectedIndexChanged"></asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="txtBqdTransaccion">Código: </asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtReferencia" CssClass="col-8" runat="server" style="width: 100%; margin-right:10%;"  ></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>

                            </td>
                            <td class="col-6" style="margin: auto;padding-top:20px;padding-bottom: 10px;">
                                <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="col-4 flex-align-content-center" OnClick="btnConsultar_Click"/>
                                <asp:Button ID="btnNuevo" runat="server" Text="Nueva Busqueda" CssClass="col-4 flex-align-content-center" OnClick="btnNuevo_Click"/>
                            </td>
                        </tr>
                    </table>




                </div>
            </div>

            <div>

                <div style="display: none">
                                <asp:Label ID="lblURL" runat="server"></asp:Label>
                                <asp:Label ID="lblAdquiriente" runat="server"></asp:Label>
                                <asp:Label ID="lblterminal" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoTRXComisionOT" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoProdReverso" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoTransaReverso" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoConceptoReverso" runat="server"></asp:Label>
                                <asp:Label ID="lblCuentaDeposito" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoUsuarioTrx" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoSucursalTrx" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoAgenciaTrx" runat="server"></asp:Label>
                                <asp:Label ID="lblCodigoReverso" runat="server"></asp:Label>

                                <asp:Label ID="lblCodigoEntidad" runat="server"></asp:Label>
                                <asp:Label ID="lblSecuenciaPago" runat="server"></asp:Label>
                                <asp:Label ID="lblTotalPagar" runat="server"></asp:Label>
                                <asp:Label ID="lblNombrePropietario" runat="server"></asp:Label>
                                <asp:Label ID="lblIdentificacionPropietario" runat="server"></asp:Label>
                                <asp:Label ID="lblReferebciaGRDDETPAG" runat="server"></asp:Label>
                                <asp:Label ID="lblTipoPago" runat="server"></asp:Label>
                                <asp:Label ID="lblNroCuenta" runat="server"></asp:Label>
                        </div>


                 <div id="divScrollPagos" onscroll="saveScrollPosPagos();" class="tablaFija" style="height: 370px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                    <asp:GridView ID="grdSDTDATOS" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                        HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro."
                        OnRowCommand="grdSDTDATOS_RowCommand">
                        <Columns>

                            <asp:TemplateField HeaderText="FECHA Y HORA">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaHora" Text='<%# Bind ("fecha") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="NOMBRE TITULA DE LA PLANILLA">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombreTitular" Text='<%# Bind ("propietarioDeuda") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CODIGO DEL SERVICIO">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoServicio" Text='<%# Bind ("codigoServicio") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SERVICIO CANCELADO">
                                <ItemTemplate>
                                    <asp:Label ID="lblServicioCancelado" Text='<%# Bind ("descripcionServicio") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="VALOR CANCELADO">
                                <ItemTemplate>
                                    <asp:Label ID="lblValorCancelado" Text='<%# Bind ("valorCancelado") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                                <asp:ButtonField CommandName="reversar" Text="Reversar">
                                    <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                    <ItemStyle ForeColor="#000066" />
                                </asp:ButtonField>


                             <asp:TemplateField HeaderText="ENTIDAD" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblEntidad" Text='<%# Bind ("entidad") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SECUENCIA PAGO" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblSecuenciaPago" Text='<%# Bind ("secuenciaPago") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ID PROPIETARIO" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblIdPropietario" Text='<%# Bind ("idPropietario") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SERV PAGO AGIL" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblServPagoAgil" Text='<%# Bind ("servPagoAgil") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="TIPO PAGO" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lbltppago" Text='<%# Bind ("tipoPago") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="NUMERO CUENTA" Visible="true">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroCuenta" Text='<%# Bind ("numeroCuenta") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>

        <asp:Panel ID="pnlDetallePago" runat="server" CssClass="modal" Style="display: none" >
            <div id="Div5" runat="server" class="modal-container col-8">
            <div class="modal-header">
                <h2>DETALLE PAGOS</h2>
                <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
            </div>

            <div class="modal-content">
                <div style="display: none">
                        <asp:Label ID="Label2" runat="server"></asp:Label>
                        <asp:Label ID="Label3" runat="server"></asp:Label>
                        <asp:Label ID="Label4" runat="server"></asp:Label>
                        <asp:Label ID="Label5" runat="server"></asp:Label>
                        <asp:Label ID="Label6" runat="server"></asp:Label>
                        <asp:Label ID="Label7" runat="server"></asp:Label>
                        <asp:Label ID="Label8" runat="server"></asp:Label>
                        <asp:Label ID="Label9" runat="server"></asp:Label>
                        <asp:Label ID="Label10" runat="server"></asp:Label>
                        <asp:Label ID="Label11" runat="server"></asp:Label>
                        <asp:Label ID="Label12" runat="server"></asp:Label>
                        <asp:Label ID="Label13" runat="server"></asp:Label>
                        <asp:Label ID="Label14" runat="server"></asp:Label>
                </div>

                <div class="col-10 flex flex-wrap">

                    <div class="col-4 caja">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label26" runat="server" Text="Información del Contribuyente" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label27" runat="server" Text="Identificación/Clave Catastral:"></asp:Label>
                            </div>
                            <div class="col-5">
                                <asp:TextBox ID="txtIdentificacion" CssClass="col-7" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-2 caja">
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label28" runat="server" Text="Contribuyente:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:Label ID="lblNombreContribuyente" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label29" runat="server" Text="Identificación:"></asp:Label>
                            </div>
                            <div class="col-8">
                                <asp:Label ID="lblIdentificacionContribuyente" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label30" runat="server" Text="Código:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:Label ID="lblCodigoSocio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" runat="server"></asp:Label>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="Label31" runat="server" Text="Es Socio:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:DropDownList ID="ddlSocio" Enabled="false" runat="server">
                                    <asp:ListItem Selected="True" Value="0">---</asp:ListItem>
                                    <asp:ListItem Value="N">NO</asp:ListItem>
                                    <asp:ListItem Value="S">SI</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label37" runat="server" Text="Teléfono:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:TextBox ID="txtTelefono" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-2">
                                <asp:Label ID="Label38" runat="server" Text="E-mail:"></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:TextBox ID="txtEmail" CssClass="col-9" Enabled="false" runat="server"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap">
                            <div class="col-10 caja" style="margin-top: 10px">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                                    <asp:Label ID="Label39" runat="server" Text="Persona que Realiza la Transacción" Font-Bold="true" ForeColor="#000066" CssClass="txt-medium"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label40" runat="server" Text="Nombre"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtNombrePerRealTRX" CssClass="col-9" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label41" runat="server" Text="Cédula:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtIDPersonaRealiTRX" CssClass="col-5" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div id="div2" runat="server" class="col-10 flex flex-wrap flex-align-content-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label42" runat="server" Text="Observaciones:"></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtObservaciones" CssClass="col-9" TextMode="MultiLine" Height="50px" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 flex" style="margin-top: 5px">
                                <asp:Label ID="lblMensajes" runat="server" Font-Bold="true"></asp:Label>
                        </div>

                        <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                            <div class="col-3 caja">
                                <asp:Button ID="btnAnularPago" runat="server" Text="Anular Pago" OnClientClick="this.disabled = true ; this.value='Anulando...';" UseSubmitBehavior="false" CssClass="col-10 bg-desire" OnClick="btnAnularPago_Click"/>
                            </div>
                        </div>

                        <div class="col-10 caja flex flex-wrap flex-align-content-center flex-just-center" style="margin-top: 5px">
                            <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                        </div>
                    </div>

                    <input id="claves" runat="server" value="" style="display: none" />

                    <input id="ClaveCatastralGRD" runat="server" value="" style="display: none" />
                    <input id="CodigoRubroGRD" runat="server" value="" style="display: none" />

                    <div class="col-6 caja">
                            <div id="divRubros" onscroll="saveScrollPostRubros();" class="col-10" style="overflow-y: scroll; height: 260px">
                                <asp:GridView ID="grdDetallePagos" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha encontrado ninguna registro..."
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" CssClass="table" Width="100%">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Clave">
                                            <ItemTemplate>
                                                <asp:Label ID="lblClaveCatastralGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("referencia") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Rubro">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionRubroGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("descripcion") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("fecha_pago") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descuento">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescuentoGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("descuento") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Multa">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMultaGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("multa") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="IVA">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIvaGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("iva") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="TOTAL">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("valor_adeudado") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="SOLICITUD">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSolicitudIDGRDDETPAG" runat="server" ReadOnly="true" Text='<%# Eval("solicitud_id") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue"></HeaderStyle>
                                </asp:GridView>
                            </div>

                            <div class="col-10 flex flex-wrap" style="margin-top: 10px">
                                <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                    <asp:Label ID="Label36" runat="server" Text="TOTALES" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                                </div>
                                <div class="col-5 caja">
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <div class="col-10">
                                            <asp:Label ID="Label43" runat="server" Text="Total Rubros"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtTotalRubros" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <div class="col-10">
                                            <asp:Label ID="Label44" runat="server" Text="Comisión"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtValorComision" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-5 caja">
                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                                        <div class="col-10">
                                            <asp:Label ID="Label45" runat="server" Text="Total a Pagar"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtTotalPagar" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                        <div class="col-10">
                                            <asp:Label ID="Label46" runat="server" Text="Valor Recibido"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtValorRecibido" CssClass="col-7 txt-align-right" Enabled="false" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div>
            <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
        </div>
    </asp:Panel>

        <asp:LinkButton ID="LinkButton10" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkExc"
                PopupControlID="pnlDetallePago"
                TargetControlID="LinkButton10">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkExc" value="Done" type="button" />
            </div>


    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
