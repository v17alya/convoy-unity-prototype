mergeInto(LibraryManager.library, {
  // Tells the page the game is on screen: the page's loader waits for this event (TemplateData/loader.js).
  ConvoyGameReady: function () {
    window.dispatchEvent(new Event("convoy-game-ready"));
  },
});
