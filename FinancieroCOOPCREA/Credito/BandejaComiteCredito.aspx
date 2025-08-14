<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="false" CodeFile="BandejaComiteCredito.aspx.cs" Inherits="Credito_BandejaComiteCredito" MasterPageFile="~/principal.master" UICulture="es" Culture="es-MX" %>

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
                                    <asp:Button ID="btnBuscarCred" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarCred_Click"/>
                                </div>
                                <div class="caja col-1 flex flex-align-items-center">
                                    <asp:Button ID="btnExportarExcel" runat="server" Text="Excel" CssClass="col-10" />
                                </div>
                            </div>

                            
                                <div id="divScrollCredLiq" onscroll="saveScrollPosCredLiq();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                    <asp:GridView ID="grdCreditosComite" runat="server" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                        CssClass="table" AutoGenerateColumns="False" EmptyDataText="No existe ningun crédito ..." OnRowCommand="grdCreditosComite_RowCommand" OnRowDataBound="grdCreditosComite_RowDataBound">
                                        <AlternatingRowStyle CssClass="filaAlterna" />
                                        <RowStyle CssClass="fila" />
                                        <Columns>

                                            <asp:TemplateField HeaderText="S" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true"  OnCheckedChanged="chkSelecciona_CheckedChanged"/>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado">                                                
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlEstadoComite" runat="server" Enabled="true" ></asp:DropDownList>
                                                </ItemTemplate>
                                                <EditItemTemplate>
                                                    <asp:DropDownList ID="ddlEstadoComite" runat="server" ></asp:DropDownList>
                                                </EditItemTemplate>
                                            </asp:TemplateField>
                                            
                                <asp:TemplateField HeaderText="Fec.Pendiente">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFecPendiente" runat="server" Text='<%# Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"fecha_pendiente")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Dias Trámite.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDiaTramite" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"dias_tramite") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSucursal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_sucursal") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nombre Sucursal">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSucursal" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_sucursal") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="#Credito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumeroCredito" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_credito") %>'></asp:Label>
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

                                <asp:TemplateField HeaderText="Cuota">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCuota" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"num_cuotas") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tasa">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTasa" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"tasa_interes") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Producto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodProducto" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_producto") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Desc.Producto">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescProducto" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descrip_producto") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cod.Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodSocio" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Nom.Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNomSocio" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_socio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                                <asp:ButtonField CommandName="grabarLegal" Text="Grabar">
                                    <ItemStyle ForeColor="#333399" />
                                </asp:ButtonField>


                                           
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
