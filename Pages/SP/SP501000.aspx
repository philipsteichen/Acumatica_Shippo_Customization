<%@ Page Language="C#" MasterPageFile="~/MasterPages/FormDetail.master" AutoEventWireup="true" ValidateRequest="false" CodeFile="SP501000.aspx.cs" Inherits="Page_SP501000" Title="Select Shippo Rate" %>
<%@ MasterType VirtualPath="~/MasterPages/FormDetail.master" %>

<asp:Content ID="cont1" ContentPlaceHolderID="phDS" runat="Server">
    <px:PXDataSource ID="ds" runat="server" Visible="True" Width="100%" PrimaryView="Filter" TypeName="ShippoAcumatica.ShippoRateSelectMaint" />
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
    <px:PXGrid ID="grid" runat="server" DataSourceID="ds" Width="100%" Height="400px" SkinID="Primary" TabIndex="4500">
        <Levels>
            <px:PXGridLevel DataMember="Rates" DataKeyNames="ShipmentNbr,LineNbr">
                <RowTemplate>
                    <px:PXCheckBox ID="edSelected" runat="server" DataField="Selected" CommitChanges="True" />
                    <px:PXNumberEdit ID="edLineNbr" runat="server" DataField="LineNbr" />
                    <px:PXTextEdit ID="edCarrier" runat="server" DataField="Carrier" />
                    <px:PXTextEdit ID="edServiceName" runat="server" DataField="ServiceName" />
                    <px:PXNumberEdit ID="edAmount" runat="server" DataField="Amount" />
                    <px:PXTextEdit ID="edCurrency" runat="server" DataField="Currency" />
                    <px:PXNumberEdit ID="edTransitDays" runat="server" DataField="TransitDays" />
                </RowTemplate>
                <Columns>
                    <px:PXGridColumn DataField="Selected" Type="CheckBox" TextAlign="Center" Width="70px" CommitChanges="True" />
                    <px:PXGridColumn DataField="Carrier" Width="140px" />
                    <px:PXGridColumn DataField="ServiceName" Width="220px" />
                    <px:PXGridColumn DataField="Amount" TextAlign="Right" Width="100px" />
                    <px:PXGridColumn DataField="Currency" Width="80px" />
                    <px:PXGridColumn DataField="TransitDays" TextAlign="Right" Width="100px" />
                </Columns>
            </px:PXGridLevel>
        </Levels>
        <Mode AllowAddNew="False" AllowDelete="False" AllowUpdate="True" />
        <AutoSize Container="Window" Enabled="True" MinHeight="300" />
    </px:PXGrid>
</asp:Content>
