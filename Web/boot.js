'use strict';
const statusLine = document.querySelector('#message');
function failed(error) {
  console.error(error);
  statusLine.textContent = '加载失败，请检查网络及 WebGL 2 支持后刷新。';
}
const loader = document.createElement('script');
loader.src = 'Build/{{LOADER}}';
loader.onerror = failed;
loader.onload = () => {
  createUnityInstance(document.querySelector('canvas'), {
    dataUrl: 'Build/{{DATA}}',
    frameworkUrl: 'Build/{{FRAMEWORK}}',
    codeUrl: 'Build/{{WASM}}',
    streamingAssetsUrl: 'StreamingAssets',
    companyName: 'IGNGserver',
    productName: 'Westward Watch',
    productVersion: '0.1',
    devicePixelRatio: Math.min(devicePixelRatio, 2)
  }, progress => {
    if (document.querySelector('#go').hidden)
      statusLine.textContent = '正在点灯　' + Math.floor(progress * 100) + '%';
  }).catch(failed);
};
document.body.appendChild(loader);
