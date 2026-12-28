const { strict: assert } = require('node:assert');
const { readFileSync } = require('node:fs');
const test = require('node:test');
const { runInNewContext } = require('node:vm');
const ts = require('typescript');
const fixture = require('../src/lib/demo-data.json');

const source = readFileSync(require.resolve('../src/lib/demo-store.ts'), 'utf8');
const { outputText } = ts.transpileModule(source, {
  compilerOptions: { module: ts.ModuleKind.CommonJS, esModuleInterop: true, target: ts.ScriptTarget.ES2022 },
});

function openTab(localStorage) {
  const exports = {};
  runInNewContext(outputText, {
    exports,
    require: path => {
      assert.equal(path, './demo-data.json');
      return fixture;
    },
    window: { localStorage },
  });
  return exports;
}

function loadWorkModel() {
  const exports = {};
  const source = readFileSync(require.resolve('../src/lib/work-records.ts'), 'utf8');
  runInNewContext(ts.transpileModule(source, {
    compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 },
  }).outputText, { exports });
  return exports;
}

test('uma gravação de projeto e tarefa usa o último JSON salvo por outra aba', () => {
  let raw = null;
  let writes = 0;
  const storage = {
    getItem: () => raw,
    setItem: (_key, value) => {
      raw = value;
      writes++;
    },
  };
  const first = openTab(storage);
  const second = openTab(storage);
  first.readDemoState('projects');
  second.writeDemoState('projects', projects => [{ id: 'outro-projeto' }, ...projects]);
  second.writeDemoState('work', work => [{ id: 'outra-tarefa', projectId: 'outro-projeto' }, ...work]);

  const previousWrites = writes;
  assert.equal(first.writeDemoChanges(read => ({
    projects: [{ id: 'novo-projeto' }, ...read('projects')],
    work: [{ id: 'nova-tarefa', projectId: 'novo-projeto' }, ...read('work')],
  })), true);
  const reloaded = openTab(storage);
  assert.equal(writes, previousWrites + 1);
  assert.ok(reloaded.readDemoState('projects').some(project => project.id === 'outro-projeto'));
  assert.ok(reloaded.readDemoState('work').some(task => task.id === 'outra-tarefa'));
  assert.equal(reloaded.readDemoState('projects')[0].id, 'novo-projeto');
  assert.equal(reloaded.readDemoState('work')[0].projectId, 'novo-projeto');
  assert.equal(first.writeDemoChanges(read => read('projects').some(project => project.id === 'novo-projeto') ? null : {}), false);
  assert.equal(writes, previousWrites + 1);
});

test('JSON ilegível recupera os dados iniciais e uma falha de escrita preserva a edição em memória', () => {
  const storage = {
    getItem: () => '{ JSON interrompido',
    setItem: () => { throw new Error('Quota de teste'); },
  };
  const tab = openTab(storage);
  assert.equal(tab.readDemoState('companies')[0].id, fixture.data.companies[0].id);
  tab.writeDemoState('warningDays', 10);
  assert.equal(tab.readDemoState('warningDays'), 10);
  assert.equal(tab.demoStorageFailed(), true);
});

test('edições de projeto e tarefa preservam os vínculos e detectam conflito no mesmo campo', () => {
  const { editWorkRecord } = loadWorkModel();

  let raw = null;
  const storage = { getItem: () => raw, setItem: (_key, value) => { raw = value; } };
  const first = openTab(storage);
  const second = openTab(storage);
  const project = first.readDemoState('projects')[0];
  const task = first.readDemoState('work').find(item => item.projectId === project.id);
  assert.ok(task);

  second.writeDemoState('work', records => records.map(item =>
    item.id === task.id ? { ...item, status: 'Concluído' } : item));
  first.writeDemoChanges(read => {
    const updated = editWorkRecord(read('work'), task, { title: 'Tarefa revisada', status: task.status });
    assert.equal(updated.result, 'saved');
    return { work: updated.records };
  });
  first.writeDemoChanges(read => {
    const updated = editWorkRecord(read('projects'), project, { name: 'Projeto revisado', due: '2027-02-01' });
    assert.equal(updated.result, 'saved');
    return { projects: updated.records };
  });

  const reloaded = openTab(storage);
  const savedProject = reloaded.readDemoState('projects').find(item => item.id === project.id);
  const savedTask = reloaded.readDemoState('work').find(item => item.id === task.id);
  assert.equal(savedProject.name, 'Projeto revisado');
  assert.equal(savedProject.due, '2027-02-01');
  assert.equal(savedTask.title, 'Tarefa revisada');
  assert.equal(savedTask.status, 'Concluído');
  assert.equal(savedTask.projectId, project.id);
  assert.equal(savedTask.company, task.company);
  assert.equal(editWorkRecord([savedTask], task, { title: 'Outra edição' }).result, 'conflict');
});

test('histórico registra apenas campos alterados e é salvo junto com a tarefa', () => {
  const { editWorkRecord, workHistoryEntry } = loadWorkModel();
  let raw = null;
  let writes = 0;
  const storage = {
    getItem: () => raw,
    setItem: (_key, value) => { raw = value; writes++; },
  };
  const tab = openTab(storage);
  const original = tab.readDemoState('work')[0];
  const event = { id: 'evento-ficticio', at: '2026-12-21T12:00:00Z', author: 'Pessoa fictícia', description: 'Tarefa atualizada' };

  function update(title) {
    return tab.writeDemoChanges(read => {
      const updated = editWorkRecord(read('work'), original, { title, due: original.due });
      if (updated.result !== 'saved') return null;
      return {
        work: updated.records,
        workHistory: [workHistoryEntry(updated.record, event, updated.changes), ...read('workHistory')],
      };
    });
  }

  assert.equal(update('Tarefa atualizada no teste'), true);
  assert.equal(update('Tarefa atualizada no teste'), false);
  assert.equal(update('Alteração usando edição antiga'), false);
  assert.equal(writes, 1);

  const reloaded = openTab(storage);
  const [entry] = reloaded.readDemoState('workHistory');
  assert.equal(entry.recordId, original.id);
  assert.equal(entry.projectId, original.projectId);
  assert.equal(entry.author, event.author);
  assert.equal(entry.at, event.at);
  assert.equal(entry.changes.length, 1);
  assert.equal(entry.changes[0].field, 'title');
  assert.equal(entry.changes[0].before, original.title);
  assert.equal(entry.changes[0].after, reloaded.readDemoState('work')[0].title);
});
