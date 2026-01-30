<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.Master" AutoEventWireup="true" CodeBehind="AdminUsers.aspx.cs" Inherits="Assignment.AdminUsers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .GVcontainer {
            height: auto;
            width: 100%; /* Adjust the width to be less than 100% to leave space on the sides */
            margin-top: 40px;
            margin-bottom: 40px;
            margin-left: auto; /* Centering */
            margin-right: auto; /* Centering */
            padding: 10px; /* Optional: Adds space inside the container */
        }

       
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="GVcontainer">
        <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False" DataKeyNames="Id" DataSourceID="SqlDataSource1" Height="341px" OnRowDeleting="gvUsers_RowDeleting" Width="1165px" BorderStyle="Solid" HorizontalAlign="Center">
            <Columns>
                <asp:BoundField DataField="Email" HeaderText="Email" SortExpression="Email" />
                <asp:BoundField DataField="First_Name" HeaderText="First_Name" SortExpression="First_Name" />
                <asp:BoundField DataField="Last_Name" HeaderText="Last_Name" SortExpression="Last_Name" />
                <asp:BoundField DataField="Id" HeaderText="Id" SortExpression="Id" />
                <asp:CommandField ShowDeleteButton="True" />
            </Columns>
        </asp:GridView>
    </div>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:TechhubDB %>" SelectCommand="SELECT [Id], [First_Name], [Last_Name], [Email] FROM [Registration]"></asp:SqlDataSource>
</asp:Content>
