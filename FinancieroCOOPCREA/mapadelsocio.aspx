<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="mapadelsocio.aspx.cs" Inherits="prueba1" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="GMaps" Namespace="Subgurim.Controles" TagPrefix="cc" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script async defer src="https://maps.googleapis.com/maps/api/js?key=AIzaSyAhc-1c0OHQjxzGKV3y1-CRTEV3JGI5W0I&libraries=places&language=es"></script>
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }

        //--INICIO MAPA
        var mapcode;
        var diag;

        function getLocation() {
            if (navigator.geolocation) {
                navigator.geolocation.getCurrentPosition(showPosition);
            } else {
                alert("Geolocation is not supported by this browser.");
            }
        }

        function marcarUbicacion(latitud, longitud, nombre, direccion) {
            document.querySelector('#map_populate').style.display = 'block';
            var lnt = new google.maps.LatLng(latitud, longitud);
            var diagChoice = {
                zoom: 19,
                center: lnt,
                diagId: google.maps.MapTypeId.ROADMAP
            }

            diag = new google.maps.Map(document.getElementById('map_populate'), diagChoice);

            var marcador = new google.maps.Marker({
                position: lnt,
                map: diag,
                title: 'Socio: ' + nombre + '\n Dirección: ' + direccion + '\n Latitud: ' + latitud + ' Longitud: ' + longitud
            });
        }

        function CargarDatos() {
            __doPostBack("<%= btnVermapa.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <div class="modal-container col-6">
                <div class="modal-header" id="PopupHeader">
                    <div>
                        <h2>Mapa del Socio</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>

                <div class="modal-content">
                    <div class="col-10">
                        <asp:Button ID="btnVermapa" runat="server" Text="Ver Mapa" OnClick="btnVermapa_Click" style="display:none" />
                        <%--<cc:GMap ID="GMap1" runat="server" CssClass="col-10" Height="300px" />--%>
                        <div id="map_populate" style="width: 100%; height: 500px; border: 5px solid #5E5454; display:none"></div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
