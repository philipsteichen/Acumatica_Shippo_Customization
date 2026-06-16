<%@ Page Language="C#" MasterPageFile="~/MasterPages/FormDetail.master" AutoEventWireup="true" ValidateRequest="false" CodeFile="SP502000.aspx.cs" Inherits="Page_SP502000" Title="Shippo Labels" %>
<%@ MasterType VirtualPath="~/MasterPages/FormDetail.master" %>

<asp:Content ID="cont1" ContentPlaceHolderID="phDS" runat="Server">
    <px:PXDataSource ID="ds" runat="server" Visible="True" Width="100%" PrimaryView="Filter" TypeName="ShippoAcumatica.ShippoLabelMaint" />
</asp:Content>

<asp:Content ID="cont2" ContentPlaceHolderID="phF" runat="Server">
    <px:PXFormView ID="form" runat="server" DataSourceID="ds" DataMember="Filter" Width="100%" CaptionVisible="False">
        <Template>
            <px:PXLayoutRule ID="PXLayoutRule1" runat="server" StartColumn="True" LabelsWidth="S" ControlSize="M" />
            <px:PXTextEdit ID="edShipmentNbr" runat="server" DataField="ShipmentNbr" Enabled="False" />
        </Template>
    </px:PXFormView>
</asp:Content>

<asp:Content ID="cont3" ContentPlaceHolderID="phG" runat="Server">
    <px:PXGrid ID="grid" runat="server" DataSourceID="ds" Width="100%" Height="400px" SkinID="Details" TabIndex="4500" SyncPosition="True">
        <Levels>
            <px:PXGridLevel DataMember="Labels" DataKeyNames="ShipmentNbr,LineNbr">
                <RowTemplate>
                    <px:PXNumberEdit ID="edLineNbr" runat="server" DataField="LineNbr" />
                    <px:PXTextEdit ID="edLabelType" runat="server" DataField="LabelType" />
                    <px:PXTextEdit ID="edTrackingNumber" runat="server" DataField="TrackingNumber" />
                    <px:PXTextEdit ID="edLabelURL" runat="server" DataField="LabelURL" />
                </RowTemplate>
                <Columns>
                    <px:PXGridColumn DataField="LineNbr" Width="70px" />
                    <px:PXGridColumn DataField="LabelType" Width="100px" />
                    <px:PXGridColumn DataField="TrackingNumber" Width="250px" />
                    <px:PXGridColumn DataField="LabelURL" Width="500px" LinkCommand="OpenLabel" />
                </Columns>
            </px:PXGridLevel>
        </Levels>
        <Mode AllowAddNew="False" AllowDelete="False" AllowUpdate="False" />
        <AutoSize Container="Window" Enabled="True" MinHeight="300" />
    </px:PXGrid>
</asp:Content>
