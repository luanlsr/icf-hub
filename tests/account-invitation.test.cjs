const { strict: assert } = require('node:assert');
const { readFileSync } = require('node:fs');
const test = require('node:test');
const { runInNewContext } = require('node:vm');
const ts = require('typescript');

const source = readFileSync(require.resolve('../src/lib/account-invitation.ts'), 'utf8');
const { outputText } = ts.transpileModule(source, {
  compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 },
});
const invitation = {
  kind: 'invite',
  tenantId: '920ec635-b6a9-4598-aae5-ea771c92d865',
  invitationId: '78604dd1-339d-4ce5-b1ab-164530e992c5',
};

function browserStorage() {
  const entries = new Map();
  return {
    getItem: key => entries.get(key) ?? null,
    setItem: (key, value) => entries.set(key, value),
    removeItem: key => entries.delete(key),
  };
}

function openTab(localStorage, now = 0) {
  const exports = {};
  runInNewContext(outputText, { exports, URLSearchParams, Date: { now: () => now }, window: { localStorage } });
  return exports;
}

test('retoma o convite em outra aba e limpa o retorno após o aceite', () => {
  const storage = browserStorage();
  const registrationTab = openTab(storage);
  const confirmationTab = openTab(storage);

  registrationTab.rememberAccountInvitation(invitation);
  const pending = confirmationTab.pendingAccountInvitation();
  assert.deepEqual({ ...pending }, invitation);
  assert.equal(confirmationTab.accountInvitationPath(pending),
    `/cliente#convite?tenantId=${invitation.tenantId}&invitationId=${invitation.invitationId}`);

  confirmationTab.forgetAccountInvitation(pending);
  assert.equal(registrationTab.pendingAccountInvitation(), null);
});

test('um aceite em outra aba preserva um convite mais recente', () => {
  const storage = browserStorage();
  const firstTab = openTab(storage);
  const secondTab = openTab(storage);
  const recent = { ...invitation, invitationId: '82ba6afa-edfe-453e-a8aa-bf0467299c98' };
  firstTab.rememberAccountInvitation(invitation);
  secondTab.rememberAccountInvitation(recent);
  firstTab.forgetAccountInvitation(invitation);
  assert.deepEqual({ ...firstTab.pendingAccountInvitation() }, recent);
});

test('ignora convites expirados e caminhos forjados no armazenamento', () => {
  const storage = browserStorage();
  openTab(storage).rememberAccountInvitation(invitation);
  assert.equal(openTab(storage, 24 * 60 * 60 * 1000).pendingAccountInvitation(), null);
  assert.equal(openTab(storage).pendingAccountInvitation(), null);

  storage.setItem('icf-hub:pending-invitation', JSON.stringify({ path: '//example.test', until: 1000 }));
  assert.equal(openTab(storage).pendingAccountInvitation(), null);
  assert.equal(openTab(storage).parseAccountInvitation(new URLSearchParams('tenantId=invalid&invitationId=invalid')), null);
});

test('armazenamento bloqueado mantém o fluxo de conta utilizável', () => {
  const blocked = () => { throw new Error('storage blocked'); };
  const tab = openTab({ getItem: blocked, setItem: blocked, removeItem: blocked });

  assert.doesNotThrow(() => tab.rememberAccountInvitation(invitation));
  assert.doesNotThrow(() => tab.forgetAccountInvitation(invitation));
  assert.equal(tab.pendingAccountInvitation(), null);
});
