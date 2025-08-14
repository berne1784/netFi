<%@ Page Title="Bandeja Juridico" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="BandejaJuridico.aspx.cs" Inherits="Hipotecas_BandejaJuridico" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc2" TagName="SINOMessageBox" %>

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
            setScrollPos();
            setScrollPosPrin();
        }

        function saveScrollPosPrin() {
            try {
                document.getElementById("<%=scrollPosPrin.ClientID%>").value = document.getElementById("divScrollPrin").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPrin() {
            try {
                document.getElementById("divScrollPrin").scrollTop =
                   document.getElementById("<%=scrollPosPrin.ClientID%>").value;
            }
            catch (ex1) { };
        }


        function saveScrollPos() {
            try {
                document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop =
                   document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosPrin" name="scrollPosPrin" value="0" runat="server" />


    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-left">
                <div class="flex flex-wrap">
                    <asp:Label ID="Label3" runat="server" Text="Bandeja Juridico" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                    <asp:LinkButton ID="btnVerReporte" runat="server" CssClass="btn" style="margin-left: 15px;" OnClick="btnVerReporte_Click">
                        <i class="fa fa-eye" style="color: #fff; margin-right: 5px;"></i> Ver reporte archivados</asp:LinkButton>
                </div>
            </div>

            <div class="col-10 flex flex-wrap" style="margin-top: 10px; padding: 10px;">
                <div id="divScrollPrin" class="tablaFija" onscroll="saveScrollPosPrin();" style="height: 500px; width: 100%; overflow-x: auto; overflow-y: auto; font-size: 13px;">
                    <asp:GridView ID="grdSolicitudes" Width="100%" runat="server" Font-Size="11px" AutoGenerateColumns="False" OnRowDataBound="grdSolicitudes_RowDataBound" OnRowCommand="grdSolicitudes_RowCommand"
                        CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No hay registros.." AllowSorting="True">
                        <Columns>
                            <asp:TemplateField HeaderText="Cod. Agencia" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodAgenciaGRDSOLICITUDES" Text='<%# Bind ("codigo_sucursal") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Agencia">
                                <ItemTemplate>
                                    <asp:Label ID="lblAgenciaGRDSOLICITUDES" Text='<%# Bind ("sucursal") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="No. Credito">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroCreditoGRDSOLICITUDES" Text='<%# Bind ("numero_credito") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fec. Solicitud">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaSolicitudGRDSOLICITUDES" Text='<%# Convert.ToDateTime(Eval ("fecha_solicitud")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod. Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodSocioGRDSOLICITUDES" Text='<%# Bind ("codigo_socio") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Socio">
                                <ItemTemplate>
                                    <asp:Label ID="lblSocioGRDSOLICITUDES" Text='<%# Bind ("socio") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Codigo de Hipoteca" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoHipotecaGRDSOLICITUDES" Text='<%# Bind ("codigo_hipoteca") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>  

                            <asp:TemplateField HeaderText="Tipo de Solicitud">
                                <ItemTemplate>
                                    <asp:Label ID="lblTipoHipotecaGRDSOLICITUDES" Text='<%# Bind ("hipoteca") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>   

                            <asp:TemplateField HeaderText="Especificacion Minuta">
                                <ItemTemplate>
                                    <asp:Label ID="lblEspecificacionGRDSOLICITUDES" Text='<%# Bind ("especificacion_minuta") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Obs. Jefe de Agencia">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtObservacionesGRDSOLICITUDES" Text='<%# Bind ("observaciones_jefe_age") %>' ReadOnly="true" TextMode="MultiLine" MaxLength="600" Height="90px" runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>                                                     

                            <asp:TemplateField HeaderText="Estado Jefe Age.">
                                <ItemTemplate>
                                    <asp:Label ID="lblEstadoGRDSOLICITUDES" Text='<%# Bind ("codigo_estado_agencia") %>' runat="server" Visible="false"></asp:Label>
                                    <asp:DropDownList Enabled="false" ID="cmbEstadoGRDSOLICITUDES" runat="server" Width="125px">
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fec. Estado Jefe Age.">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaEstadoGRDSOLICITUDES" Text='<%# Convert.ToDateTime(Eval ("fecha_estado")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>                            

                            <asp:TemplateField HeaderText="Estado Juridico">
                                <ItemTemplate>
                                    <asp:Label ID="lblEstadoJuridicoGRDSOLICITUDES" Text='<%# Bind ("codigo_estado_juridico") %>' runat="server" Visible="false"></asp:Label>
                                    <asp:DropDownList AutoPostBack="true" ID="cmbEstadoJuridicoGRDSOLICITUDES" runat="server" Width="125px">
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>   
                            
                            <asp:TemplateField HeaderText="Obs. Juridico">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtObservacionesJuridicoGRDSOLICITUDES" Text='<%# Bind ("observaciones_asesor_juridico") %>' TextMode="MultiLine" MaxLength="600" Height="90px" runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>  
                            
                            <asp:TemplateField HeaderText="Documentacion">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDigitalizacionEstadoJefeAgeGRDSOLICITUDES" style="color: #182153;" CommandName="DigitEstadoJefeAge" Text="estados" runat="server" />
                                    <asp:LinkButton ID="lnkDigitalizacionGRDSOLICITUDES" CommandName="Digitalizacion" Text="solicitud" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>                        

                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Button ID="btnGrabarEstadoGRDSOLICITUDES" CommandName="GrabarEstado" Text="GRABAR" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButtonDOCUFIN" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUFIN" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUFIN" Drag="true"
                OkControlID="btnOkayDOCUFIN" PopupControlID="PanelDOCUFIN"
                TargetControlID="LinkButtonDOCUFIN">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUFIN" value="Done" type="button" />
                <input id="btnCancelDOCUFIN" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUFIN" type="hidden" />
            <div id="PanelDOCUFIN" style="display: none">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>


            <!--REPORTE DE ARCHIVADOS-->
            <asp:LinkButton ID="LinkButtonREPORTE" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_REPORTE" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelREPORTE" Drag="true"
                OkControlID="btnOkayREPORTE" PopupControlID="PanelREPORTE"
                TargetControlID="LinkButtonREPORTE">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayREPORTE" value="Done" type="button" />
                <input id="btnCancelREPORTE" value="Cancel" type="button" />
            </div>
            <input id="hddCodREPORTE" type="hidden" />
            <div id="PanelREPORTE" style="display: none">
                <iframe id="IframeREPORTE" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>