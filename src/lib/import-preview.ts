export type ParsedFile = { headers: string[]; rows: string[][]; lineNumbers:number[] };

// This preview reads CSV locally. Limits protect the demonstration UI, not the final import service.
export const previewLimits = { bytes:2*1024*1024, rows:300 };

export function parseCsv(text: string): ParsedFile {
  const source = text.replace(/^\uFEFF/,'');
  let inHeaderQuotes = false, commas = 0, semicolons = 0;
  for (let index=0;index<source.length;index++) {
    const char = source[index];
    if (char==='"') {
      if (inHeaderQuotes&&source[index+1]==='"') index++;
      else inHeaderQuotes=!inHeaderQuotes;
    } else if (!inHeaderQuotes) {
      if (char==='\n'||char==='\r') break;
      if (char===',') commas++;
      if (char===';') semicolons++;
    }
  }
  const separator = semicolons>commas?';':',';
  const matrix: string[][] = [];
  const lineNumbers:number[] = [];
  let physicalLine = 1, rowStart = 1;
  let row: string[] = [], field = '', quoted = false, closed = false;
  function finishRow() {
    row.push(field.trim());
    if (row.some(value=>value!=='')) {matrix.push(row);lineNumbers.push(rowStart);}
    row=[];field='';closed=false;
    if (matrix.length>previewLimits.rows+1) throw new Error('A prévia aceita até 300 linhas. Separe um arquivo menor.');
  }
  for(let index=0;index<source.length;index++) {
    const char = source[index];
    if (quoted) {
      if (char==='"'&&source[index+1]==='"') {field+='"';index++;}
      else if (char==='"') {quoted=false;closed=true;}
      else {
        field+=char;
        if (char==='\n'||(char==='\r'&&source[index+1]!=='\n')) physicalLine++;
      }
    } else if (char==='"') {
      if (field.trim() || closed) throw new Error('Aspas inválidas no CSV. Revise o arquivo.');
      quoted=true;
    } else if (char===separator) {row.push(field.trim());field='';closed=false;}
    else if (char==='\n'||char==='\r') {
      if (char==='\r'&&source[index+1]==='\n') index++;
      finishRow();
      physicalLine++;
      rowStart=physicalLine;
    } else {
      if (closed&&char.trim()) throw new Error('Conteúdo inesperado após aspas no CSV.');
      field+=char;
    }
  }
  if (quoted) throw new Error('O CSV contém um campo com aspas não fechadas.');
  finishRow();
  if (matrix.length<2) throw new Error('O arquivo precisa de um cabeçalho e ao menos uma linha de dados.');
  const headers = matrix[0];
  if (headers.some(value=>!value) || new Set(headers.map(value=>value.toLocaleLowerCase('pt-BR'))).size!==headers.length) {
    throw new Error('Use cabeçalhos preenchidos e diferentes entre si.');
  }
  if (matrix.slice(1).some(values=>values.length!==headers.length)) throw new Error('Há linhas com quantidade de colunas diferente do cabeçalho.');
  return {headers,rows:matrix.slice(1),lineNumbers:lineNumbers.slice(1)};
}

export const exampleCsv = 'Indicador;Valor;Periodo\nOportunidades de exemplo;42;2026-12\nVendas de exemplo;valor inválido;2026-12\n';
