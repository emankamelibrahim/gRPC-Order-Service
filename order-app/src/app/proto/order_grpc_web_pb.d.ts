import * as grpcWeb from 'grpc-web';

import * as order_pb from './order_pb'; // proto import: "order.proto"


export class OrderGrpcClient {
  constructor (hostname: string,
               credentials?: null | { [index: string]: string; },
               options?: null | { [index: string]: any; });

  placeOrder(
    request: order_pb.PlaceOrderRequest,
    metadata: grpcWeb.Metadata | undefined,
    callback: (err: grpcWeb.RpcError,
               response: order_pb.PlaceOrderReply) => void
  ): grpcWeb.ClientReadableStream<order_pb.PlaceOrderReply>;

}

export class OrderGrpcPromiseClient {
  constructor (hostname: string,
               credentials?: null | { [index: string]: string; },
               options?: null | { [index: string]: any; });

  placeOrder(
    request: order_pb.PlaceOrderRequest,
    metadata?: grpcWeb.Metadata
  ): Promise<order_pb.PlaceOrderReply>;

}

