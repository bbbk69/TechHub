<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.Master" AutoEventWireup="true" CodeBehind="Admin-Update.aspx.cs" Inherits="Assignment.Admin_Update" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">

    <style>
        /* Container for the GridView */
        .gvContainer {
            width: 100%;
            border: 1px solid #ccc;
            margin-top: 40px;
            margin-bottom: 40px;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
            padding: 20px;
            background-color: #f9f9f9;
        }

        /* Styling for GridView */
        .GridViewRow {
            font-family: Arial, sans-serif;
            font-size: 14px;
        }

            /* Header Styling */
            .GridViewRow th {
                background-color: lightgrey;
                color: black;
                text-align: left;
                padding: 12px 15px;
                border-radius: 5px 5px 0 0;
            }

            .GridViewRow td {
                padding: 12px 15px;
                text-align: left;
                border-bottom: 1px solid #ddd;
            }

            /* Hover effect for rows */
            .GridViewRow tr:hover {
                background-color: #f1f1f1;
            }


            /* Label and Input Fields */
            .GridViewRow label, .GridViewRow .editTextBox {
                font-family: Arial, sans-serif;
                font-size: 14px;
                padding: 8px;
            }

        /* Input field styling */
        .editTextBox {
            width: 100%;
            padding: 8px;
            border-radius: 5px;
            border: 1px solid #ccc;
            font-size: 14px;
            margin-bottom: 10px;
        }

        /* File upload and image styling */
        .GridViewRow .fileUpload {
            font-size: 14px;
        }

        /* Image styling */
        .GridViewRow img {
            max-width: 100px;
            max-height: 100px;
            border-radius: 5px;
            object-fit: cover;
        }

        /* Style for alternating row colors */
        .GridViewRow tr:nth-child(even) {
            background-color: #f9f9f9;
        }

        /* Footer Style */
        .GridViewRow .footer {
            background-color: #4CAF50;
            color: white;
            font-weight: bold;
            text-align: center;
            padding: 15px;
            border-radius: 0 0 8px 8px;
        }



  
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="gvContainer">
        <asp:GridView ID="gvProducts" runat="server" DataKeyNames="ProductID" AutoGenerateColumns="False" OnRowEditing="gvProducts_RowEditing"
            OnRowUpdating="gvProducts_RowUpdating" OnRowCancelingEdit="gvProducts_RowCancelingEdit" OnRowDeleting="gvProducts_RowDeleting" OnSelectedIndexChanged="gvProducts_SelectedIndexChanged" CssClass="GridViewRow" CellPadding="4" ForeColor="#333333" GridLines="None" ShowFooter="True">
            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
            <Columns>
                <asp:BoundField DataField="ProductID" HeaderText="Product ID" ReadOnly="True" />
                <asp:TemplateField HeaderText="Image">
                    <ItemTemplate>
                        <img src='<%# Eval("images") %>' alt="Product Image" style="width: 100px; height: 100px;" />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:FileUpload ID="FileUploadEdit" runat="server" />
                        <br />
                        <asp:Label ID="lblCurrentImage" runat="server" Text='<%# Eval("images") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Name">
                    <ItemTemplate>
                        <asp:Label ID="lblName"  runat="server" Text='<%# Eval("Name") %>' />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtProductName" TextMode="MultiLine" Rows="5" Columns="30" runat="server" Text='<%# Eval("Name") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Category">
                    <ItemTemplate>
                        <asp:Label ID="lblCategory" runat="server" Text='<%# Eval("Category") %>' />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtCategory" Style="width: 150px;" runat="server" Text='<%# Eval("Category") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Price">
                    <ItemTemplate>
                        <asp:Label ID="lblPrice" runat="server" Text='<%# Eval("Price") %>' />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtPrice" Style="width: 150px;" runat="server" Text='<%# Eval("Price") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Quantity">
                    <ItemTemplate>
                        <asp:Label ID="lblQuantity" runat="server" Text='<%# Eval("Quantity") %>' />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtQuantity" Style="width: 150px;" runat="server" Text='<%# Eval("Quantity") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Description">
                    <ItemTemplate>
                        <asp:Label ID="lblDescription"  runat="server" Text='<%# Eval("Description") %>' />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtDescription" TextMode="MultiLine" Rows="6" Columns="40" runat="server" Text='<%# Eval("Description") %>' />
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
            </Columns>

        </asp:GridView>
    </div>


</asp:Content>
