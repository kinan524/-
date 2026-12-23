const { chromium } = require('playwright');
const assert = require('node:assert/strict');

(async () => {
  const browser = await chromium.launch({
    headless: true,
    args: ['--no-sandbox', '--use-gl=angle', '--use-angle=swiftshader', '--enable-webgl']
  });
  const page = await browser.newPage({ viewport: { width: 1440, height: 900 } });
  const pageErrors = [];
  page.on('pageerror', error => pageErrors.push(error.message));

  try {
    await page.goto('http://127.0.0.1:4173/', { waitUntil: 'networkidle', timeout: 60000 });
    await page.waitForFunction(() => window.__TOKYO_GAME_TEST__, { timeout: 30000 });
    const initial = await page.evaluate(() => window.__TOKYO_GAME_TEST__.getState());
    assert.ok(initial.rendererCanvas, 'Three.js canvas was not created');
    assert.ok(initial.webgl, 'WebGL context is unavailable');
    assert.ok(initial.buildings >= 20, 'City buildings are missing');
    assert.ok(initial.traffic >= 10, 'Traffic cars are missing');

    await page.screenshot({ path: 'artifacts/tokyo-before-start.png', timeout: 90000, animations: 'disabled', caret: 'hide' });
    await page.evaluate(() => document.getElementById('start').click());
    await page.keyboard.down('w');
    await page.waitForTimeout(1400);
    await page.keyboard.up('w');
    const p1 = await page.evaluate(() => window.__TOKYO_GAME_TEST__.getState());
    assert.ok(p1.started, 'Start button did not start the race');
    assert.ok(p1.player1.speed > 0, 'WASD player did not accelerate');

    await page.evaluate(() => document.getElementById('splitBtn').click());
    const split = await page.evaluate(() => window.__TOKYO_GAME_TEST__.getState());
    assert.equal(split.splitScreen, true, 'Split-screen mode did not activate');
    await page.keyboard.down('w');
    await page.keyboard.down('ArrowUp');
    await page.waitForTimeout(1400);
    await page.keyboard.up('ArrowUp');
    await page.keyboard.up('w');
    const both = await page.evaluate(() => window.__TOKYO_GAME_TEST__.getState());
    assert.ok(both.player2.speed > 0, 'Arrow-key player did not accelerate');
    assert.ok(both.player1.speed > 0, 'Player 1 stopped unexpectedly');
    await page.screenshot({ path: 'artifacts/tokyo-split-screen.png', timeout: 90000, animations: 'disabled', caret: 'hide' });

    await page.locator('#splitBtn').click();
    const single = await page.evaluate(() => window.__TOKYO_GAME_TEST__.getState());
    assert.equal(single.splitScreen, false, 'Could not return to single-player mode');
    assert.deepEqual(pageErrors, [], 'Browser JavaScript errors were reported');
    console.log(JSON.stringify({ result: 'PASS', initial, player1: p1.player1, split: both, singlePlayerMode: single.splitScreen }, null, 2));
  } finally {
    await browser.close();
  }
})().catch(error => {
  console.error(error);
  process.exit(1);
});
