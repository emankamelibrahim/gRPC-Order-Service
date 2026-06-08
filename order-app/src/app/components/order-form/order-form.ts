import { Component } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { NgFor, NgIf } from '@angular/common';
import { OrderService } from '../../services/order';

@Component({
  selector: 'app-order-form',
  templateUrl: './order-form.html',
  styleUrls: ['./order-form.css'],
  standalone: true,
  imports: [FormsModule, NgFor, NgIf]
})
export class OrderForm {
  orderId: number = 1;
  cusId: number = 1;
  items: { itemId: number, quantity: number }[] = [{ itemId: 1, quantity: 1 }];
  resultMsg: string = '';

  constructor(private orderService: OrderService) {}

  addItem() {
    this.items.push({ itemId: 1, quantity: 1 });
  }

  removeItem(index: number) {
    this.items.splice(index, 1);
  }

  async submitOrder() {
    try {
      const res = await this.orderService.placeOrder(this.orderId, this.cusId, this.items);
      this.resultMsg = res.getMsg();
    } catch (err: any) {
      this.resultMsg = err.message;
    }
  }
}