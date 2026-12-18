mergeInto(LibraryManager.library, {
  WatchRead: function (ptr) {
    HEAPF32.set(window.watch.read(), ptr >>> 2);
  },
  WatchHud: function (phase, flags, hp, ammo, seconds, kills, enemies) {
    window.watch.hud(phase, flags, hp, ammo, seconds, kills, enemies);
  }
});
