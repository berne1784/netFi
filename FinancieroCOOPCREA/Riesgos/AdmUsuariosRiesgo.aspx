<%@ Page Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true"  CodeFile="AdmUsuariosRiesgo.aspx.cs" Inherits="Riesgos_AdmUsuariosRiesgo" UICulture="es"
    Culture="es-MX" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

      function NewExpanseOkayi() {
          document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
          __doPostBack("<%= cmdBuscaSocio.UniqueID %>", "");
      }

      function Cancelari() {
          document.getElementById('<%= cmdBuscaSocio.ClientID %>').value = "";
      }

   </script>

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
    <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

    <div class="col-10 flex flex-align-items-center" style="margin-right: 7px; margin-bottom: 8px;">
        <div class="col-2 flex flex-wrap flex-align-content-center" style="margin-bottom: 8px;">
            <div class="col-3">
                <p style="margin-right: 5px;">Buscar :&nbsp; </p>
            </div>
            <div class="col-7">
                
                <asp:TextBox ID="txtCodigoSocio" runat="server"
                    Width="55px" AutoPostBack="True" OnTextChanged="txtCodigoSocio_TextChanged"></asp:TextBox>
                <asp:LinkButton ID="LinkCodSocio" runat="server" Text="..."></asp:LinkButton>

                <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                    BackgroundCssClass="ModalPopupBG"
                    CancelControlID="btnCanceli" OkControlID="btnOkayi"
                    PopupControlID="pnlListado" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                    TargetControlID="LinkCodSocio">
                </asp:ModalPopupExtender>
                <asp:Button ID="cmdBuscaSocio" runat="server" OnClick="cmdBuscaSocio_Click" Style="display: none" />
                <asp:Label ID="lblCodSocio" runat="server" Text="" Style="display: none;"></asp:Label>

            </div>
        </div>
    </div>


    <div class="flex flex-align-items-center" style="margin-right: 7px; margin-bottom: 8px;">
        <p style="margin-right: 5px;">&nbsp;</p>
        <asp:DropDownList ID="ddlUsuariosSistema" runat="server" Width="110px" AutoPostBack="True" CssClass="col-2" OnSelectedIndexChanged="ddlUsuariosSistema_SelectedIndexChanged" Style="display: none"></asp:DropDownList>
    </div>
    <fieldset class="col-10">
        <legend>Mantenimiento Usuarios Vinculados</legend>
        <div class="col-10 flex flex-wrap">
            <div class="col-5 flex flex-wrap">
                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-bottom: 8px;">
                    <div class="col-3">
                        <p style="margin-right: 5px;">Código Usuario :</p>
                    </div>
                    <div class="col-7">
                        <asp:TextBox ID="txtCodUser" runat="server" CssClass="col-2"></asp:TextBox>
                        <asp:TextBox ID="txtNombUser" runat="server" CssClass="col-7"  ForeColor="#0000CC" ></asp:TextBox>
                        <div class="popup_Buttons" style="display: none">
                            <input id="btnCancel" value="Cancel" type="button" />
                            <input id="btnOkayi" value="Cancel" type="button" />
                            <input id="btnCanceli" value="Cancel" type="button" />
                            <input id="btnOk" value="Cancel" type="button" />
                            <input id="btnCancel1" value="Cancel" type="button" />
                            <input id="btnOkay1" value="Cancel" type="button" />
                        </div>
                        <div id="pnlListado" style="display: none; width: 100%; height: 100vh;">
                            <iframe id="I2"
                                frameborder="0"
                                src="ListadoSocioPopupIngre.aspx?tipo=1"
                                height="400px"
                                width="700px"
                                style="width: 100%; height: 100vh;"
                                scrolling="auto" name="I2"></iframe>

                        </div>
                        <input id="Hiddeni" type="hidden" />
                    </div>
                </div>
                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-bottom: 8px;">
                    <div class="col-3">
                        <p style="margin-right: 5px;">Cédula Usuario :</p>
                    </div>
                    <div class="col-7">
                        <asp:TextBox ID="txtCedulaUser" runat="server" CssClass="col-5" Enabled="False"></asp:TextBox>
                    </div>
                </div>
                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-bottom: 8px;">
                    <div class="col-3">
                        <p style="margin-right: 5px;">Codigo Socio: </p>
                    </div>
                    <div class="col-7">
                        <asp:TextBox ID="txtCodSocio" runat="server" Width="80px" ForeColor="#0000CC"></asp:TextBox>
                    </div>
                </div>

                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-bottom: 8px;">
                    <div class="col-3">
                        <asp:Label ID="Label1" runat="server" Text="Tipo de Cargo:"></asp:Label>
                    </div>
                    <div class="col-7">
                        <asp:TextBox ID="txtCodigoTipoCargo" CssClass="col-2" runat="server"></asp:TextBox>
                        <asp:DropDownList ID="ddlTipoCargo" CssClass="col-5" AutoPostBack="true" OnSelectedIndexChanged="ddlTipoCargo_SelectedIndexChanged" runat="server"></asp:DropDownList>
                    </div>
                </div>
