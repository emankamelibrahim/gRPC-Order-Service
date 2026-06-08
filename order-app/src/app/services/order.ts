import { Injectable } from '@angular/core';
import { OrderGrpcClient } from '../proto/order_grpc_web_pb';
import { PlaceOrderRequest, OrderItemInput } from '../proto/order_pb';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private client: OrderGrpcClient;

  constructor() {
    this.client = new OrderGrpcClient('https://localhost:7293', null, null);
  }

placeOrder(orderId: number, cusId: number, items: { itemId: number, quantity: number }[]): Promise<any> {
  const request = new PlaceOrderRequest();
  request.setOrderid(orderId);
  request.setCusid(cusId);

  const orderItems = items.map(i => {
    const item = new OrderItemInput();
    item.setItemid(i.itemId);
    item.setQuantity(i.quantity);
    return item;
  });

  request.setItemsList(orderItems);

  return new Promise((resolve, reject) => {
    this.client.placeOrder(request, undefined, (err: any, response: any) => {
      if (err) reject(err);
      else resolve(response);
    });
  });
}}