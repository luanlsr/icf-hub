import type { AiDiagnosticNote, AiOrigin } from '@/lib/ai-preview';
import { dataTimestamp } from '@/lib/data-workspace';

export function AiOriginNotice({origin}:{origin?:AiOrigin}) {
  if(!origin) return null;
  return <details className="goal-details ai-origin"><summary>Origem revisada no ICF Coach</summary><p>Prévia local · {origin.dimension} · {origin.period} · {origin.sourceIds.length} fontes selecionadas</p><small>{origin.author} · {dataTimestamp.format(new Date(origin.at))} · Cuiabá</small><p className="helper">Conteúdo aplicado após confirmação humana. Não representa validação oficial da metodologia ICF.</p></details>;
}
export function AiDiagnosticNotes({notes}:{notes:AiDiagnosticNote[]}) {
  if(!notes.length) return null;
  return <section className="insight-panel ai-diagnostic-notes"><h2>Notas qualitativas revisadas do ICF Coach</h2><p>Registros separados das respostas do questionário e dos scores ICF.</p>{notes.map(note=><article key={note.id}><h3>{note.title}</h3><p>{note.dimension} · {note.period} · {note.scopeName}</p><p className="ai-preserve-text">{note.body}</p><AiOriginNotice origin={note.aiOrigin}/></article>)}</section>;
}
