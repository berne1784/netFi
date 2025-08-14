<%@ Page Language="C#" Title="Bandeja Jurídico de Crédios" MasterPageFile="~/principal.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="BandejaJuridicoCredito.aspx.cs" Inherits="Credito_BandejaJuridicoCredito" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="50000" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10">
                            <div class="col-10 flex flex-wrap flex-just-center">
                                <div class="col-1">
                                    <asp:Label ID="Label3" runat="server" CssClass="txt-small" Text="Fecha Inicial &lt;br&gt;Liquidación: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFechaIniLiq" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender2" runat="server" TargetControlID="txtFechaIniLiq" Mask="99/99/9999" MaskType="Date"
                                        InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                    <asp:ImageButton ID="ImgFecIniLiq" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="txtFechaIniLiq_CalendarExtender1" PopupButtonID="ImgFecIniLiq" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaIniLiq" Enabled="True" />
                                </div>
                                <div class="col-1">
                                    <asp:Label ID="Label4" runat="server" CssClass="txt-small" Text="Fecha Final &lt;br&gt;Liquidación: "></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtFechaFinalLiq" runat="server" CssClass="col-7" Font-Bold="False"></asp:TextBox>
                                    <asp:MaskedEditExtender
                                        ID="MaskedEditExtender3" runat="server" TargetControlID="txtFechaFinalLiq" Mask="99/99/9999" MaskType="Date"
                                        InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True" />
                                    <asp:ImageButton ID="ImgFecFinLiq" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" /><asp:CalendarExtender ID="txtFechaFinalLiq_CalendarExtender1" PopupButtonID="ImgFecFinLiq" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinalLiq" Enabled="True" />
                                </div>
                                <div class="caja col-1 flex flex-align-items-center" style="margin-left: 10px">
                                    <asp:Button ID="btnBuscarCredLiq" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarCredLiq_Click" />
                                </div>
                                <div class="caja col-1 flex flex-align-items-center">
                                    <asp:Button ID="btnExportarExcel" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExportarExcel_Click" />
                                </div>
                            </div>

                            
                            <div id="divScrollCredLiq" onscroll="saveScrollPosCredLiq();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdCreditosJuridicos" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun crédito ..." OnRowCommand="grdCreditosJuridicos_RowCommand" OnRowDataBound="grdCreditosJuridicos_RowDataBound">
                                    <AlternatingRowStyle CssClass="filaAlterna" />
                                    <RowStyle CssClass="fila" />
                                    <Columns>                                            

                                <asp:TemplateField HeaderText="Estado">                                                
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddltEstadoJuridico" runat="server" Enabled="true" ></asp:DropDownList>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList ID="ddltEstadoJuridico" runat="server" ></asp:DropDownList>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                
                                <asp:TemplateField HeaderText="Cod.Est." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoEstadoGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_estado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="#Credito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCreditoGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_credito") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Credito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaCreditoGRDHIPO" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"fecha_credito")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cantidad Soli.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCantidadSolicitadaGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"cant_soli") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nom.Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descrip.Bien">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionBienGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion_bien") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Avaluo" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAvaluoGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"avaluo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Hipo.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaHipotecaGRDHIPO" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"Fecha_hipoteca")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Sucursal">
	                                <ItemTemplate>
		                                <asp:Label ID="lblCodigoSucursal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_SUCURSAL") %>'></asp:Label>
	                                </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sucursal">
	                                <ItemTemplate>
		                                <asp:Label ID="lblNombreSucursal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"NOMBRE_SUCURSAL") %>'></asp:Label>
	                                </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Apellidos Propie.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblApellidosPropietarioGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"apellidos_propietario") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombres Propie.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombresPropietarioGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombres_propietario") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="# ID Propie.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumIdPropieGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"num_id_propietario") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="#Formaliza." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumFormalizacionGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"num_formaliza") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="#Archi." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroArchivoGRDHIPO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_archivo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Observ Interna.">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlObsInterna" runat="server" Enabled="true" Visible="true"></asp:DropDownList>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList ID="ddlObsInterna" runat="server" ></asp:DropDownList>
                                    </EditItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="grabarJuridico" Text="Grabar">
                                    <ItemStyle ForeColor="#333399" />
                                </asp:ButtonField>

                                <asp:TemplateField HeaderText="cargo_agencia" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCargoAgencia" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"usuario_cargo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="correo_usuario" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCorreoUsuario" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"email") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="nombre_usuario" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreUsuario" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_usuario") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="codigo_usuario_agencia" Visible="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodUsuarioAgencia" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_usuario_agencia") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                        


                                           
                                        </Columns>
                                        <FooterStyle CssClass="pieTabla" />
                                        <PagerStyle CssClass="paginadorTabla" />
                                        <SelectedRowStyle CssClass="filaSeleccionada" />
                                        <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                        <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                        <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                        <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                    </asp:GridView>
                                </div>
                            
                        </div>

        </ContentTemplate>
    </asp:UpdatePanel>


</asp:Content>