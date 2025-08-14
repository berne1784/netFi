<%@ Page Language="C#" Title="Liquidacion de Compra por Prestacion de Servicios" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="LiquidacionCompra.aspx.cs" Inherits="Facturacion_LiquidacionCompra" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">

        ////////////IMPRESIONES NEO

        var wcppGetPrintersDelay_ms = 5000; //5 sec

        function wcpGetPrintersOnSuccess() {
            <%-- Display client installed printers --%>
            if (arguments[0].length > 0) {
                var p = arguments[0].split("|");
                var options = '';
                for (var i = 0; i < p.length; i++) {
                    options += '<option>' + p[i] + '</option>';
                }

                // alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                // $('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("No hay impresoras instaladas");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("No hay impresoras instaladas.");
        }
        document.onkeypress = KeyPressed;
        document.onkeypress = KeyPressed;


        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {
            document.getElementById('<%=txtProducto.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= btnBuscaprod.UniqueID %>", "");
        }

        function Cancelari() {
            document.getElementById('<%= txtProducto.ClientID %>').value = "";
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoProveedor.ClientID %>').value = window.parent.document.getElementById('hidCodigoProv').value;
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }
        function Cancelar() {
            document.getElementById('<%=txtCodigoProveedor.ClientID %>').value = "";
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
        }
        function CargarDatos() {
            __doPostBack("<%= cmdBuscarProveedor.UniqueID %>", "");
                }

        function NewExpanseOkay5() {
          document.getElementById('<%=txtRucEmp.ClientID %>').value = window.parent.document.getElementById('txtRucEmp1').value;
          document.getElementById('<%=txtNumDocumento.ClientID %>').value = window.parent.document.getElementById('txtNumDocumento1').value;
          document.getElementById('<%=txtEstablecimiento.ClientID %>').value = window.parent.document.getElementById('txtEstablecimiento1').value;
          document.getElementById('<%=txtPuntoEmision.ClientID %>').value = window.parent.document.getElementById('txtPuntoEmision1').value;
          document.getElementById('<%=txtSecuencial.ClientID %>').value = window.parent.document.getElementById('txtSecuencial1').value;
          __doPostBack("<%= btnBuscarFactura.UniqueID %>", "");
      }
      function Cancelar5() {
          document.getElementById('<%= txtRucEmp.ClientID %>').value = "";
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
            setScrollPosDetalle();
        }

        function saveScrollPosDetalle() {
            try {
                document.getElementById("<%=scrollPosDetalle.ClientID%>").value = document.getElementById("divScrollDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosDetalle() {
            try {
                document.getElementById("divScrollDetalle").scrollTop = document.getElementById("<%=scrollPosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosDetalle" name="scrollPosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="udpMantDetFactura" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Liquidación de Compra de Bienes y Prestación de Servicios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-3">
                                <asp:Label ID="Label2" runat="server" Text="Ambiente:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:DropDownList ID="ddlAmbiente" runat="server" CssClass="col-9">
                                    <asp:ListItem Value="2">PRODUCCION</asp:ListItem>
                                    <asp:ListItem Value="1">PRUEBAS</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label3" runat="server" Text="Documento:"></asp:Label>
                            </div>
                            <div class="col-7 flex flex-wrap">
                                <div class="col-2">
                                    <asp:Label ID="Label4" runat="server" Text="Doc."></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtNumDocumento" runat="server" BackColor="#FFFF66" CssClass="col-9 txt-align-right" Font-Bold="True" ForeColor="#0000CC" AutoPostBack="True" ToolTip="Nro. Documento">03</asp:TextBox>
                                </div>
                                <div class="col-2">
                                    <asp:Label ID="Label5" runat="server" Text="Estab."></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtEstablecimiento" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" BackColor="#FFFF66" Font-Bold="True" AutoPostBack="True" ToolTip="Establecimiento"></asp:TextBox>
                                </div>
                                <div class="col-2">
                                    <asp:Label ID="Label6" runat="server" Text="Punto E."></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtPuntoEmision" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" BackColor="#FFFF66" Font-Bold="True" AutoPostBack="True" ToolTip="Punto de Emision"></asp:TextBox>
                                </div>
                                <div class="col-4">
                                    <asp:Label ID="Label7" runat="server" Text="Secuencial"></asp:Label>
                                    <br />
                                    <asp:TextBox ID="txtSecuencial" runat="server" CssClass="col-10 txt-align-right" ForeColor="#0000CC" BackColor="#FFFF66" Font-Bold="True" AutoPostBack="True" ToolTip="Secuencial"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label8" runat="server" Text="Tipo Documento:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCodTipoDoc" runat="server" CssClass="col-2" Enabled="false"></asp:TextBox>
                                <asp:DropDownList ID="ddlDesTipoDoc" runat="server" CssClass="col-7" AutoPostBack="True" OnSelectedIndexChanged="ddlDesTipoDoc_SelectedIndexChanged" Enabled="false"></asp:DropDownList>
                            </div>
                        </div>


                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label9" runat="server" Text="Cliente :"></asp:Label>
                            </div>
                            <asp:Button ID="cmdBuscarProveedor" Style="display: none" runat="server" Text="Button" OnClick="cmdBuscarProveedor_Click" />
                            <div class="popup_Buttons" style="display: none">
                                <input id="btnOkayP" value="Done" type="button" />
                                <input id="btnCancelP" value="Cancel" type="button" />
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCodigoProveedor" runat="server" OnBlur="CargarDatos()" CssClass="col-2"></asp:TextBox>
                                <asp:TextBox ID="txtNomRazonSocial" runat="server" ForeColor="#0000CC" CssClass="col-6"></asp:TextBox>
                                <asp:Button ID="btnBuscarProveedor" runat="server" Text="..." CssClass="botonesAbrePopUp" />
                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                                    BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCancel" Drag="true"
                                    OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                    OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscarProveedor">
                                </asp:ModalPopupExtender>
                                
                                <input id="hidCodigoProv" type="hidden" />
                                
                                
                            </div>

                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label10" runat="server" Text="Direccion:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtDireccion" runat="server" CssClass="col-9" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label11" runat="server" Text="Telefono:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtTelefonos" runat="server" ForeColor="#0000CC" CssClass="col-4"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label12" runat="server" Text="CI / RUC :"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtTipoIdentificacion" CssClass="col-2" runat="server"></asp:TextBox>
                                <asp:TextBox ID="txtCedRuc" runat="server" CssClass="col-5" ForeColor="#0000CC"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label13" runat="server" Text="E- mail:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtEmail" runat="server" ForeColor="#0000CC" CssClass="col-10"></asp:TextBox>
                            </div>
                        </div>

                        <div style="display: none">
                            <asp:TextBox ID="txtRucEmp" runat="server" Width="88px" AutoPostBack="True" Style="display: none"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-3">
                                <asp:Label ID="Label14" runat="server" Text="Fecha:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtfechaEmision" runat="server" ForeColor="#0000CC" CssClass="col-4"></asp:TextBox>
                                <asp:Image ID="Image11" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                <asp:CalendarExtender ID="txtFechaEmision_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image11" TargetControlID="txtFechaEmision">
                                </asp:CalendarExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label15" runat="server" Text="Forma de pago:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:DropDownList ID="cmbFormaPago" runat="server" CssClass="col-9" AutoPostBack="True"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label16" runat="server" Text="Fecha Vencimiento:"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtFechaVence" runat="server" CssClass="col-4" ForeColor="#0000CC"></asp:TextBox>
                                <asp:Image ID="Imagen2" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                <asp:CalendarExtender ID="txtFechaVence_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Imagen2" TargetControlID="txtFechaVence"></asp:CalendarExtender>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3" >
                                <asp:Label ID="Label17" runat="server" Text="Estado:"  visible="false"></asp:Label>
                            </div>

                            <div class="col-7 flex flex-wrap flex-align-content-center flex-align-items-center" >
                                <div class="col-3">
                                    <asp:CheckBox ID="chkPendiente" runat="server" Checked="True" CssClass="txt-small" Text="Pendiente" visible="false"/>
                                </div>

                                <div class="col-3">
                                    <asp:CheckBox ID="chkEliminado" runat="server" Text="Eliminado" CssClass="txt-small" OnCheckedChanged="chkEliminado_CheckedChanged" visible="false"/>
                                </div>

                                <div class="col-3">
                                    <asp:CheckBox ID="chkCancelado" CssClass="txt-small" runat="server" Text="Cancelado" visible="false"/>
                                </div>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px" >
                            <div class="col-3">
                                <asp:Label ID="Label18" runat="server" Text="Contabilizado:" visible="false"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:Label ID="lblContabilizado" runat="server" CssClass="txt-medium" ForeColor="#3333CC" Font-Bold="true" visible="false"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-3">
                                <asp:Label ID="Label19" runat="server" Text="Nro. Comp. Contable:"  visible="false"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:Label ID="lblNroCompContable" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"  visible="false"></asp:Label>
                            </div>
                        </div>

                    </div>
                </div>

                <div class="col-7 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label20" runat="server" Text="Producto"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtProducto" runat="server" OnBlur="CargarDatos()" CssClass="col-5" AutoPostBack="True" OnTextChanged="txtProducto_TextChanged"></asp:TextBox>
                            <asp:Button ID="btnProducto" runat="server" Text="..." />
                            <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                                BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCanceli" OkControlID="btnOkayi"
                                PopupControlID="pnlListado" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                                TargetControlID="btnProducto">
                            </asp:ModalPopupExtender>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label21" runat="server" Text="Descripción del Producto"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label22" runat="server" Text="Cantidad"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCantidad" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC"></asp:TextBox>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label23" runat="server" CssClass="col-10 txt-align-center" Text="Iva"></asp:Label>
                            <br />
                            <asp:CheckBox ID="chkIva" CssClass="col-10 txt-align-center" runat="server" />
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label24" runat="server" Text="Costo Unitario"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCostoUnitario" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC"></asp:TextBox>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label25" runat="server" Text="Descuento"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtDescuento" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" AutoPostBack="True" OnTextChanged="txtDescuento_TextChanged"></asp:TextBox>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label26" runat="server" Text="Costo Total"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCostoTotal" runat="server" CssClass="col-9 txt-align-right" ForeColor="#0000CC" Enabled="False"></asp:TextBox>
                        </div>

                        <div class="col-1 caja">
                            <asp:Button ID="cmdAgregar" runat="server" CssClass="col-10" Text="Agregar" OnClick="cmdAgregar_Click" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollDetalle" onscroll="saveScrollPosDetalle();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdDetalleFact"
                                runat="server" AutoGenerateColumns="False" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                Width="100%"
                                OnRowCancelingEdit="grdDetalleFact_RowCancelingEdit"
                                OnRowDeleting="grdDetalleFact_RowDeleting"
                                OnRowEditing="grdDetalleFact_RowEditing"
                                OnRowUpdating="grdDetalleFact_RowUpdating" ToolTip="Detalle de Items"
                                OnRowCommand="grdDetalleFact_RowCommand" CssClass="table">
                                <Columns>
                                    <asp:TemplateField HeaderText="Producto">
                                        <EditItemTemplate>
                                            <asp:Label ID="txtCodigoProd" Text='<%# Bind("CODIGOPRINCIPAL") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoProd" Text='<%# Bind("CODIGOPRINCIPAL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripcion">
                                        <EditItemTemplate>
                                            <asp:Label ID="Label27" Text='<%# Bind("DESCRIPCION") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcion" Text='<%# Bind("DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cantidad">
                                        <EditItemTemplate>
                                            <asp:Label ID="Label28" Text='<%# Bind("CANTIDAD") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidad" Text='<%# Bind("CANTIDAD") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Iva">
                                        <EditItemTemplate>
                                            <asp:Label ID="txtIva" Text='<%# Bind("TARIFAIVA") %>' runat="server"></asp:Label>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblIva" Text='<%# Bind("TARIFAIVA") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Precio">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtValor" Text='<%# Bind("PRECIO") %>' Width="50px" runat="server"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblValor" Text='<%# Bind("PRECIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Descuento">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("DESCUENTO") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescuento" Text='<%# Bind("DESCUENTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Costo Total">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("COSTO") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCostoTotal" Text='<%# Bind("COSTO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                    <asp:CommandField HeaderText="Delete" ShowDeleteButton="True" ControlStyle-CssClass="color-desire"
                                        ShowHeader="True" EditImageUrl="~/icon/edit-undo.png" />
                                </Columns>
                            </asp:GridView>
                        </div>

                        <asp:Label ID="lblGrilla" runat="server" Style="display: none"></asp:Label>
                        <asp:Label ID="lblGrillaEstado" runat="server" Style="display: none"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap">
                        <div class="col-4 caja">
                            <div class="col-10">
                                <div class="col-10 flex" style="margin-top: 10px; border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label39" runat="server" Text="Datos Adicionales" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label29" runat="server" Text="No. Items:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtNoItems" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label30" runat="server" Text="SubTot.Desc.Liq.sin IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtSubtotLiqSinIva" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label31" runat="server" Text="SubTot.Desc.Liq.con IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtSubtotLiqConIva" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label32" runat="server" Text="Valor Total Descuentos:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtTotDescuentos" runat="server" Font-Bold="True" CssClass="col-9 txt-align-right">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label33" runat="server" Text="Valor Trans:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtTransporte" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True" AutoPostBack="True" OnTextChanged="txtTransporte_TextChanged">0</asp:TextBox>
                                    </div>
                                </div>

                                <asp:TextBox ID="txtCodPorcentaje" runat="server" Width="30px" Style="display: none"></asp:TextBox>

                            </div>
                        </div>

                        <div class="col-4 caja">
                            <div class="col-10">

                                <div class="col-10 flex" style="margin-top: 10px; border-bottom: 1px solid #c2c2c2">
                                    <asp:Label ID="Label34" runat="server" Text="TOTALES" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label35" runat="server" Text="SubTotal Con IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtSubTotConIva" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label36" runat="server" Text="SubTotal Sin IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtSubTotSinIva" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label37" runat="server" Text="Desc.Adic con IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtDesAdConIva" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True" AutoPostBack="True" OnTextChanged="txtDesAdConIva_TextChanged">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label38" runat="server" Text="Desc.Adic sin IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtDesAdSinIva" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True" AutoPostBack="True" OnTextChanged="txtDesAdSinIva_TextChanged">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label40" runat="server" Text="Valor IVA:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:DropDownList ID="cmbPorctajeIva" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbPorctajeIva_SelectedIndexChanged" CssClass="col-9"></asp:DropDownList>
                                        <asp:TextBox ID="txtValorIva" runat="server" CssClass="col-9 txt-align-right" Enabled="false" Font-Bold="True">0</asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                                    <div class="col-6">
                                        <asp:Label ID="Label41" runat="server" Text="Total Factura:"></asp:Label>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox ID="txtTotalFactura" runat="server" CssClass="col-9 txt-align-right" Font-Bold="True">0</asp:TextBox>
                                        <asp:TextBox ID="txtIvaValor" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="30px" Height="16px" Style="display: none"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-2 caja">
                            <div class="col-10 caja">
                                <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" Text="Nuevo" OnClick="btnNuevo_Click" />
                            </div>

                            <div class="col-10 caja">
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" />

                                <asp:ModalPopupExtender ID="lnkFacturas_ModalPopupExtender" runat="server"
                                    BackgroundCssClass="ModalPopupBG"
                                    CancelControlID="btnCancel1" OkControlID="btnOkay1"
                                    PopupControlID="pnListadoFacturas" Drag="true" OnCancelScript="Cancelar5();" OnOkScript="NewExpanseOkay5();"
                                    TargetControlID="btnBuscar">
                                </asp:ModalPopupExtender>
                            </div>

                            <div class="col-10 caja">
                                <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" Text="Guardar" OnClick="btnGuardar_Click" />
                                <asp:Button ID="btnActualizar" runat="server" CssClass="col-10" Visible="false" Text="Actualizar" OnClick="btnActualizar_Click" />
                            </div>

                            <div class="col-10 caja">
                                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                            </div>

                            <div class="col-10 caja">
                                <asp:Button ID="btnSRI" runat="server" Text="Enviar SRI" CssClass="col-10" OnClick="btnSRI_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div style="display: none">
                <asp:Button ID="btnBuscaprod" runat="server" OnClick="btnBuscaprod_Click"
                    Text="Button" Style="display: none" />

                <asp:Button ID="btnBuscaCliente" runat="server"
                    Text="Button" Style="display: none" OnClick="btnBuscaCliente_Click" />

                <asp:Button ID="btnBuscarFactura" runat="server"
                    Text="Button" Style="display: none" OnClick="btnBuscarFactura_Click" />
            </div>

s

            <div class="popup_Buttons" style="display: none">
                <input id="btnCancel" value="Cancel" type="button" />
                <input id="btnOkay" value="Cancel" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
                <input id="btnOkayi" value="Cancel" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
                <input id="btnOkay1" value="Cancel" type="button" />

            </div>

            <div id="pnListadoCliente" style="display: none;">
                <iframe id="Iframe1" frameborder="0" src="ListadoClientes.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

            </div>
            <input id="Hidden" type="hidden" />

            <div id="pnlListado" style="display: none;">
                <iframe id="Iframe4" frameborder="0" src="listadoProductos.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

            </div>
           
             <input id="Hiddeni" type="hidden" />

            <div id="pnListadoFacturas" style="display: none;">
                <iframe id="Iframe2" frameborder="0" src="ListFacturas.aspx?" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

            </div>

            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoProveedorPopup.aspx"
                    scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <input id="txtNumDocumento1" type="hidden" />
            <input id="txtEstablecimiento1" type="hidden" />
            <input id="txtPuntoEmision1" type="hidden" />
            <input id="txtSecuencial1" type="hidden" />
            <input id="txtRucEmp1" type="hidden" />

            
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

