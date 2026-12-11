import * as signalR from "@microsoft/signalr";

export function connectOrderStatus(baseUrl, orderId, getAccessToken, onStatusUpdate, fetchOrderHttp) {
  const connection = new signalR.HubConnectionBuilder()
    .withUrl(`${baseUrl}/hubs/orders`, {
      accessTokenFactory: () => getAccessToken()
    })
    .withAutomaticReconnect([0, 2000, 5000, 10000])
    .build();

  let lastVersion = 0;

  connection.on("OrderStatusChanged", (payload) => {
    if (payload.version >= lastVersion) {
      lastVersion = payload.version;
      onStatusUpdate(payload);
    }
  });

  connection.onreconnected(async () => {
    await connection.invoke("Watch", orderId);
    const latest = await fetchOrderHttp(orderId);
    if (latest) {
      onStatusUpdate({ orderId: latest.id, status: latest.status, version: latest.version ?? lastVersion });
    }
  });

  async function start() {
    await connection.start();
    await connection.invoke("Watch", orderId);
  }

  function stop() {
    return connection.stop();
  }

  return { start, stop };
}
