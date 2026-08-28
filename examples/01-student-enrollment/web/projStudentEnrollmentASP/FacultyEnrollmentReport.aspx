<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="FacultyEnrollmentReport.aspx.cs" Inherits="projStudentEnrollmentASP.FacultyEnrollmentReport" %>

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
            
            Faculty Name &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:DropDownList ID="cmbFacultyName" runat="server" CssClass="curvilinear-combo"/>                    
            <br />
            <br />
    </tr>
    <tr>
        <td>
            <center><asp:Button ID="Manipulate" Text ="Manipulate XML" OnClick="Manipulate_Click" runat="server" />
                <br />
            </center>
        </td>
    </tr>
    <tr>
    <td class="auto-style1">    
        <center>
        <asp:DataGrid ID="dgvFaculty" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None">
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

