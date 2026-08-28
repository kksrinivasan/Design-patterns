<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="TrainSeatReport.aspx.cs" Inherits="projASPWebRailways.TrainSeatReport" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <br />
    <style>
     .ddl
        {
            border:2px solid #7d6754;
            border-radius:5px;
            padding:3px;
            -webkit-appearance: none; 
            background-image:url('Images/Arrowhead-Down-01.png');
            background-position:88px;
            background-repeat:no-repeat;
            text-indent: 0.01px;/*In Firefox*/
            text-overflow: '';/*In Firefox*/
        }
    </style>
    <center>
        <asp:Label runat="server" Width="200px" Font-Bold="True"> Train Name </asp:Label>
        <asp:DropDownList CssClass="ddl" ID="ddlTrainName" runat="server" AppendDataBoundItems="true" Width="150px" Height="30px" AutoPostBack="True" BackColor="#FFFFBD" Font-Bold="True" Font-Size="Medium" ForeColor="Black" OnSelectedIndexChanged="ddlTrainName_SelectedIndexChanged">
        </asp:DropDownList>
        <asp:Label runat="server" Width="200px" Font-Bold="True"> Available Status</asp:Label>
        <asp:DropDownList CssClass="ddl" ID="ddlAvailableStatus" runat="server" AppendDataBoundItems="true" Width="150px" Height="30px" AutoPostBack="True" BackColor="#FFFFBD" Font-Bold="True" Font-Size="Medium" ForeColor="Black" OnSelectedIndexChanged="ddlAvailableStatus_SelectedIndexChanged">
        </asp:DropDownList>
        <asp:Label runat="server" Width="200px" Font-Bold="True"> Date Of Journey</asp:Label>
        <asp:TextBox ID="dtpDateOfJourney" runat="server" TextMode="Date" OnTextChanged="dtpDateOfJourney_TextChanged"></asp:TextBox>
        <asp:Label runat="server" Width="200px" Font-Bold="True"> All Dates</asp:Label>
        <asp:CheckBox runat="server" ID = "chkAllDates" Checked="true" OnCheckedChanged="chkAllDates_CheckedChanged"/>
    </center>
    <br />
    <br />
    <center>
    <asp:DataGrid ID="dgvTrainSeatBookingMaster" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None">
        <AlternatingItemStyle BackColor="White" />
        <FooterStyle BackColor="#990000" ForeColor="White" Font-Bold="True" />
        <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
        <ItemStyle BackColor="#FFFBD6" ForeColor="#333333" />
        <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Center" />
        <SelectedItemStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="Navy" />
    </asp:DataGrid>
    </center>
</asp:Content>

