import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';

interface Product {
  productId: string;
  name: string;
  description: string;
  price: number;
  stock: number;
}

interface OrderResponse {
  order: any;
  payment: any;
}

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  products: Product[] = [];
  selectedProduct: Product | null = null;
  orderResult: OrderResponse | null = null;
  loading = false;

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.http.get<Product[]>('/api/products').subscribe(data => this.products = data);
  }

  selectProduct(product: Product) {
    this.selectedProduct = product;
    this.orderResult = null;
  }

  placeOrder() {
    if (!this.selectedProduct) return;

    this.loading = true;
    const order = {
      userId: '00000000-0000-0000-0000-000000000001',
      totalAmount: this.selectedProduct.price,
      items: [
        {
          productId: this.selectedProduct.productId,
          name: this.selectedProduct.name,
          quantity: 1,
          unitPrice: this.selectedProduct.price
        }
      ]
    };

    this.http.post<OrderResponse>('/api/orders', order)
      .subscribe(result => {
        this.orderResult = result;
        this.loading = false;
      }, () => {
        this.loading = false;
      });
  }
}
