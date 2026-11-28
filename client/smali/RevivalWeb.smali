.class public Lcom/eclip5e/myturn/RevivalWeb;
.super Ljava/lang/Object;
.source "RevivalWeb.java"

# Revival replacement for the Feiyu SDK's account and support pages (client/build.py patch_links):
#   FYCombine.bridgeCallFunc("doUserCenter") -> userCenter(): the website's account page (Penumbra sign-in, account linking)
#   FYService.bridgeCallFunc("showService")  -> support(): the website
# Java equivalent: Activity a = UnityPlayer.currentActivity;
#   a.startActivity(new Intent(Intent.ACTION_VIEW, Uri.parse(url)).addFlags(FLAG_ACTIVITY_NEW_TASK));
# __SITE_URL__ is replaced at build time per profile.

.method public constructor <init>()V
    .registers 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V
    return-void
.end method

.method public static open(Ljava/lang/String;)V
    .registers 5
    :try_start_0
    sget-object v0, Lcom/unity3d/player/UnityPlayer;->currentActivity:Landroid/app/Activity;
    if-eqz v0, :cond_0
    new-instance v1, Landroid/content/Intent;
    const-string v2, "android.intent.action.VIEW"
    invoke-static {p0}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;
    move-result-object v3
    invoke-direct {v1, v2, v3}, Landroid/content/Intent;-><init>(Ljava/lang/String;Landroid/net/Uri;)V
    const/high16 v2, 0x10000000
    invoke-virtual {v1, v2}, Landroid/content/Intent;->addFlags(I)Landroid/content/Intent;
    invoke-virtual {v0, v1}, Landroid/app/Activity;->startActivity(Landroid/content/Intent;)V
    :cond_0
    :try_end_0
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_0} :catch_0
    return-void
    :catch_0
    move-exception v0
    const-string v1, "RevivalWeb"
    invoke-virtual {v0}, Ljava/lang/Exception;->toString()Ljava/lang/String;
    move-result-object v2
    invoke-static {v1, v2}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I
    return-void
.end method

.method public static support()V
    .registers 1
    const-string v0, "__SITE_URL__/"
    invoke-static {v0}, Lcom/eclip5e/myturn/RevivalWeb;->open(Ljava/lang/String;)V
    return-void
.end method

.method public static userCenter()V
    .registers 1
    const-string v0, "__SITE_URL__/account.html"
    invoke-static {v0}, Lcom/eclip5e/myturn/RevivalWeb;->open(Ljava/lang/String;)V
    return-void
.end method
