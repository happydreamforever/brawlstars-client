mergeInto(LibraryManager.library, {
  RWS_Connect: function(urlPtr, gameObjectPtr) {
    if (!window.__recoveredUnitySockets) window.__recoveredUnitySockets = { next: 1, sockets: {} };
    var store = window.__recoveredUnitySockets;
    var id = store.next++;
    var url = UTF8ToString(urlPtr);
    var go = UTF8ToString(gameObjectPtr);
    try {
      var socket = new WebSocket(url);
      store.sockets[id] = socket;
      socket.onopen = function() { SendMessage(go, 'RecoveredWsOnOpen', ''); };
      socket.onmessage = function(evt) {
        if (typeof evt.data === 'string') SendMessage(go, 'RecoveredWsOnMessage', evt.data);
      };
      socket.onerror = function() { SendMessage(go, 'RecoveredWsOnError', 'websocket error'); };
      socket.onclose = function() { delete store.sockets[id]; SendMessage(go, 'RecoveredWsOnClose', ''); };
      return id;
    } catch (e) {
      SendMessage(go, 'RecoveredWsOnError', String(e));
      return -1;
    }
  },
  RWS_Send: function(id, messagePtr) {
    var store = window.__recoveredUnitySockets;
    if (!store) return;
    var socket = store.sockets[id];
    if (socket && socket.readyState === WebSocket.OPEN) socket.send(UTF8ToString(messagePtr));
  },
  RWS_Close: function(id) {
    var store = window.__recoveredUnitySockets;
    if (!store) return;
    var socket = store.sockets[id];
    if (socket) { try { socket.close(); } catch (e) {} delete store.sockets[id]; }
  }
});
