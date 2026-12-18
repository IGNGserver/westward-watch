'use strict';
window.watch = (() => {
  const $ = id => document.getElementById(id);
  const canvas = $('game'), stick = $('stick');
  const held = new Set(), pointers = new Map(), pads = new Map(), blocked = new Set();
  const edges = new Set();
  const bindings = {
    KeyA: 'left', ArrowLeft: 'left', KeyD: 'right', ArrowRight: 'right',
    KeyW: 'up', ArrowUp: 'up', KeyS: 'down', ArrowDown: 'down',
    KeyF: 'fire', KeyE: 'use', Enter: 'use', Space: 'roll', Escape: 'pause'
  };
  let touch = navigator.maxTouchPoints > 0;
  let active = !document.hidden, interrupted = false, inMenu = true, ready = false;
  let lastHud = '', hintDevice = touch ? 'touch' : 'keys';
  let stickId = null, sx = 0, sy = 0;

  // Reserve the actual control bounds, including safe areas and the changing Safari toolbar.
  const main = document.querySelector('main');
  function fit() {
    const box = main.getBoundingClientRect();
    const stacked = box.width < 1.45 * box.height;
    main.classList.toggle('stacked', stacked);
    let margin = 0, width = box.width;
    if (touch && !inMenu) {
      const buttons = $('actions').getBoundingClientRect();
      if (stacked) margin = box.bottom - buttons.top + 16;
      else width -= 2 * (box.right - buttons.left + 6);
    }
    const field = $('field').style;
    field.marginBottom = margin + 'px';
    field.width = Math.min(width, (box.height - margin) * 16 / 9) + 'px';
  }
  new ResizeObserver(fit).observe(main);
  function layout() {
    document.body.classList.toggle('touch', touch);
    $('touch').hidden = !touch || inMenu;
    fit();
    $('keys').hidden = inMenu || hintDevice !== 'keys';
    $('pad').hidden = inMenu || hintDevice !== 'pad';
  }
  function hint(device) {
    if (device === hintDevice) return;
    hintDevice = device;
    layout();
  }
  layout();

  window.addEventListener('keydown', e => {
    const action = bindings[e.code];
    if (!active || !ready || !action || e.altKey || e.ctrlKey || e.metaKey || e.target.closest?.('a')) return;
    e.preventDefault();
    if (e.repeat || held.has(e.code)) return;
    held.add(e.code);
    edges.add(action);
    hint('keys');
  }, true);
  window.addEventListener('keyup', e => held.delete(e.code), true);

  function move(e) {
    const p = pointers.get(e.pointerId);
    if (!p) return;
    if (e.pointerType === 'mouse' && !(e.buttons & 1)) return release(e);
    if (p.action === 'move') {
      const r = stick.getBoundingClientRect();
      let x = e.clientX - r.left - r.width / 2, y = e.clientY - r.top - r.height / 2;
      const radius = r.width * .32, scale = Math.max(radius, Math.hypot(x, y));
      sx = x / scale;
      sy = y / scale;
      stick.firstElementChild.style.transform = 'translate(' + sx * radius + 'px,' + sy * radius + 'px)';
      if (Math.hypot(sx, sy) < .13) sx = sy = 0;
    } else if (p.action === 'aim') {
      const r = canvas.getBoundingClientRect();
      p.x = (e.clientX - r.left) * 640 / r.width;
      p.y = (e.clientY - r.top) * 360 / r.height;
    }
  }
  let tap = null;
  window.addEventListener('pointerdown', e => {
    if (e.pointerType === 'touch' && !touch) { touch = true; layout(); }
    if (!active || !ready || e.button !== 0) return;
    const element = e.target.closest('[data-action], canvas');
    if (!element) return;
    const action = element === canvas ? 'aim' : element.dataset.action;
    if (action === 'aim' && (inMenu || e.pointerType === 'touch')) return;
    if (action === 'move' && stickId !== null) return;
    e.preventDefault();
    if (e.pointerType === 'mouse') hint('keys');
    else hint('touch');
    if (action === 'move') stickId = e.pointerId;
    const p = {action, element};
    pointers.set(e.pointerId, p);
    element.setPointerCapture(e.pointerId);
    element.classList.add('down');
    move(e);
    if (action === 'aim') tap = p;
    else if (action !== 'move') edges.add(action);
  }, true);
  function release(e) {
    const p = pointers.get(e.pointerId);
    if (!p) return;
    pointers.delete(e.pointerId);
    if (stickId === e.pointerId) {
      stickId = null;
      sx = sy = 0;
      stick.firstElementChild.style.transform = '';
    }
    if (![...pointers.values()].some(other => other.element === p.element))
      p.element.classList.remove('down');
    if (e.type === 'pointercancel') {
      if (tap === p) tap = null;
      edges.delete(p.action);
    }
  }
  window.addEventListener('pointermove', move, true);
  for (const event of ['pointerup', 'pointercancel', 'lostpointercapture'])
    window.addEventListener(event, release, true);

  function clear() {
    held.clear();
    edges.clear();
    tap = null;
    for (const pointerId of pointers.keys()) release({pointerId});
    for (const index of pads.keys()) blocked.add(index);
    pads.clear();
  }
  function suspend() {
    active = false;
    interrupted = true;
    clear();
  }
  window.addEventListener('blur', suspend);
  window.addEventListener('pagehide', suspend);
  function resume() { active = !document.hidden; }
  window.addEventListener('focus', resume);
  window.addEventListener('pageshow', resume);
  document.addEventListener('visibilitychange', () => document.hidden ? suspend() : resume());

  function detach(index) {
    pads.delete(index);
    blocked.add(index);
  }
  window.addEventListener('gamepaddisconnected', e => detach(e.gamepad.index));
  const axis = value => Math.abs(value) > .2 ? value : 0;
  const isHeld = action => [...held].some(key => bindings[key] === action);

  function read() {
    if (!active || interrupted) {
      interrupted = false;
      return [0,0,0,0,0,0,0,0,0,1];
    }
    let x = sx + isHeld('right') - isHeld('left'), y = sy + isHeld('down') - isHeld('up');
    let aim = tap, direction = 0, fire = isHeld('fire') || edges.has('fire');
    for (const p of pointers.values()) {
      if (p.action === 'aim') aim = p;
      if (p.action === 'fire') fire = true;
    }
    let devices = [];
    try { devices = navigator.getGamepads?.() || []; } catch { /* policy may disable gamepads */ }
    const seen = new Set();
    for (const pad of devices) {
      if (!pad?.connected || pad.mapping !== 'standard') continue;
      const id = pad.index;
      seen.add(id);
      const down = i => !!pad.buttons[i]?.pressed;
      const dx = axis(pad.axes[0]) + down(15) - down(14);
      const dy = axis(pad.axes[1]) + down(13) - down(12);
      const right = axis(pad.axes[2]);
      const shoot = down(7) || down(2);
      const state = {use: down(3) || down(5), roll: down(0), pause: down(9)};
      const engaged = dx || dy || right || shoot || state.use || state.roll || state.pause;
      if (blocked.has(id)) {
        if (engaged) continue;
        blocked.delete(id);
      }
      const prev = pads.get(id);
      if (engaged && !prev?.engaged) hint('pad');
      for (const key of Object.keys(state))
        if (state[key] && !prev?.[key]) edges.add(key);
      pads.set(id, {...state, engaged});
      x += dx;
      y += dy;
      direction += right;
      fire ||= shoot;
    }
    for (const id of pads.keys()) if (!seen.has(id)) detach(id);
    if (!seen.size && hintDevice === 'pad') hint(touch ? 'touch' : 'keys');
    const scale = Math.max(1, Math.hypot(x, y));
    const values = [x / scale, y / scale, aim?.x ?? direction, aim?.y ?? 0, +!!aim,
      +!!(fire || aim), +edges.has('use'), +edges.has('roll'), +edges.has('pause'), 0];
    edges.clear();
    tap = null;
    return values;
  }

  function hud(phase, flags, hp, ammo, seconds, kills, enemies) {
    const key = [phase, flags, hp, ammo, seconds, kills, enemies].join();
    if (key === lastHud) return;
    lastHud = key;
    ready = true;
    const paused = flags & 1, near = flags & 2, supply = flags & 4;
    const menu = !!paused || phase === 0 || phase >= 6;
    if (inMenu !== menu) clear();
    inMenu = menu;
    layout();
    $('menu').hidden = !menu;
    $('pause').hidden = document.querySelector('header').hidden = menu;
    if (menu) {
      document.querySelector('h1').textContent = paused ? '暂时歇脚' :
        phase === 6 ? '并肩出城' : phase === 7 ? '防线失守' : '向西守望';
      $('message').textContent = paused ? '按暂停键或确认，继续这一程。' :
        phase >= 6 ? '击退 ' + kills + ' 人　·　剩余体力 ' + hp : '穿过长街，在城门为小满争取四十五秒。';
      $('go').hidden = $('hint').hidden = false;
      $('go').textContent = paused ? '继续守望' : phase >= 6 ? '重新出发' : '开始护送';
      return;
    }
    $('hp').textContent = hp;
    $('life').firstElementChild.style.width = hp + '%';
    $('ammo').textContent = flags & 8 ? '装填中…' : '火铳　' + '●'.repeat(ammo) + '○'.repeat(5 - ammo);
    const action = supply ? '补给' : near ? ['','牵手','入城','启动','','撤离'][phase] : '装填';
    $('use').textContent = action;
    $('roll').classList.toggle('cooling', !!(flags & 16));
    $('objective').textContent = ['', '接应小满', enemies ? '清除追兵' : '前往城门', '启动绞盘',
      '坚守　' + seconds + ' 秒', '带小满出城'][phase];
    $('detail').textContent = flags & 64 ? '落火！离开红色区域' : near || supply ? '交互 · ' + action :
      phase === 4 ? (flags & 32 ? '红光亮起时翻滚' : '右侧药包可补给一次') :
      enemies ? '按住开火　·　红光时翻滚' : '向金色标记靠近';
  }
  return {read, hud};
})();
