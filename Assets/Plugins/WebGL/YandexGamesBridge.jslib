mergeInto(LibraryManager.library, {
  YG_Init: function (objectNamePtr) {
    const objectName = UTF8ToString(objectNamePtr);

    if (window.ysdk) {
      SendMessage(objectName, "OnYandexSdkReady");
      return;
    }

    if (!window.YaGames || !window.YaGames.init) {
      console.warn("Yandex Games SDK script is not loaded.");
      SendMessage(objectName, "OnYandexAdError", "Yandex Games SDK script is not loaded.");
      return;
    }

    window.YaGames.init()
      .then((ysdk) => {
        window.ysdk = ysdk;
        SendMessage(objectName, "OnYandexSdkReady");
      })
      .catch((error) => {
        console.warn("Yandex Games SDK init failed", error);
        SendMessage(objectName, "OnYandexAdError", String(error));
      });
  },

  YG_ShowFullscreenAd: function (objectNamePtr) {
    const objectName = UTF8ToString(objectNamePtr);

    if (!window.ysdk || !window.ysdk.adv) {
      SendMessage(objectName, "OnYandexAdError", "Yandex SDK is not ready.");
      SendMessage(objectName, "OnFullscreenAdClosed", "false");
      return;
    }

    window.ysdk.adv.showFullscreenAdv({
      callbacks: {
        onClose: function (wasShown) {
          SendMessage(objectName, "OnFullscreenAdClosed", wasShown ? "true" : "false");
        },
        onError: function (error) {
          console.warn("Fullscreen ad error", error);
          SendMessage(objectName, "OnYandexAdError", String(error));
          SendMessage(objectName, "OnFullscreenAdClosed", "false");
        }
      }
    });
  },

  YG_ShowRewardedAd: function (objectNamePtr) {
    const objectName = UTF8ToString(objectNamePtr);

    if (!window.ysdk || !window.ysdk.adv) {
      SendMessage(objectName, "OnYandexAdError", "Yandex SDK is not ready.");
      return;
    }

    window.ysdk.adv.showRewardedVideo({
      callbacks: {
        onRewarded: function () {
          SendMessage(objectName, "OnRewardedAdRewarded");
        },
        onError: function (error) {
          console.warn("Rewarded ad error", error);
          SendMessage(objectName, "OnYandexAdError", String(error));
        }
      }
    });
  },

  YG_ShowBannerAd: function () {
    if (window.ysdk && window.ysdk.adv && window.ysdk.adv.showBannerAdv) {
      window.ysdk.adv.showBannerAdv();
    }
  },

  YG_HideBannerAd: function () {
    if (window.ysdk && window.ysdk.adv && window.ysdk.adv.hideBannerAdv) {
      window.ysdk.adv.hideBannerAdv();
    }
  }
});
