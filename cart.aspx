<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="cart.aspx.cs" Inherits="cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div id="breadcrumb" class="clearfix">
				<div class="container">
					<div class="breadcrumb clearfix">
						<ul class="ul-breadcrumb">
							<li><a href="Default.aspx" title="Home">Home</a></li>
							<li><span>shopping cart</span></li>
						</ul>
						<h2 class="bread-title">Shopping cart</h2>
					</div>
				</div>
			</div>

	<div id="columns" class="columns-container" style="padding-bottom:50px;">
				<div class="container">
					<div id="order-detail-content" class="table_block table-responsive">
						<table id="cart_summary" class="table table-bordered">
							<thead>
								<tr>
									<th class="cart_delete last_item">&nbsp;</th>
									<th class="cart_product first_item">Product</th>
									<th class="cart_description item">Description</th>
									<th class="cart_unit item text-right">Unit price</th>
									<th class="cart_quantity item text-center">Qty</th>
									<th class="cart_total item text-right">Total</th>
								</tr>
							</thead>
							<tbody>
								<tr>
									<td class="cart_delete text-center">
										<a title="Remove this item" class="remove" href="#">
											<i class="fa fa-times"></i>
										</a>
									</td>
									<td class="cart_product">
										<a href="product-detail.aspx">
											<img width="80" height="107" alt="" class="img-responsive" src="img/product/1.jpg">
										</a>
									</td>
									<td class="cart_description">
										<a href="page-detail-wines.html">Tulipa floriade - red</a>
									</td>
									<td class="cart_unit text-right">
										<span class="amount">₹299</span>
									</td>
									<td class="cart_quantity text-center">                                     
										<div class="quantity">
											<input type="button" class="minus" value="-">
											<input type="text" class="input-text qty text" title="Qty" value="1" name="quantity">
											<input type="button" class="plus" value="+">
										</div>
									</td>
									<td class="cart_total text-right">
										<span class="amount">₹299</span>
									</td>
								</tr>
								 <tr>
									<td class="cart_delete text-center">
										<a title="Remove this item" class="remove" href="#">
											<i class="fa fa-times"></i>
										</a>
									</td>
									<td class="cart_product">
										<a href="product-detail.aspx">
											<img width="80" height="107" alt="" class="img-responsive" src="img/product/2.jpg">
										</a>
									</td>
									<td class="cart_description">
										<a href="page-detail-wines.html">Tulipa floriade - red</a>
									</td>
									<td class="cart_unit text-right">
										<span class="amount">₹299</span>
									</td>
									<td class="cart_quantity text-center">                                     
										<div class="quantity">
											<input type="button" class="minus" value="-">
											<input type="text" class="input-text qty text" title="Qty" value="1" name="quantity">
											<input type="button" class="plus" value="+">
										</div>
									</td>
									<td class="cart_total text-right">
										<span class="amount">₹299</span>
									</td>
								</tr>
								 <tr>
									<td class="cart_delete text-center">
										<a title="Remove this item" class="remove" href="#">
											<i class="fa fa-times"></i>
										</a>
									</td>
									<td class="cart_product">
										<a href="product-detail.aspx">
											<img width="80" height="107" alt="" class="img-responsive" src="img/product/3.jpg">
										</a>
									</td>
									<td class="cart_description">
										<a href="page-detail-wines.html">Tulipa floriade - red</a>
									</td>
									<td class="cart_unit text-right">
										<span class="amount">₹299</span>
									</td>
									<td class="cart_quantity text-center">                                     
										<div class="quantity">
											<input type="button" class="minus" value="-">
											<input type="text" class="input-text qty text" title="Qty" value="1" name="quantity">
											<input type="button" class="plus" value="+">
										</div>
									</td>
									<td class="cart_total text-right">
										<span class="amount">₹299</span>
									</td>
								</tr>
							</tbody>
							<tfoot>
								<tr>
									<td rowspan="3" colspan="3"></td>
									<td colspan="2" class="text-right">Total products</td>
									<td colspan="1" class="price text-right" id="total_product">₹897</td>
								</tr>
								<tr class="cart_total_delivery">
									<td colspan="2" class="text-right">Total shipping</td>
									<td colspan="1" class="price text-right" id="total_shipping">₹7.00</td>
								</tr>
								<tr class="cart_total_price">
									<td colspan="2" class="total_price_container text-right">
										<span>Total</span>
										<div class="hookDisplayProductPriceBlock-price"></div>
									</td>
									<td colspan="1" class="price text-right" id="total_price_container">
										<span id="total_price">₹904</span>
									</td>
								</tr>
							</tfoot>
						</table>
					</div><!-- end order-detail-content -->
					<div class="cart_navigation">
						<a href="checkout.aspx" class="button btn btn-primary standard-checkout pull-right" title="Proceed to checkout">
							<span>Proceed to checkout</span>
							<i class="fa fa-angle-right ml-xs"></i>
						</a>
					</div>
				</div> 
			</div>
</asp:Content>

