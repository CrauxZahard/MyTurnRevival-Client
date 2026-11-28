.class public Lcom/eclip5e/myturn/RevivalPay;
.super Ljava/lang/Object;
.source "RevivalPay.java"

# Revival replacement for the Feiyu payment SDK (client/build.py patches FYCombine.bridgeCallFunc "doPay" to call this).
# No real money: the order JSON the game built (roleId, productId, orderId, extra, amount, currency...) is POSTed to our
# usercenter (/usercenter/pay), which charges crystals instead and delivers the product over the game connection
# (response1714). The result goes back to Unity like the SDK's own callback:
#   UnitySendMessage("FYSDK2BridgeCallback", "FYCombinePayCallback", {"status":"0" paid | "1" refused, "data":{"cp_order_id"}})
# __PAY_URL__ is replaced at build time per profile. Runs on Unity's thread (not the UI looper), so a short blocking request is
# allowed. Java equivalent:
#   int code = 1;
#   try { POST json; code = new JSONObject(readAll(conn.getInputStream())).optInt("code", 1); } catch (Exception e) { Log.w(...); }
#   JSONObject r = new JSONObject(); r.put("status", code == 0 ? "0" : "1");
#   JSONObject d = new JSONObject(); d.put("cp_order_id", info.optString("orderId")); r.put("data", d);
#   UnityPlayer.UnitySendMessage("FYSDK2BridgeCallback", "FYCombinePayCallback", r.toString());

.method public constructor <init>()V
    .registers 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V
    return-void
.end method

.method public static pay(Lorg/json/JSONObject;)V
    .registers 8

    const/4 v4, 0x1

    :try_start_0
    new-instance v0, Ljava/net/URL;
    const-string v1, "__PAY_URL__"
    invoke-direct {v0, v1}, Ljava/net/URL;-><init>(Ljava/lang/String;)V
    invoke-virtual {v0}, Ljava/net/URL;->openConnection()Ljava/net/URLConnection;
    move-result-object v0
    check-cast v0, Ljava/net/HttpURLConnection;
    const-string v1, "POST"
    invoke-virtual {v0, v1}, Ljava/net/HttpURLConnection;->setRequestMethod(Ljava/lang/String;)V
    const/4 v1, 0x1
    invoke-virtual {v0, v1}, Ljava/net/HttpURLConnection;->setDoOutput(Z)V
    const/16 v1, 0x1388
    invoke-virtual {v0, v1}, Ljava/net/HttpURLConnection;->setConnectTimeout(I)V
    invoke-virtual {v0, v1}, Ljava/net/HttpURLConnection;->setReadTimeout(I)V
    const-string v1, "Content-Type"
    const-string v2, "application/json"
    invoke-virtual {v0, v1, v2}, Ljava/net/HttpURLConnection;->setRequestProperty(Ljava/lang/String;Ljava/lang/String;)V
    invoke-virtual {v0}, Ljava/net/HttpURLConnection;->getOutputStream()Ljava/io/OutputStream;
    move-result-object v1
    invoke-virtual {p0}, Lorg/json/JSONObject;->toString()Ljava/lang/String;
    move-result-object v2
    const-string v3, "UTF-8"
    invoke-virtual {v2, v3}, Ljava/lang/String;->getBytes(Ljava/lang/String;)[B
    move-result-object v2
    invoke-virtual {v1, v2}, Ljava/io/OutputStream;->write([B)V
    invoke-virtual {v1}, Ljava/io/OutputStream;->close()V

    # body = new Scanner(conn.getInputStream(), "UTF-8").useDelimiter("\\A").next()
    invoke-virtual {v0}, Ljava/net/HttpURLConnection;->getInputStream()Ljava/io/InputStream;
    move-result-object v1
    new-instance v2, Ljava/util/Scanner;
    const-string v3, "UTF-8"
    invoke-direct {v2, v1, v3}, Ljava/util/Scanner;-><init>(Ljava/io/InputStream;Ljava/lang/String;)V
    const-string v3, "\\A"
    invoke-virtual {v2, v3}, Ljava/util/Scanner;->useDelimiter(Ljava/lang/String;)Ljava/util/Scanner;
    move-result-object v2
    invoke-virtual {v2}, Ljava/util/Scanner;->next()Ljava/lang/String;
    move-result-object v2
    invoke-virtual {v0}, Ljava/net/HttpURLConnection;->disconnect()V

    new-instance v3, Lorg/json/JSONObject;
    invoke-direct {v3, v2}, Lorg/json/JSONObject;-><init>(Ljava/lang/String;)V
    const-string v2, "code"
    const/4 v5, 0x1
    invoke-virtual {v3, v2, v5}, Lorg/json/JSONObject;->optInt(Ljava/lang/String;I)I
    move-result v4
    :try_end_0
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_0} :catch_0

    goto :goto_reply

    :catch_0
    move-exception v0
    const-string v1, "RevivalPay"
    invoke-virtual {v0}, Ljava/lang/Exception;->toString()Ljava/lang/String;
    move-result-object v0
    invoke-static {v1, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I
    const/4 v4, 0x1

    :goto_reply
    :try_start_1
    new-instance v0, Lorg/json/JSONObject;
    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V
    const-string v1, "status"
    if-nez v4, :refused
    const-string v2, "0"
    goto :status_set
    :refused
    const-string v2, "1"
    :status_set
    invoke-virtual {v0, v1, v2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;
    new-instance v1, Lorg/json/JSONObject;
    invoke-direct {v1}, Lorg/json/JSONObject;-><init>()V
    const-string v2, "cp_order_id"
    const-string v3, "orderId"
    invoke-virtual {p0, v3}, Lorg/json/JSONObject;->optString(Ljava/lang/String;)Ljava/lang/String;
    move-result-object v3
    invoke-virtual {v1, v2, v3}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;
    const-string v2, "data"
    invoke-virtual {v0, v2, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;
    const-string v1, "FYSDK2BridgeCallback"
    const-string v2, "FYCombinePayCallback"
    invoke-virtual {v0}, Lorg/json/JSONObject;->toString()Ljava/lang/String;
    move-result-object v3
    invoke-static {v1, v2, v3}, Lcom/unity3d/player/UnityPlayer;->UnitySendMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    :try_end_1
    .catch Ljava/lang/Exception; {:try_start_1 .. :try_end_1} :catch_1

    return-void

    :catch_1
    move-exception v0
    return-void
.end method