<%--                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-bottom: 8px;">
                    <div class="col-3">
                        <p style="margin-right: 5px;">Cédula Familiar Usuario: </p>
                    </div>
                    <div class="col-7">
                        <asp:TextBox ID="txtCedulaFamiliarUser" runat="server" Width="130px"
                            ForeColor="#0000CC" ValidateRequestMode="Enabled"></asp:TextBox>
                        <asp:Label ID="lblMensaje" runat="server" Style="display: none"></asp:Label>
                    </div>
                </div>
                <div class="col-10 flex flex-wrap flex-align-content-center" style="margin-bottom: 8px;">
                    <div class="col-3">
                        <p style="margin-right: 5px;">Parentesco Usuario: </p>
                    </div>
                    <div class="col-7">
                        <asp:TextBox ID="txtParentescoUser" runat="server" Width="170px"
                            ForeColor="#0000CC" AutoPostBack="True"></asp:TextBox>

                    </div>
                </div>--%>
            </div>
            <div class="col-5 flex flex-wrap">
                <div class="col-7">
                    <asp:Button ID="cmdNuevo" runat="server" Text="Nuevo"  CssClass="col-4" OnClick="cmdNuevo_Click" />
                </div>
                <div class="col-7">
                    <asp:Button ID="cmdRegistraSocioVinculado" runat="server" Text="Guardar " CssClass="col-4" OnClick="cmdRegistraSocioVinculado_Click" />
                </div>
                <div class="col-7">
                    <asp:Button ID="cmdAgregar" runat="server" Text="Agregar"  CssClass="col-4" OnClick="cmdAgregar_Click" />
                    <asp:Button ID="cmdConsultaVinculados" runat="server" CssClass="col-4" Text="Verificar Socios Vinculados" OnClick="cmdConsultaVinculados_Click" Visible="False" />
                </div>
            </div>
        </div>
    
    <asp:Panel ID="Panel5" runat="server" style="max-height: 250px; overflow-x: hidden;" CssClass="col-10 scroll-y">
        <asp:GridView ID="grdDetalleVinculados"
            runat="server" AutoGenerateColumns="False"
            CellPadding="4" ForeColor="#333333" GridLines="None"
            Width="93%"
            OnRowCancelingEdit="grdDetalleVinculados_RowCancelingEdit"
            OnRowDeleting="grdDetalleVinculados_RowDeleting"
            OnRowEditing="grdDetalleVinculados_RowEditing"
            OnRowUpdating="grdDetalleVinculados_RowUpdating" ToolTip="Detalle de Items"
            OnRowCommand="grdDetalleVinculados_RowCommand" CssClass="table col-10">
            <AlternatingRowStyle BackColor="White" />
            <Columns>
                <asp:TemplateField HeaderText="Código Socio">
                    <EditItemTemplate>
                        <asp:Label ID="Label1" Text='<%# Bind("CEDULASOCIO") %>' runat="server"></asp:Label>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblCodigoSocio" Text='<%# Bind("codigo_socio") %>' runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Cédula Usuario">
                    <EditItemTemplate>
                        <asp:Label ID="Label2" Text='<%# Bind("NOMBRESOCIO") %>' runat="server"></asp:Label>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblCedulaSocio" Text='<%# Bind("mcli_numero_id") %>' runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Código Usuario">
                    <ItemTemplate>
                        <asp:Label ID="lblCodigoUser" Text='<%# Bind("codigo_usuario") %>' runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Nombre Usuario">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" Text='<%# Bind("CEDULAFAMILIAR") %>' Width="50px" runat="server"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblNombreUser" Text='<%# Bind("nombre_usuario") %>' runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Cargo">
                    <ItemTemplate>
                        <asp:Label ID="lblCodigoCargoGRD" Text='<%# Bind("tipo_cargo") %>' runat="server"></asp:Label>
                        <asp:Label ID="lblDescripcionCargoGRD" Text='<%# Bind("descripcion_cargo") %>' runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                
                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                <asp:CommandField HeaderText="Delete" ShowDeleteButton="True"
                    ShowHeader="True" EditImageUrl="~/icon/edit-undo.png" />
            </Columns>

            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
            <SelectedRowStyle CssClass="filaSeleccionada" BackColor="#FFFF66" />
            <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
            <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
            <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
            <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
        </asp:GridView>
    </asp:Panel>
    </fieldset>
    <asp:Label ID="lblGrilla" runat="server" Style="display: none"></asp:Label>
    <asp:Label ID="lblGrillaEstado" runat="server" Style="display: none"></asp:Label>
</asp:Content>
