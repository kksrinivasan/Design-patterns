<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="StudentEnrollmentReport.aspx.cs" Inherits="projStudentEnrollmentASP.StudentEnrollmentReport" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

    <br />
    <br />
    <table>
        <tr>
           <td class="auto-style1"> Enrollment Id &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:DropDownList ID="cmbEnrollment" runat="server" CssClass="curvilinear-combo"/>                    
           &nbsp &nbsp    <asp:CheckBox ID="chkAllEnrollment" runat="server" />
               </tr>
        <tr>
            <td class="auto-style1"> 
                
                Student Name &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:DropDownList ID="cmbStudentName" runat="server" CssClass="curvilinear-combo"/>                    
                <br />
                <br />
        </tr>
        <tr>
            <td>
                <center><asp:Button ID="Manipulate" Text ="Manipulate XML" OnClick="Manipulate_Click" runat="server" /></center>
                <br />
            </td>
        </tr>
        <tr>
        <td class="auto-style1">    
            <center>
            <asp:DataGrid ID="dgvStudent" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None">
                <AlternatingItemStyle BackColor="White" />
                <FooterStyle BackColor="#990000" ForeColor="White" Font-Bold="True" />
                <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
                <ItemStyle BackColor="#FFFBD6" ForeColor="#333333" />
                <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Center" />
                <SelectedItemStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="Navy" />
            </asp:DataGrid>
            </center>
        </td>
        </tr>
     </table>
</asp:Content>

