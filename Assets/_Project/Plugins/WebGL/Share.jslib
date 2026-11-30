// ShareButton から呼ぶ、ブラウザ側の処理。
// Unity はクリックを次のフレームで処理するので、そこで window.open するとポップアップブロックされることがある。
// ボタンを押し下げた時点でこれを呼び、次の pointerup（ブラウザのクリック処理の中）でタブを開く。
mergeInto(LibraryManager.library, {
  OpenUrlOnPointerUp: function (urlPtr) {
    var url = UTF8ToString(urlPtr);
    var open = function () {
      window.removeEventListener('pointerup', open, true);
      window.open(url, '_blank', 'noopener');
    };
    window.addEventListener('pointerup', open, true);
  }
});
