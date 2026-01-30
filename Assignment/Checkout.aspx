<%@ Page Title="" Language="C#" MasterPageFile="~/AfterLogin.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="Assignment.Checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Checkout Page Styling */
        .checkout-container {
            max-width: 800px;
            margin: 20px auto;
            padding: 20px;
            background: #fff;
            border-radius: 8px;
            box-shadow: 0 0 10px rgba(0,0,0,0.1);
        }

        .receipt-table {
            width: 100%;
            border-collapse: collapse;
            margin: 20px 0;
        }

            .receipt-table th, .receipt-table td {
                border: 1px solid #ddd;
                padding: 12px;
                text-align: left;
            }

            .receipt-table th {
                background-color: #f8f9fa;
            }

        .grand-total {
            text-align: right;
            font-size: 18px;
            margin-top: 20px;
        }

        .message {
            color: #dc3545;
            font-size: 16px;
            margin: 20px 0;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="checkout-container">
        <h2>Order Confirmation</h2>

        <!-- Receipt Details -->
        <asp:Panel ID="pnlReceipt" runat="server" Visible="false">
            <div class="receipt">
                <p>Thank you for your purchase! Here are your order details:</p>

                <!-- Purchased Items -->
                <asp:Repeater ID="rptReceipt" runat="server">
                    <HeaderTemplate>
                        <table class="receipt-table">
                            <tr>
                                <th>Product</th>
                                <th>Quantity</th>
                                <th>Price</th>
                                <th>Total</th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("ProductName") %></td>
                            <td><%# Eval("Quantity") %></td>
                            <td><%# Eval("Price", "{0:C}") %></td>
                            <td><%# Eval("TotalPrice", "{0:C}") %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>

                <!-- Grand Total -->
                <div class="grand-total">
                    <strong>Grand Total:
                        <asp:Literal ID="litGrandTotal" runat="server"></asp:Literal></strong>
                </div>
            </div>
        </asp:Panel>

        <!-- Message if no receipt data -->
        <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="message"></asp:Label>
    </div>
</asp:Content>
