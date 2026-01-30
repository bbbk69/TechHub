<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="Assignment.index" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="assets/css/index.css" rel="stylesheet"/>
    <script src="https://code.jquery.com/jquery-3.6.4.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/@popperjs/core@2.11.8/dist/umd/popper.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.min.js"></script>
    <link href="https://fonts.googleapis.com/icon?family=Material+Icons" rel="stylesheet">


</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Header-->
    <header class=" py-4">
        <div class="container px-4 px-lg-5 my-0">
            <div id="carouselExampleIndicators" class="carousel slide" data-ride="carousel">
                <ol class="carousel-indicators">
                    <li data-target="#carouselExampleIndicators" data-slide-to="0" class="active"></li>
                    <li data-target="#carouselExampleIndicators" data-slide-to="1"></li>
                    <li data-target="#carouselExampleIndicators" data-slide-to="2"></li>
                </ol>
                <div class="carousel-inner">
                    <div class="carousel-item active">
                        <img class="d-block w-100" src="images/carousel1.png" alt="First slide">
                    </div>
                    <div class="carousel-item">
                        <img class="d-block w-100" src="images/carousel2.png" alt="Second slide">
                    </div>
                    <div class="carousel-item">
                        <img class="d-block w-100" src="images/carousel3.jpg" alt="Third slide">
                    </div>
                </div>
            </div>
        </div>
    </header>

    <!-- Combined Latest Releases Section -->
    <section class="py-3">
        <div class="container px-4 px-lg-5 mt-5">
            <div class="category mb-5">
                <h4 class ="mb-4 text-center">Latest Releases</h4>
                <div class="row gx-4 gx-lg-5 row-cols-2 row-cols-md-3 row-cols-xl-4 justify-content-start">

                    <!-- Laptops Section -->
                    <asp:Repeater ID="rptLaptops2" runat="server">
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
                                            <asp:Label ID="lblLaptopName" runat="server" Text='<%# Eval("Name") %>' CssClass="fw-bolder"></asp:Label>
                                            <br />
                                            <!-- Product Price -->
                                            <asp:Label ID="lblLaptopPrice" runat="server" Text='<%# "$" + Eval("Price") %>' CssClass="fw-bolder card-price" ForeColor="red"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>

                    <!-- Peripherals Section -->
                    <asp:Repeater ID="rptPeripherals2" runat="server">
                        <ItemTemplate>
                            <div class="col mb-5">
                                <div class="card h-100">
                                    <!-- Clickable Image -->
                                    <asp:ImageButton
                                        ID="imgPeripheral"
                                        runat="server"
                                        ImageUrl='<%# Eval("Images") %>'
                                        AlternateText='<%# Eval("Name") %>'
                                        PostBackUrl='<%# "ProductDetails.aspx?ProductID=" + Eval("ProductID") %>'
                                        CssClass="card-img-top" />

                                    <div class="card-body p-4">
                                        <div class="text-left">
                                            <!-- Product Name -->
                                            <asp:Label ID="lblPeripheralName" runat="server" Text='<%# Eval("Name") %>' CssClass="fw-bolder"></asp:Label>
                                            <br />
                                            <!-- Product Price -->
                                            <asp:Label ID="lblPeripheralPrice" runat="server" Text='<%# "$" + Eval("Price") %>' CssClass="fw-bolder card-price" ForeColor="red"> </asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </section>

    <!-- Laptop Section -->
    <section class="py-3">
        <div class="container px-4 px-lg-5 mt-5">
            <div class="category mb-5">
                <h4 class="mb-4 text-center">Laptops & Notebooks</h4>
                <div class="row gx-4 gx-lg-5 row-cols-2 row-cols-md-3 row-cols-xl-4 justify-content-start">
                    <asp:Repeater ID="rptLaptops" runat="server">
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
                                            <asp:Label ID="lblLaptopName" runat="server" Text='<%# Eval("Name") %>' CssClass="fw-bolder"></asp:Label>
                                            <br />
                                            <!-- Product Price -->
                                            <asp:Label ID="lblLaptopPrice" runat="server" Text='<%# "$" + Eval("Price") %>' CssClass="fw-bolder card-price" ForeColor="red"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </section>

    <!-- Peripherals Section -->
    <section class="py-3">
        <div class="container px-4 px-lg-5 mt-5">
            <div class="category mb-5">
                <h4 class="mb-4 text-center">Peripherals</h4>
                <div class="row gx-4 gx-lg-5 row-cols-2 row-cols-md-3 row-cols-xl-4 justify-content-start">
                    <asp:Repeater ID="rptPeripherals" runat="server">
                        <ItemTemplate>
                            <div class="col mb-5">
                                <div class="card h-100">
                                    <!-- Clickable Image -->
                                    <asp:ImageButton
                                        ID="imgPeripheral"
                                        runat="server"
                                        ImageUrl='<%# Eval("Images") %>'
                                        AlternateText='<%# Eval("Name") %>'
                                        PostBackUrl='<%# "ProductDetails.aspx?ProductID=" + Eval("ProductID") %>'
                                        CssClass="card-img-top" />

                                    <div class="card-body p-4">
                                        <div class="text-left">
                                            <!-- Product Name -->
                                            <asp:Label ID="lblPeripheralName" runat="server" Text='<%# Eval("Name") %>' CssClass="fw-bolder"></asp:Label>
                                            <br />
                                            <!-- Product Price -->
                                            <asp:Label ID="lblPeripheralPrice" runat="server" Text='<%# "$" + Eval("Price") %>' CssClass="fw-bolder card-price" ForeColor="red"> </asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </section>


</asp:Content>
