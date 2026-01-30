<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.Master" AutoEventWireup="true" CodeBehind="Admin-Insert.aspx.cs" Inherits="Assignment.Admin_Insert" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
    /* Page Description */
        .pgdesc {
            font-size: 24px;
            font-weight: bold;
            color: #333;
            margin-bottom: 20px;
            text-align: center;
        }

        /* Container for form */
        .insertcontainer {
            width: 60%;
            margin: 0 auto;
            padding: 20px;
            background-color: #f9f9f9;
            border-radius: 8px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
        }

        table {
            width: 100%;
            border-spacing: 10px;
        }

        

        /* Labels */
        .labels {
            font-size: 16px;
            margin-bottom: 8px;
            font-weight: bold;
        }

       

        /* Button */
        .btns {
            background-color: #007bff;
            color: white;
            padding: 12px 20px;
            font-size: 16px;
            font-weight: bold;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            transition: background-color 0.3s;
        }

        .btns:hover {
            background-color: #0056b3;
        }

        .btns:active {
            background-color: #004085;
        }

        /* Responsive Design for smaller screens */
        @media (max-width: 768px) {
            .insertcontainer {
                width: 90%;
            }

            table {
                width: 100%;
            }

            .textboxes, #txtProdDesc, .btns {
                width: 100%;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="pgdesc">
        INSERT NEW PRODUCTS
    </div>
    <div class="insertcontainer">
        <table>
            <tr>
                <td>
                    <asp:Label CssClass="labels" ID="lblID" runat="server" Text="Product ID"></asp:Label>
                </td>
                <td>
                    <asp:TextBox Style="width: 30%; height: 30px;  margin-bottom:20px;" ID="ProductID" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label CssClass="labels" ID="Label1" runat="server" Text="Product Name"></asp:Label>
                </td>
                <td>
                    <asp:TextBox Style=" width:100%; height:100%; margin-bottom:20px;" ID="txtProdName" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label CssClass="labels" ID="Label2" runat="server" Text="Category"></asp:Label>
                </td>
                <td>
                    <asp:TextBox Style="width: 30%; height: 30px; margin-bottom:20px; " ID="txtProdCategory" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label CssClass="labels" ID="Label3" runat="server" Text="Unit Price"></asp:Label>
                </td>
                <td>
                    <asp:TextBox Style="width: 30%; height: 30px;  margin-bottom:20px;" ID="txtProdPrice" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label CssClass="labels" ID="Label4" runat="server" Text="Quantity"></asp:Label>
                </td>
                <td>
                    <asp:TextBox Style="width: 30%; height: 30px; margin-bottom:20px;" ID="txtProdQuantity" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label CssClass="labels" ID="Label5" runat="server" Text="Image"></asp:Label>
                </td>
                <td>
                    <asp:FileUpload ID="FileUpload1" runat="server" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label CssClass="labels" ID="Label6" runat="server" Text="Description"></asp:Label>
                </td>
                <td>
                    <asp:TextBox Style="width: 100%; height: 80px; margin-top:20px;" ID="txtProdDesc" runat="server" TextMode="MultiLine"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button CssClass="btns" ID="btnInsertItems" runat="server" Text="Insert" OnClick="btnInsertItems_Click" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
