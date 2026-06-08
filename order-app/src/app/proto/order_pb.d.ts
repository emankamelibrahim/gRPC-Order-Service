import * as jspb from 'google-protobuf'



export class OrderItemInput extends jspb.Message {
  getItemid(): number;
  setItemid(value: number): OrderItemInput;

  getQuantity(): number;
  setQuantity(value: number): OrderItemInput;

  serializeBinary(): Uint8Array;
  toObject(includeInstance?: boolean): OrderItemInput.AsObject;
  static toObject(includeInstance: boolean, msg: OrderItemInput): OrderItemInput.AsObject;
  static serializeBinaryToWriter(message: OrderItemInput, writer: jspb.BinaryWriter): void;
  static deserializeBinary(bytes: Uint8Array): OrderItemInput;
  static deserializeBinaryFromReader(message: OrderItemInput, reader: jspb.BinaryReader): OrderItemInput;
}

export namespace OrderItemInput {
  export type AsObject = {
    itemid: number;
    quantity: number;
  };
}

export class PlaceOrderRequest extends jspb.Message {
  getOrderid(): number;
  setOrderid(value: number): PlaceOrderRequest;

  getCusid(): number;
  setCusid(value: number): PlaceOrderRequest;

  getItemsList(): Array<OrderItemInput>;
  setItemsList(value: Array<OrderItemInput>): PlaceOrderRequest;
  clearItemsList(): PlaceOrderRequest;
  addItems(value?: OrderItemInput, index?: number): OrderItemInput;

  serializeBinary(): Uint8Array;
  toObject(includeInstance?: boolean): PlaceOrderRequest.AsObject;
  static toObject(includeInstance: boolean, msg: PlaceOrderRequest): PlaceOrderRequest.AsObject;
  static serializeBinaryToWriter(message: PlaceOrderRequest, writer: jspb.BinaryWriter): void;
  static deserializeBinary(bytes: Uint8Array): PlaceOrderRequest;
  static deserializeBinaryFromReader(message: PlaceOrderRequest, reader: jspb.BinaryReader): PlaceOrderRequest;
}

export namespace PlaceOrderRequest {
  export type AsObject = {
    orderid: number;
    cusid: number;
    itemsList: Array<OrderItemInput.AsObject>;
  };
}

export class PlaceOrderReply extends jspb.Message {
  getSuccess(): boolean;
  setSuccess(value: boolean): PlaceOrderReply;

  getMsg(): string;
  setMsg(value: string): PlaceOrderReply;

  serializeBinary(): Uint8Array;
  toObject(includeInstance?: boolean): PlaceOrderReply.AsObject;
  static toObject(includeInstance: boolean, msg: PlaceOrderReply): PlaceOrderReply.AsObject;
  static serializeBinaryToWriter(message: PlaceOrderReply, writer: jspb.BinaryWriter): void;
  static deserializeBinary(bytes: Uint8Array): PlaceOrderReply;
  static deserializeBinaryFromReader(message: PlaceOrderReply, reader: jspb.BinaryReader): PlaceOrderReply;
}

export namespace PlaceOrderReply {
  export type AsObject = {
    success: boolean;
    msg: string;
  };
}

