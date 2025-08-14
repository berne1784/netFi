<%@ Page Language="C#" Title="Distribución Estado Resultados" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="DistribucionEstadoResultados.aspx.cs" Inherits="Contabilidad_DistribucionEstadoResultados" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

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

        function NewExpanseOkayf() {
            document.getElementById('<%=txtNumeroDistribucion.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= txtNumeroDistribucion.UniqueID %>", "");
        }

        function NuevaPestanaContabilidad(sNumComprob, sCodigoSucursal, sPeriodo) {
            if (sNumComprob != "SIN_CONTA") {
                if (sNumComprob.length != 0 && sCodigoSucursal.length != 0 && sPeriodo.length != 0) {
                    window.open('Comprobantes.aspx?valor1=1&NumCompra=' + (sNumComprob) + '&CodSucursal=' + (sCodigoSucursal) + '&Periodo=' + (sPeriodo), '_ blank');
                }
                else {
                    alert("No se puede recuperar el comprobante contable: " + sNumComprob + "de la Sucursal: " + sCodigoSucursal);
                }
            }
            else {
                alert("No se puede cargar el comprobante contable de la susursal seleccionada por que no se encuentra contabilizada.");
            }
        }
    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <!--DATOS CABECERA-->
            <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center caja">
                <div class="col-10 txt-align-center">
                    <asp:Label ID="Label4" runat="server" CssClass="txt-medium" Text="Datos Generales" ForeColor="#000066" Font-Bold="true"></asp:Label>
                </div>
                <div class="col-1">
                    <asp:Label ID="Label1" runat="server" Text="Tipo Documento: "></asp:Label>
                </div>
                <div class="col-2">
                    <asp:TextBox ID="txtTipoDoc" runat="server" CssClass="col-2" AutoPostBack="True" Enabled="false"></asp:TextBox>
                    <asp:DropDownList ID="cmbTipoDoc" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="cmbTipoDoc_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>

                <div class="col-1" style="width: 6%">
                    <asp:Label ID="Label6" runat="server" Text="Concepto: "></asp:Label>
                </div>
                <div class="col-2">
                    <asp:TextBox ID="txtConcepto" runat="server" TextMode="MultiLine" Height="50px" CssClass="col-9"></asp:TextBox>
                </div>

                <div class="col-1">
                    <asp:Label ID="Label8" runat="server" Text="Fecha: "></asp:Label>
                    <br />
                    <asp:TextBox ID="txtFecha" runat="server" CssClass="col-7"></asp:TextBox>
                    <asp:MaskedEditExtender
                        ID="MaskFecha" runat="server" TargetControlID="txtFecha" Mask="99/99/9999" MessageValidatorTip="true"
                        OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                        InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                    <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                    <asp:CalendarExtender ID="txtFecha_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFecha" />
                </div>

                <div class="col-1 txt-align-center">
                    <asp:Label ID="Label2" runat="server" Text="Num.Distribución: "></asp:Label>
                    <br />
                    <asp:Label ID="lblNumeroDistribucion" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    <asp:TextBox ID="txtNumeroDistribucion" runat="server" Style="display: none" AutoPostBack="true" OnTextChanged="txtNumeroDistribucion_TextChanged"></asp:TextBox>
                    <input id="Hiddeni" type="hidden" />
                </div>

                <div class="col-1 txt-align-center">
                    <asp:Label ID="Label9" runat="server" Text="Estado"></asp:Label>
                    <br />
                    <asp:Label ID="lblEstado" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    <asp:Label ID="lblEstadoAUX" runat="server" Style="display: none"></asp:Label>
                </div>

                <div class="col-1 txt-align-center">
                    <asp:Label ID="Label7" runat="server" Text="Est.Contabilidad: "></asp:Label>
                    <br />
                    <asp:LinkButton ID="lnkBtnEstadoConta" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium" OnClick="lnkBtnEstadoConta_Click"></asp:LinkButton>
                    <asp:Label ID="lblEstadoContabilidadAUX" runat="server" Style="display: none"></asp:Label>
                </div>
            </div>

            <!--SUCURSALES Y ESTADO DE RESULTADOS-->
            <div class="col-10 flex flex-wrap" style="margin-top: 5px">

                <!--SUCURSALES-->
                <div class="col-3 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label3" runat="server" Text="Sucursales" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>
                    <div style="width: 100%; height: 262px; overflow-y: scroll" class="tablaFija">
                        <asp:GridView ID="grdSucursales" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table" OnRowCommand="grdSucursales_RowCommand"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No hay Sucursales que Mostrar">
                            <Columns>
                                <asp:TemplateField HeaderText="Código" ItemStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSucursalGRDSUCUR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_sucursal") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sucursal">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSucursalGRDSUCUR" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"descripcion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="%" Visible="true">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPorcentajeGRDSUC" Width="50px" CssClass="txt-align-right" Text='<%#DataBinder.Eval(Container.DataItem,"porc_distribuye") %>' runat="server"></asp:TextBox>%
                                        <asp:FilteredTextBoxExtender ID="txtPorcentajeGRDSUC_FilteredTextBoxExtender1"
                                            ValidChars="." runat="server"
                                            TargetControlID="txtPorcentajeGRDSUC"
                                            FilterType="Custom, Numbers"
                                            Enabled="True">
                                        </asp:FilteredTextBoxExtender>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Asiento Conta.">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkBtnAsientoContaGRDSUCCONTA" CssClass="txt-small" CommandName="contable" runat="server" Text='<%# Eval("comprobante_contable") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <!--ESTADO DE RESULTADOS-->
                <div class="col-7 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label5" runat="server" Text="Estado de Resultados" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center">
                        <div class="caja col-3">

                            <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>

                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />

                        </div>

                        <div class="caja col-3">
                            <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>

                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-4" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton2" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton2" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                        </div>
                        <div class="caja">
                            <asp:Button ID="btnGenerarEstaResult" runat="server" Text="Generar" OnClick="btnGenerarEstaResult_Click" />
                        </div>
                    </div>

                    <div class="col-10">
                        <div class="tablaFija" style="overflow-y: scroll; height: 214px">
                            <asp:GridView ID="grdEstadoResultados" runat="server" CssClass="table" AutoGenerateColumns="false" Width="100%"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                EmptyDataText="No se ha encontrado ningun registro...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cue.Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCuentaCodigoGRDESTRESULT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CUENTA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción" ItemStyle-HorizontalAlign="Left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionCodigoGRDESTRESULT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cue.Grup.Mov." ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCuentaGrupoMoviGRDESTRESULT" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CUE_GRUP_MOV") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="TOTAL" ItemStyle-HorizontalAlign="Right">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalGRDESTRESULT" runat="server" Text='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"TOTAL")).ToString("###,##0.00") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <!--CONTROL BOTONES-->
            <div class="col-10 caja flex flex-wrap flex-just-center" style="margin-top: 5px">
                <div class="caja col-1">
                    <asp:Button ID="btnNuevo" CssClass="col-10" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />
                </div>

                <div class="caja col-1">
                    <asp:Button ID="btnGuadar" CssClass="col-10 bg-high-blue" OnClick="btnGuadar_Click" runat="server" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="false" Text="Guardar" />
                </div>

                <div class="caja col-1">
                    <asp:Button ID="btnEliminar" CssClass="col-10 bg-high-blue" OnClick="btnEliminar_Click" OnClientClick="this.disabled = true ; this.value='Anulando...'" UseSubmitBehavior="false" runat="server" Text="Anular" />
                </div>

                <div class="caja col-1">
                    <asp:Button ID="btnBuscar" CssClass="col-10" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
                </div>

                <div class="caja col-1">
                    <asp:Button ID="btnGenerarConta" OnClick="btnGenerarConta_Click" CssClass="col-10 bg-high-blue" OnClientClick="this.disabled = true ; this.value='Contabilizando...'" UseSubmitBehavior="false" runat="server" Text="Contabilizar" />
                </div>
            </div>

            <asp:LinkButton ID="lnkBuscaDisEstResult" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelB" Drag="true"
                OkControlID="btnOkayB" PopupControlID="pnlBuscarCD"
                TargetControlID="lnkBuscaDisEstResult">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayB" value="Done" type="button" />
                <input id="btnCancelB" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarCD" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
