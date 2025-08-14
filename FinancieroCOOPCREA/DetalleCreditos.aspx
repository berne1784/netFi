<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="DetalleCreditos.aspx.cs" Inherits="DetalleCreditos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register  Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>




<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>
    
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="celdasTablaCertificadoDepositos">
                <tr>
                    <td class="auto-style42">
                        <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" 
                            BackColor="White" BorderColor="#DEDFDE" BorderStyle="None" BorderWidth="1px" 
                            CellPadding="2" DataSourceID="SqlDetalleCreditos" ForeColor="Black" 
                            GridLines="None" Height="70px" Width="140px">
                            <AlternatingRowStyle BackColor="White" />
                            <EditRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                            <Fields>
                                <asp:BoundField DataField="CODIGO_SOCIO" HeaderText="CODIGO_SOCIO" 
                                    SortExpression="CODIGO_SOCIO" />
                                <asp:BoundField DataField="NUMERO_CREDITO" HeaderText="NUMERO_CREDITO" 
                                    SortExpression="NUMERO_CREDITO" />
                                <asp:BoundField DataField="FECHA_CREDITO" HeaderText="FECHA_CREDITO" 
                                    SortExpression="FECHA_CREDITO" />
                                <asp:BoundField DataField="CANT_SOLI" HeaderText="CANT_SOLI" 
                                    SortExpression="CANT_SOLI" />
                                <asp:BoundField DataField="ESTADO_CRED" HeaderText="ESTADO_CRED" 
                                    SortExpression="ESTADO_CRED" />
                                <asp:BoundField DataField="NOTIFICACIONES" HeaderText="NOTIFICACIONES" 
                                    SortExpression="NOTIFICACIONES" />
                                <asp:BoundField DataField="OBS_DESCRE" HeaderText="OBS_DESCRE" 
                                    SortExpression="OBS_DESCRE" />
                                <asp:BoundField DataField="SALDO_CAPITAL" HeaderText="SALDO_CAPITAL" 
                                    SortExpression="SALDO_CAPITAL" />
                                <asp:BoundField DataField="FECINI" HeaderText="FECINI" 
                                    SortExpression="FECINI" />
                                <asp:BoundField DataField="FECFIN" HeaderText="FECFIN" 
                                    SortExpression="FECFIN" />
                            </Fields>
                            <FooterStyle BackColor="#CCCC99" />
                            <HeaderStyle BackColor="#6B696B" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                            <RowStyle BackColor="#F7F7DE" />
                        </asp:DetailsView>
                    </td>
                </tr>
            </table>
            <asp:SqlDataSource ID="SqlDetalleCreditos" runat="server" 
                ConnectionString="<%$ ConnectionStrings:ConnectionString %>" 
                ProviderName="<%$ ConnectionStrings:ConnectionString.ProviderName %>" 
                
                SelectCommand="SELECT &quot;CODIGO_SOCIO&quot;,&quot;NUMERO_CREDITO&quot;, &quot;FECHA_CREDITO&quot;, &quot;CANT_SOLI&quot;, &quot;ESTADO_CRED&quot;, &quot;NOTIFICACIONES&quot;, &quot;OBS_DESCRE&quot;, &quot;SALDO_CAPITAL&quot;, &quot;FECINI&quot;, &quot;FECFIN&quot; FROM &quot;CRED_CREDITOS&quot; WHERE (&quot;CODIGO_SOCIO&quot; = :CODIGO_SOCIO)">
                <SelectParameters>
                    <asp:QueryStringParameter Name="CODIGO_SOCIO" QueryStringField="codigo_socio" 
                        Type="Decimal" size="13"/>
                </SelectParameters>
            </asp:SqlDataSource>
        </ContentTemplate>
    </asp:UpdatePanel>
    </asp:Content>
<asp:Content ID="Content3" runat="server" contentplaceholderid="HeadContent">
    <style type="text/css">
        .itemMenuSelec
        {}
        .auto-style41
        {
            width: 28px;
        }
        .auto-style42
        {
            height: 162px;
        }
        </style>
</asp:Content>
