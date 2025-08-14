<%@ Page Language="C#" Title="Bandeja de Entrega de Premios" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="BandejaEntrgaPremios.aspx.cs" Inherits="Incentivos_BandejaEntrgaPremios" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%= txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            CargarDatosSocio();
        }

        function CargarDatosSocio() {
            __doPostBack("<%= btbBuscaDatosSocio.UniqueID %>", "");
        }

        function cancelB() {
            window.parent.document.getElementById('btnCancelpnlBuscar').click();
            __doPostBack("<%= btnSalirIngreClave.UniqueID %>", "");
        }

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
            setScrollPos();
        }

        function saveScrollPos() {
            try {
                document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop = document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        /******************************************/
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Bandeja de Entrega de Premios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                <div class="col-2">
                    <asp:Label ID="Label2" runat="server" Text="Tipo de Búsqueda"></asp:Label>
                    <br />
                    <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                        <asp:ListItem Selected="True" Value="S">Por Socio</asp:ListItem>
                        <asp:ListItem Value="F">Por Fechas</asp:ListItem>
                    </asp:RadioButtonList>
                </div>

                <div class="col-3">
                    <asp:Label ID="Label3" runat="server" Text="Socio"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtCodigoSocio" onBlur="CargarDatosSocio();" CssClass="col-2" runat="server"></asp:TextBox>
                    <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                    <asp:Label ID="lblNombreSocio" runat="server"></asp:Label>
                    <asp:Button ID="btbBuscaDatosSocio" runat="server" Text="" Style="display: none" OnClick="btbBuscaDatosSocio_Click" />
                    <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                        BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCanceli" OkControlID="btnOkayi"
                        PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                        TargetControlID="btnBuscaSocio">
                    </asp:ModalPopupExtender>

                    <div class="popup_Buttons" style="display: none">
                        <input id="btnOkay_1" value="Done" type="button" />
                        <input id="btnCancel_1" value="Cancel" type="button" />
                        <input id="btnCanceli" value="Cancel" type="button" />
                        <input id="btnOkayi" value="Cancel" type="button" />
                    </div>

                    <div id="Div1" style="display: none;">

                        <iframe id="Iframe4"
                            frameborder="0"
                            src="ListadoSocioPopupIngre.aspx?tipo=1"
                            scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                    </div>
                    <input id="Hiddeni" type="hidden" />
                    <input id="Nombre" type="hidden" />
                </div>

                <div class="col-3">
                    <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                        <div class="col-5">
                            <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                            <br />
                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                        </div>
                        <div class="col-5">
                            <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                            <br />
                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-5" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                        </div>
                    </asp:Panel>
                </div>
                <div class="col-1 caja">
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                </div>
                <div style="display: none">
                    <asp:Label ID="lblCodigoMovimiento" runat="server"></asp:Label>
                    <asp:Label ID="lblNumRegistroGRD" runat="server"></asp:Label>

                </div>
            </div>

            <div class="col-10" style="margin-top: 5px">
                <div id="divScroll" onscroll="saveScrollPos();" class="tablaFija" style="height: 350px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                    <asp:GridView ID="grdObsequio" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                        AutoGenerateColumns="False" Width="100%" EmptyDataText="No se ha encontrado ningun registro...">
                        <Columns>
                            <asp:TemplateField HeaderText="Mov.">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoMovimientoGRDOBS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_movimiento") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaTransaGRDOBS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_transa") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSocioGRDOBS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_socio") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblNombreSocioGRDOBS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"socio") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Ob.">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoObsequioGRDOBS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_obsequio") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Descripción">
                                <ItemTemplate>
                                    <asp:Label ID="lblDescripcionObsequioGRDOBS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Estado">
                                <ItemTemplate>
                                    <asp:Label ID="lblEstadoGRDOBS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"estado") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Suc.Retira">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoSucursalRetiraGRDOBS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"agencia") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Prod.Código">
                                <ItemTemplate>
                                    <asp:Label ID="lblProductoCodigoGRDOBS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"prod_codigo") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Detalle Premio">
                                <ItemTemplate>
                                    <asp:Label ID="lblDetalleProductoGRDOBS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"detalle_premio") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cantidad">
                                <ItemTemplate>
                                    <asp:Label ID="lblCantidadGRDOBS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cantidad") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Gestionar Proveedor">
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbxGestionarProveedorGRDOBS" runat="server"/>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Enviar Agencia">
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbxEnviarAgenciaGRDOBS" runat="server"/>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Recibe Agencia">
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbxRecibeAgenciaGRDOBS" runat="server"/>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Información Entrega">
                                <ItemTemplate>
                                   <asp:LinkButton ID="lnkDownload" runat="server" Text="Ver" OnClick="ViewDataPremioEntregado" CommandArgument='<%# Eval("codigo_movimiento") %>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                    
                            <asp:TemplateField>
                                <ItemTemplate>
                                   <asp:LinkButton ID="lnkEntregar" OnClick="btnEntregarPremio_Click" ControlStyle-ForeColor="#336699" Text="Entregar" runat="server" CommandArgument='<%# Eval("codigo_movimiento") %>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%--<asp:ButtonField CommandName="entregar" ControlStyle-ForeColor="#336699" Text="Entregar" />--%>

                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <br />
            <div class="col-1 caja" id="divBtnActualizar" runat="server" style="float: right;">
                <asp:Button ID="btnActualizar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnActualizar_Click" />
            </div>

            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar" CancelControlID="btnCancelpnlBuscar"
                PopupControlID="pnlImprimePDF" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlImprimePDF" runat="server" CssClass="modal">
                <div id="Div" style="" class="modal-container col-2">
                    <div class="modal-header" id="Div3" style="text-align: center">
                        <div class="TitlebarLeft" style="text-align: center">
                            <h4>Imprimir Comprobante</h4>
                        </div>
                        <div class="TitlebarRight" onclick="cancelB();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10 flex flex-just-center">
                            <div class="col-4">
                                <asp:ImageButton ID="ImgBtnImprimirPDF" ImageUrl="~/icon/PDF.png" Width="100%" OnClick="ImgBtnImprimirPDF_Click" runat="server" />
                                <asp:Label ID="Label4" CssClass="col-10 flex flex-just-center" runat="server" Text="Imprimir"></asp:Label>
                            </div>
                        </div>

                        <div style="display: none">
                            <asp:Button ID="btnSalirIngreClave" runat="server" Text="Salir" CssClass="col-10" Width="100px" />
                            <input id="btnOkpnlBuscar" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                            <input id="btnCancelpnlBuscar" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                        </div>
                    </div>
                </div>
            </asp:Panel>

            
            <%--Para mostrar el popup de los datos de la entrega del premio --%>
          <asp:LinkButton ID="Linkbtn" runat="server"></asp:LinkButton>
            <asp:ModalPopupExtender 
                    ID="ModalPopupExtenderPhoto" TargetControlID="Linkbtn"
                    PopupControlID="pnlViewPhoto" runat="server">  
            </asp:ModalPopupExtender> 
            
            <asp:Panel ID="pnlViewPhoto" runat="server" CssClass="modal" style = "display:none">
                 <div class="modal-container col-4">
                    <div class="modal-header" style="text-align: center">
                        <div class="TitlebarLeft" style="text-align: center">
                            <h4>Detalle Entrega Premio</h4>
                        </div>
                        <div class="TitlebarRight" onclick="cancelB();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10">                          
                            <div class="col-10 flex flex-just-center" style="margin-top: 5px">
                                <asp:Image ID="ImgFoto" Width="50%" runat="server" />
                            </div>

                            <div class="flex flex-wrap flex-just-center" style="margin-top: 10px">
                                <div>
                                    <asp:Label ID="lblTitleEntregado" Text="Entregado a: " runat="server" Font-Bold="true" />
                                </div>
                                <div style="margin-left: 5px">
                                    <asp:Label ID="lblNombreSocioEntrega" runat="server" />
                                </div>
                            </div>

                            <div class="" style="margin-top: 10px">
                                <div class="flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label5" runat="server" Text="Comentario del Socio: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtComentario" runat="server" TextMode="MultiLine" Height="50" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-2">
                                        <asp:Label ID="Label6" runat="server" Text="Calificación: "></asp:Label>
                                    </div>
                                    <div class="col-8">
                                        <asp:TextBox ID="txtCalificacion" runat="server" CssClass="col-9"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </asp:Panel>

        </ContentTemplate>

        <Triggers>
            <asp:PostBackTrigger ControlID="ImgBtnImprimirPDF"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
