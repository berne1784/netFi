<%@ Page Title="Mensajeria Transaccional" Language="C#" MasterPageFile="~/principal.master" ValidateRequest="false" AutoEventWireup="true" CodeFile="Mensajeria.aspx.cs" Inherits="Mensajeria" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {

            document.getElementById('<%=txtCodigo.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= BtnBuscaSocio.UniqueID %>", "");
        }

        function Cancelari() {
            //document.getElementById('<= txtCodigo.ClientID %>').value = "";

      }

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

              alert(options);

              $('#installedPrinters').css('visibility', 'visible');
              $('#installedPrinterName').html(options);
              $('#installedPrinterName').focus();
              $('#loadPrinters').hide();
          } else {
              alert("Ninguna impresora instalada en su sistema.");
          }
      }

      function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
           alert("Ninguna impresora instalada en su sistema.");
       }


      <%--////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ///////CODIGO AGREGADO ME PERMITE LIMPIAR LAS CAJAS DE TEXTO Y GRILLAS/////////
        ///////////////////////////////////////////////////////////////////////////////--%>
        function limpiar() {

            document.getElementById('<%=txtNombre.ClientID%>').value = '';
            document.getElementById('<%=divMensajes.ClientID%>').style.display = 'none';

        }
        <%--////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////--%>

        function CargarDatos() {
            if (document.getElementById('<%=txtCodigo.ClientID %>').value != '')
                __doPostBack("<%= BtnBuscaSocio.UniqueID %>", "");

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
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10">
                <div class="col-10 txt-align-center">
                    <asp:Label ID="Label1" runat="server" Text="Mensajeria Transaccional para Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                </div>

                <div class="col-10 flex flex-wrap caja">
                    <div class="col-1">
                        <asp:Label ID="Label2" runat="server" Text="Socio:"></asp:Label>
                    </div>
                    <div class="col-4">
                        <asp:TextBox ID="txtCodigo" runat="server" AutoPostBack="True" OnTextChanged="txtCodigo_TextChanged" Font-Bold="True" CssClass="col-2" OnClick="limpiar()" OnBlur="CargarDatos();"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtCodigo_FilteredTextBoxExtender" FilterType="Numbers" runat="server" TargetControlID="txtCodigo"></asp:FilteredTextBoxExtender>

                        <asp:TextBox ID="txtNombre" runat="server" Font-Bold="True" CssClass="col-7"></asp:TextBox>

                        <asp:Button ID="btnBuscaSocioMensajeria" runat="server" Text="..." />

                        <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                            BackgroundCssClass="ModalPopupBG"
                            CancelControlID="btnCanceli" OkControlID="btnOkayi"
                            PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                            TargetControlID="btnBuscaSocioMensajeria">
                        </asp:ModalPopupExtender>


                        <div class="popup_Buttons" style="display: none">
                            <input id="btnOkay_1" value="Done" type="button" />
                            <input id="btnCancel_1" value="Cancel" type="button" />
                            <input id="btnCanceli" value="Cancel" type="button" />
                            <input id="btnOkayi" value="Cancel" type="button" />
                        </div>

                        <div id="Div1" style="display: none;">

                            <iframe id="Iframe4" frameborder="0" src="ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

                        </div>
                        <input id="Hiddeni" type="hidden" />
                        <input id="Nombre" type="hidden" />
                    </div>
                </div>

                <div class="col-10 flex flex-wrap" id="divMensajes" runat="server">
                    <div class="col-5 flex flex-wrap caja">
                        <div class="col-10 flex flex-just-center">
                            <div class="col-3 caja">
                                <asp:Button ID="btnIngNueMen" runat="server" OnClick="btnIngNueMen_Click" Text="Nuevo Mensaje" Enabled="False" CssClass="col-10" />
                            </div>
                        </div>

                        <div class="col-10 caja">
                            <asp:Label ID="lblTitMenSocios" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" Text="Detalle de los Mesajes del Socio" Visible="False"></asp:Label>

                            <div class="tablaFija" style="overflow-y: scroll; height: 300px">
                                <asp:GridView ID="gvMensajes" runat="server" AutoGenerateColumns="False" CssClass="table"
                                    HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                    EmptyDataText="NO HAY MENSAJES QUE MOSTRAR..." OnPageIndexChanging="gvMensajes_PageIndexChanging" OnSelectedIndexChanged="gvMensajes_SelectedIndexChanged" Width="100%">
                                    <AlternatingRowStyle BackColor="White" CssClass="filaAlterna" ForeColor="#284775" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Mensaje" Visible="False">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtMensa" runat="server" ReadOnly="true" Text='<%# Eval("mensaje") %>' Width="80px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Vigencia" Visible="False">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtFechaVigencia" runat="server" ReadOnly="true" Text='<%# Eval("fecha_vigencia") %>' Width="80px"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="CÓDIGO">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoMensajeGRD" runat="server" ReadOnly="true" Text='<%# Eval("codigo_mensaje") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="DESCRIPCIÓN DEL MENSAJE">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionMensajeGRD" runat="server" ReadOnly="true" Text='<%# Eval("mensaje") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="FECHA VIGENCIA">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaVigenciaGRD" runat="server" Text='<%# Eval("fecha_vigencia") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       
                                        <asp:CommandField HeaderText="Selecionar" ShowSelectButton="True" />
                                    </Columns>
                                    <PagerSettings FirstPageImageUrl="~/imagenes/control_start_blue.png" LastPageImageUrl="~/imagenes/control_end_blue.png" Mode="NextPreviousFirstLast" NextPageImageUrl="~/imagenes/control_fastforward_blue.png" PageButtonCount="20" PreviousPageImageUrl="~/imagenes/control_rewind_blue.png" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                    <div class="col-5 flex flex-wrap caja">
                        <div class="col-10" id="divIngreMensajes" runat="server">
                            <div class="col-10 flex flex-wrap flex-align-items-center">
                                <div class="col-3">
                                    <asp:Label ID="lblDesMen" runat="server" Text="Descripción del Mensaje:" Visible="False"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtDesMen" runat="server" Visible="False" Height="50px" TextMode="MultiLine" CssClass="col-10"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3">
                                    <asp:Label ID="lblFecVigencia" runat="server" Text="Fecha de Vigencia : " Visible="False"></asp:Label>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtFecVigencia" runat="server" CssClass="col-2" AutoPostBack="True" Visible="False"></asp:TextBox>
                                    <asp:MaskedEditExtender ID="txtFecVigencia_MaskedEditExtender"
                                        Mask="99/99/9999"
                                        MaskType="Date"
                                        runat="server" TargetControlID="txtFecVigencia">
                                    </asp:MaskedEditExtender>

                                    <asp:CalendarExtender ID="txtFecVigencia_CalendarExtender"
                                        runat="server"
                                        Enabled="true"
                                        Format="dd/MM/yyyy"
                                        PopupButtonID="Image5"
                                        TargetControlID="txtFecVigencia">
                                    </asp:CalendarExtender>

                                    <asp:Image ID="Image5" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" Style="width: 16px" Visible="False" />
                                </div>
                            </div>

                            <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                                <div class="col-3 caja">
                                    <asp:Button ID="btnNuevo" runat="server" CssClass="col-10" OnClick="btnNuevo_Click" Text="Nuevo Mensaje" Visible="False" />
                                </div>
                                <div class="col-3 caja">
                                    <asp:Button ID="btnGuardar" runat="server" CssClass="col-10" OnClick="btnGuardar_Click" Text="Guardar" Visible="False" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div style="display: none">
                    <asp:Button ID="BtnBuscaSocio" runat="server" Style="display: none" OnClick="BtnBuscaSocio_Click" Text="Button" />
                    <asp:Label ID="lblM" runat="server"></asp:Label>
                    <asp:Label ID="lblCoMenSocio" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblMenGvEmp" runat="server"></asp:Label>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>

