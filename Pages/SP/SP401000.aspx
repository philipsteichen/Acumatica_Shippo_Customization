<%@ Page Language="C#" MasterPageFile="~/MasterPages/FormDetail.master" AutoEventWireup="true" ValidateRequest="false" CodeFile="SP401000.aspx.cs" Inherits="Page_SP401000" Title="Shippo Log" %>
<%@ MasterType VirtualPath="~/MasterPages/FormDetail.master" %>

<asp:Content ID="cont1" ContentPlaceHolderID="phDS" Runat="Server">
    <px:PXDataSource ID="ds" runat="server" Visible="True" Width="100%" TypeName="ShippoAcumatica.ShippoLogInq" PrimaryView="Logs">
        <CallbackCommands>
            <px:PXDSCallbackCommand Name="ClearLog" />
        </CallbackCommands>
    </px:PXDataSource>
</asp:Content>

<asp:Content ID="cont2" ContentPlaceHolderID="phF" runat="Server">
</asp:Content>

<asp:Content ID="cont3" ContentPlaceHolderID="phG" runat="Server">
    <px:PXGrid ID="grid" runat="server" DataSourceID="ds" Style="z-index: 100" Width="100%" Height="150px" SkinID="PrimaryInquire" TabIndex="4500" FilesIndicator="false" NoteIndicator="false">
        <Levels>
            <px:PXGridLevel DataMember="Logs">
                <RowTemplate>
                    <px:PXNumberEdit ID="edLogID" runat="server" DataField="LogID" />
                    <px:PXDateTimeEdit ID="edCreatedDateTime" runat="server" DataField="CreatedDateTime" TimeMode="True" />
                    <px:PXTextEdit ID="edActionName" runat="server" DataField="ActionName" />
                    <px:PXTextEdit ID="edShipmentNbr" runat="server" DataField="ShipmentNbr" />
                    <px:PXTextEdit ID="edRequestURL" runat="server" DataField="RequestURL" />
                    <px:PXTextEdit ID="edRequestBody" runat="server" DataField="RequestBody" />
                    <px:PXNumberEdit ID="edResponseCode" runat="server" DataField="ResponseCode" />
                    <px:PXTextEdit ID="edResponseBody" runat="server" DataField="ResponseBody" />
                    <px:PXTextEdit ID="edErrorMessage" runat="server" DataField="ErrorMessage" />
                </RowTemplate>
                <Columns>
                    <px:PXGridColumn DataField="LogID" TextAlign="Right" Width="70px" />
                    <px:PXGridColumn DataField="CreatedDateTime" Width="140px" />
                    <px:PXGridColumn DataField="ActionName" Width="140px" />
                    <px:PXGridColumn DataField="ShipmentNbr" Width="120px" />
                    <px:PXGridColumn DataField="RequestURL" Width="280px" />
                    <px:PXGridColumn DataField="ResponseCode" TextAlign="Right" Width="80px" />
                    <px:PXGridColumn DataField="ErrorMessage" Width="280px" />
                </Columns>
            </px:PXGridLevel>
        </Levels>
        <AutoSize Container="Window" Enabled="True" MinHeight="150" />
        <Mode AllowAddNew="False" AllowDelete="False" AllowUpdate="False" />
    </px:PXGrid>

    <px:PXSmartPanel ID="pnlClearLog" runat="server" Caption="Clear Log" CaptionVisible="true" DesignView="Hidden" LoadOnDemand="true" Key="LogFilter" CreateOnDemand="false" AutoCallBack-Enabled="true"
        AutoCallBack-Target="formClearLog" AutoCallBack-Command="Refresh" CallBackMode-CommitChanges="True" CallBackMode-PostData="Page" AcceptButtonID="btnOK" AutoReload="true">
        <px:PXFormView ID="formClearLog" runat="server" DataSourceID="ds" Style="z-index: 100" Width="100%" CaptionVisible="False" DataMember="LogFilter">
            <ContentStyle BackColor="Transparent" BorderStyle="None" />
            <Template>
                <px:PXLayoutRule ID="PXLayoutRule1" runat="server" StartColumn="True" LabelsWidth="S" ControlSize="M" />
                <px:PXDateTimeEdit ID="edFromDate" runat="server" CommitChanges="True" DataField="FromDate" LabelWidth="130px" />
            </Template>
        </px:PXFormView>
        <px:PXPanel ID="PXPanel1" runat="server" SkinID="Buttons">
            <px:PXButton ID="btnOK" runat="server" DialogResult="OK" Text="OK" />
            <px:PXButton ID="btnCancel" runat="server" DialogResult="Cancel" Text="Cancel" />
        </px:PXPanel>
    </px:PXSmartPanel>
</asp:Content>
