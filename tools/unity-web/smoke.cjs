// Run only against an actual built site. No intercepted requests or substituted runtime.
const {chromium} = require('playwright');
const assert = require('node:assert/strict');

(async () => {
  const browser = await chromium.launch({executablePath:process.env.CHROMIUM || undefined});
  try {
    const page = await browser.newPage({viewport:{width:1280,height:720}});
    const errors = [];
    let wasm = false;
    page.on('pageerror', e => errors.push(e.message));
    page.on('console', m => { if (m.type() === 'error') console.error(m.text()); });
    page.on('response', r => {
      if (!r.ok()) errors.push(r.url() + ' ' + r.status());
      if (r.url().endsWith('.wasm') && r.headers()['content-type'] === 'application/wasm') wasm = true;
    });
    await page.goto(process.argv[2]);
    await page.locator('#go').waitFor({state:'visible', timeout:120000});
    assert.ok(wasm, 'No Unity WASM fetched');
    await page.click('#go');
    await page.waitForFunction(() => document.querySelector('#objective').textContent === '接应小满');
    await page.keyboard.down('KeyD');
    await page.waitForFunction(() => document.querySelector('#detail').textContent.includes('牵手'));
    await page.keyboard.up('KeyD');
    await page.keyboard.press('KeyE');
    await page.waitForFunction(() => document.querySelector('#objective').textContent === '清除追兵');
    await page.keyboard.down('KeyF');
    await page.waitForFunction(() => document.querySelector('#objective').textContent === '前往城门');
    await page.keyboard.up('KeyF');
    await page.keyboard.press('Escape');
    await page.locator('#go').waitFor({state:'visible'});
    assert.deepEqual(errors,[]);
    console.log('PASS: loaded Unity Web, started escort, cleared street and paused');
  } finally { await browser.close(); }
})().catch(error => { console.error(error); process.exitCode = 1; });
