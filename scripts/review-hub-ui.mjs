import { spawn } from 'node:child_process';
import { mkdir, mkdtemp, writeFile } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { existsSync } from 'node:fs';

const output = join(process.cwd(), '.ui-review');
const port = Number(process.env.UI_REVIEW_PORT || 3131);
const debugPort = port + 6100;
const base = 'http://127.0.0.1:' + port;
const debug = 'http://127.0.0.1:' + debugPort;
const edge = 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
const chrome = process.env.CHROME_PATH || (existsSync(edge) ? edge : 'C:/Program Files/Google/Chrome/Application/chrome.exe');
const processes = [];
const sleep = ms => new Promise(resolve => setTimeout(resolve, ms));
async function waitFor(url, attempts = 120) {
  for (let i = 0; i < attempts; i++) {
    try { if ((await fetch(url)).ok) return; } catch {}
    await sleep(1000);
  }
  throw new Error('Tempo esgotado ao iniciar ' + url);
}
try {
  await mkdir(output, { recursive: true });
  processes.push(spawn(process.execPath, ['node_modules/next/dist/bin/next', 'dev', '-p', String(port)], { windowsHide: true, stdio: 'ignore' }));
  await waitFor(base + '/login');
  const profile = await mkdtemp(join(tmpdir(), 'icf-ui-profile-'));
  processes.push(spawn(chrome, ['--headless=new', '--disable-gpu', '--no-first-run', '--remote-debugging-address=127.0.0.1', '--remote-debugging-port=' + debugPort, '--user-data-dir=' + profile, 'about:blank'], { windowsHide: true, stdio: 'ignore' }));
  await waitFor(debug + '/json/version', 20);
  const target = await (await fetch(debug + '/json/new?about:blank', { method: 'PUT' })).json();
  const socket = new WebSocket(target.webSocketDebuggerUrl);
  await new Promise((resolve, reject) => { socket.onopen = resolve; socket.onerror = reject; });
  let id = 0;
  const pending = new Map();
  socket.onmessage = event => {
    const message = JSON.parse(event.data);
    if (pending.has(message.id)) {
      const { resolve, reject } = pending.get(message.id);
      pending.delete(message.id);
      if (message.error) reject(new Error(message.error.message)); else resolve(message.result);
    }
  };
  function call(method, params = {}) {
    return new Promise((resolve, reject) => {
      const requestId = ++id;
      const timeout = setTimeout(() => {
        pending.delete(requestId);
        reject(new Error('Tempo esgotado no navegador: ' + method));
      }, 45000);
      pending.set(requestId, {
        resolve: value => { clearTimeout(timeout); resolve(value); },
        reject: error => { clearTimeout(timeout); reject(error); },
      });
      socket.send(JSON.stringify({ id: requestId, method, params }));
    });
  }
  await call('Page.enable');
  await call('Network.enable');
  for (const [name, email, password] of [
    ['client', 'cliente@icfhub.demo', 'Cliente@Demo2026'],
    ['admin', 'admin@icfhub.demo', 'Admin@Demo2026'],
  ]) {
    if (process.argv.includes('--admin') && name !== 'admin') continue;
    const response = await fetch(base + '/api/demo-auth', { method: 'POST', headers: { 'content-type': 'application/json' }, body: JSON.stringify({ email, password }) });
    if (!response.ok) throw new Error('Falha no acesso de demonstração: ' + name);
    const cookie = response.headers.get('set-cookie').split(';')[0];
    const separator = cookie.indexOf('=');
    await call('Network.setCookie', { name: cookie.slice(0, separator), value: cookie.slice(separator + 1), url: base });
    const { redirectTo } = await response.json();
    for (const [size, width, height] of [['desktop', 1440, 900], ['mobile', 390, 844]]) {
      await call('Emulation.setDeviceMetricsOverride', { width, height, deviceScaleFactor: 1, mobile: false });
      await call('Page.navigate', { url: base + redirectTo });
      await sleep(8000);
      await call('Runtime.evaluate', { expression: `Array.from(document.querySelectorAll('button')).find(b => b.textContent.includes('Rejeitar não necessários'))?.click()` });
      await sleep(1000);
      const styles = await call('Runtime.evaluate', { expression: `JSON.stringify(['.hub-topbar','.dashboard-tabs','.hub-nav-link'].map(s=>{const e=document.querySelector(s);return e&&[s,e.className,getComputedStyle(e).background,getComputedStyle(e).color]}))`, returnByValue: true });
      console.log(name, size, styles.result.value);
      const shot = await call('Page.captureScreenshot', { format: 'png' });
      await writeFile(join(output, name + '-' + size + '.png'), Buffer.from(shot.data, 'base64'));
      if (size === 'desktop') {
        const click = label => call('Runtime.evaluate', { expression: `Array.from(document.querySelectorAll('button')).find(b=>b.textContent.trim()===${JSON.stringify(label)})?.click()` });
        if (name === 'client') await click('Diagnóstico');
        await click(name === 'client' ? 'Marketing' : 'CRM e agenda');
        await sleep(2500);
        const detail = await call('Page.captureScreenshot', { format: 'png' });
        await writeFile(join(output, name + '-detail.png'), Buffer.from(detail.data, 'base64'));
        if (process.argv.includes('--all')) {
          const evaluate = expression => call('Runtime.evaluate', { expression, returnByValue: true });
          await evaluate(`document.querySelectorAll('.hub-nav-group-toggle[aria-expanded="false"]').forEach(b=>b.click())`);
          await sleep(500);
          const labels = (await evaluate(`Array.from(document.querySelectorAll('.hub-nav .hub-nav-link')).map(b=>b.textContent.trim())`)).result.value;
          for (const label of labels) {
            await evaluate(`Array.from(document.querySelectorAll('.hub-nav .hub-nav-link')).find(b=>b.textContent.trim()===${JSON.stringify(label)})?.click()`);
            await sleep(800);
            const heading = (await evaluate(`document.querySelector('.hub-page-heading h1')?.textContent`)).result.value;
            console.log(name, label, '→', heading);
          }
        }
      }
    }
  }
  socket.close();
  console.log(output);
} finally {
  for (const process of processes.reverse()) process.kill();
}
