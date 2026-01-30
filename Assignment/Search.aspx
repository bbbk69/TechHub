<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Search.aspx.cs" Inherits="Assignment.Search" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="assets/css/Search.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="py-5">
        <div class="container px-4 px-lg-5 mt-5">
            <h2 class="text-center mb-4">Search Results</h2>

            <div><asp:TextBox ID="txtSearch" runat="server" Style="display: none;"></asp:TextBox></div>

                <div class="row gx-4 gx-lg-5 row-cols-2 row-cols-md-3 row-cols-xl-4 justify-content-start">
                    <asp:Repeater ID="rptSearch" runat="server">
                        <ItemTemplate>
                            <div class="col mb-5">
                                <div class="card h-100">
                                    <!-- Clickable Image -->
                                    <asp:ImageButton
                                        ID="imgLaptop"
                                        runat="server"
                                        ImageUrl='<%# Eval("images") %>'
                                        AlternateText='<%# Eval("Name") %>'
                                        PostBackUrl='<%# "ProductDetails.aspx?ProductID=" + Eval("ProductID") %>'
                                        CssClass="card-img-top" />

                                    <div class="card-body p-4">
                                        <div class="text-left">
                                            <!-- Product Name -->
                                            <asp:Label ID="lblName" runat="server" Text='<%# Eval("Name") %>' CssClass="fw-bolder product-name"></asp:Label>
                                            <br />
                                            <!-- Product Price -->
                                            <asp:Label ID="lblPrice" runat="server" Text='<%# "$" + Eval("Price") %>' CssClass="fw-bolder" ForeColor="red"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
    </section>
</asp:Content>
