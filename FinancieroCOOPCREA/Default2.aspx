<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Default2.aspx.cs" Inherits="Default2" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>
    <%-- Add Reference to jQuery at Google CDN --%>
    <link type="text/css" href="Styles/Styles.css" rel="stylesheet" />
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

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

                //alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                //$('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("No hay impresoras instaladas");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("No hay impresoras instaladas.");
        }

        function mensajeInformativo(mensaje) {
            alert(mensaje);
        }

        function ip(IpUsuario) {
            window.RTCPeerConnection = window.RTCPeerConnection || window.mozRTCPeerConnection || window.webkitRTCPeerConnection;   //compatibility for firefox and chrome
            let pc = new RTCPeerConnection({ iceServers: [] }), noop = () => { };
            pc.createDataChannel('');
            pc.createOffer(pc.setLocalDescription.bind(pc), noop);
            pc.onicecandidate = (ice) => {
                if (!ice || !ice.candidate || !ice.candidate.candidate) return;

                try {
                    let myIP = /([0-9]{1,3}(\.[0-9]{1,3}){3}|[a-f0-9]{1,4}(:[a-f0-9]{1,4}){7})/.exec(ice.candidate.candidate)[1];

                    document.getElementById('<%=hLatitud.ClientID %>').value = myIP;
                    document.getElementById('<%=txtMiIp.ClientID %>').value = window.parent.document.getElementById('<%=hLatitud.ClientID %>').value

                    console.log('my IP: ', myIP);

                    if (IpUsuario.length == 0) {
                        const host = window.location.host;
                        const pathname = window.location.pathname.split('/');

                        if (pathname.length > 1) pathname.pop()

                        const url = `${window.location.protocol}//${host}${pathname.join('/')}`;

                        //location.href = url + '/Default2.aspx?valor=' + myIP;

                        var form = document.createElement("form");
                        form.setAttribute("method", "post");

                        form.setAttribute("action", url + "/Default2.aspx");

                        var param1Input = document.createElement("input");
                        param1Input.setAttribute("type", "hidden");
                        param1Input.setAttribute("name", "param1");
                        param1Input.setAttribute("value", myIP);
                        form.appendChild(param1Input);

                        document.body.appendChild(form);
                        form.submit();

                    }

                } catch (exception) {
                    console.error(exception)
                } finally {
                    pc.onicecandidate = noop;
                }
            };
        }

        function enviarVariablesPost() {
            var form = document.createElement("form");
            form.setAttribute("method", "post");

            const host = window.location.host;
            const pathname = window.location.pathname.split('/');

            if (pathname.length > 1) pathname.pop()

            const url = `${window.location.protocol}//${host}${pathname.join('/')}`;

            form.setAttribute("action", url + "/Default2.aspx");

            var param1Input = document.createElement("input");
            param1Input.setAttribute("type", "hidden");
            param1Input.setAttribute("name", "param1");
            param1Input.setAttribute("value", "192.168.0.1");
            form.appendChild(param1Input);

            document.body.appendChild(form);
            form.submit();
        }

        function cancel1() {
            window.parent.document.getElementById('btnCancelLC').click();
        }

    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <%=Neodynamic.SDK.Web.WebClientPrint.CreateScript()%>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:OKMessageBox ID="OKMessageBox2" runat="server"/>

    </ContentTemplate>
</asp:UpdatePanel>

    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>

            
            <asp:Panel ID="pnlActividad" runat="server" CssClass="modal">
            <div id="Div2" runat="server" class="modal-container" style="min-width: 500px;">
                <div class="modal-header">
                    <h2>MENSAJE</h2>
                    <span class="modal-close fa fa-times-circle color-desire txt-big" onclick="cancel1();"></span>
                </div>

                    <div class="modal-content">
                        <div class="col-big flex" style="margin-top: 5px">
                            <asp:Panel ID="Panel7" runat="server" CssClass="tablaFija col-10 scroll-y" Style="max-height: 250px; overflow-y: auto; width: 100%;">
                                <asp:GridView ID="grdMensaje" runat="server" Width="100%"
                                    HeaderStyle-CssClass="table-header tableHeader color-white txt-small bg-blue-horizon"
                                    AutoGenerateColumns="False" CssClass="table" EmptyDataText="No hay mensajes...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Código Mensaje">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoMensajeGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_MENSAJE") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fec.Sis Envia">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaSistemaEnviaGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"FECHA_SISTEMA_ENVIA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usuario Envia">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoUsuarioEnviaGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_USUARIO_ENVIA") %>'></asp:Label>
                                                <asp:Label ID="lblNombreUsuarioEnviaGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"USUARIO_ENVIA") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Mensaje">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMensajeGRDMEN" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"MENSAJE") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </div>
                    </div>
                </div>
                <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
            </asp:Panel>


            <asp:LinkButton ID="LinkButton7" runat="server" Style="display: none">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender9"
                runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelLC" OkControlID="btnOkLNA"
                PopupControlID="pnlActividad"
                TargetControlID="LinkButton7" OnCancelScript="CancelarLN();">
            </asp:ModalPopupExtender>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkLNA" value="Done" type="button" />
                <input id="Button5A" value="Cancel" type="button" />
            </div>
            
        </ContentTemplate>
    </asp:UpdatePanel>


    <div class="col-10 flex flex-wrap">
        <div class="col-2 flex flex-align-items-end" style="align-items: flex-end;">
            <div>
                <div id="divImpresora" runat="server" visible="false">
                <div class="col-10 flex flex-wrap">
                    <div class="col-10 caja">
                        <asp:Button ID="cmdPrueba" CssClass="naranja col-10" runat="server" Text="Probar Impresión" OnClick="cmdPrueba_Click" />
                    </div>
                    <div class="col-10 caja">
                        <label class="checkbox">
                            <input type="checkbox" id="useDefaultPrinter" checked="checked" />
                            Impresora por defecto
                        </label>
                    </div>
                    <div id="loadPrinters" class="col-10  caja">
                        <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." class="bg-high-blue col-10" />
                    </div>
                    <div id="installedPrinters" style="visibility: hidden" class="col-10 caja">
                        <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                        <select name="installedPrinterName" id="installedPrinterName"></select>
                    </div>
                    <input id="Button1" type="button" class="naranja" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="false" />
                </div>
                <div class="col-10 caja">
                    <asp:LinkButton ID="lnkbaja" runat="server" Text="bajar cliente de impresión..." CssClass="col-10"  OnClick="lnkbaja_Click"></asp:LinkButton>
                </div>
            </div>
            </div>
            
            
        </div>
        <div class="col-8">
            <div class="Image col-10 flex flex-just-center">
                <asp:Image ID="img1" runat="server"
                    Width="800px"
                    ImageUrl="~/imagenes/banner.png" />
            </div>
            <div class="col-10">
                 <div class="col-10 caja flex flex-just-center">
                <asp:CheckBox ID="chkCargarImpresoras" runat="server" Text="Configurar Impresora" AutoPostBack="True" OnCheckedChanged="chkCargarImpresoras_CheckedChanged" />
            </div>
                <div>
                    <asp:TextBox ID="txtMiIp" runat="server" style="display:none"></asp:TextBox>
                    <asp:HiddenField ID="hLatitud" runat="server" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

