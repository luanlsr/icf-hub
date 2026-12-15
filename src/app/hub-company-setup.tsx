import { useId, useState, type FormEvent } from 'react';
import type { Company } from '@/lib/mock';

export type BusinessUnit = {
  id: string;
  name: string;
  location: string;
  owner: string;
  revenue?: number[];
};
export type CompanyDetails = { objective: string; employees: number; products: number };
export const initialCompanyDetails: CompanyDetails = {
  objective: 'Melhorar previsibilidade comercial', employees: 12, products: 24,
};
export const initialBusinessUnits: BusinessUnit[] = [
  { id: 'headquarters', name: 'Matriz', location: 'Cuiabá · MT', owner: 'Luana Martins', revenue: [78,89,86,96,104,112] },
  { id: 'center', name: 'Loja Centro', location: 'Várzea Grande · MT', owner: 'Equipe comercial', revenue: [31,32,38,37,44,50] },
  { id: 'north', name: 'Loja Norte', location: 'Cuiabá · MT', owner: 'Equipe operação', revenue: [22,27,25,33,32,40] },
];

export function CompanySetup({ company, details, units, onSave, onSaveUnit }: {
  company: Company;
  details: CompanyDetails;
  units: BusinessUnit[];
  onSave: (name: string, sector: string, details: CompanyDetails) => void;
  onSaveUnit: (unit: BusinessUnit) => void;
}) {
  const [feedback, setFeedback] = useState('');
  const [addingUnit, setAddingUnit] = useState(false);
  const error = useId();
  function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const name = String(fields.get('name')??'').trim();
    const sector = String(fields.get('sector')??'').trim();
    const objective = String(fields.get('objective')??'').trim();
    const employees = Number(fields.get('employees'));
    const products = Number(fields.get('products'));
    if (!name || !sector || !objective || !Number.isSafeInteger(employees) || employees < 0 || !Number.isSafeInteger(products) || products < 0) {
      setFeedback('Preencha os dados da empresa e informe quantidades inteiras a partir de zero.');
      form.querySelector<HTMLInputElement>('input')?.focus();
      return;
    }
    onSave(name,sector,{objective,employees,products});
    setFeedback('Dados da empresa atualizados nesta sessão.');
  }
  return <div className="hub-dashboard company-setup">
    <section className="insight-panel">
      <h2>Dados da empresa</h2>
      <form className="data-form goal-form" aria-label="Editar dados da empresa" onSubmit={save} aria-describedby={error}>
        <p className="helper">Todos os campos são obrigatórios.</p>
        <div className="goal-fields">
          <label>Nome da empresa<input name="name" defaultValue={company.name} autoComplete="organization" maxLength={100} required/></label>
          <label>Segmento<input name="sector" defaultValue={company.sector} maxLength={80} required/></label>
          <label>Objetivo atual<input name="objective" defaultValue={details.objective} maxLength={200} required/></label>
          <label>Colaboradores<input name="employees" type="number" min="0" step="1" defaultValue={details.employees} required/></label>
          <label>Produtos<input name="products" type="number" min="0" step="1" defaultValue={details.products} required/></label>
        </div>
        <button type="submit" className="primary-button">Salvar dados da empresa</button>
        <p role="status" id={error} className="goal-feedback">{feedback}</p>
      </form>
    </section>
    <section className="insight-panel">
      <header className="insight-heading">
        <div><h2>Matriz e filiais</h2><p>{units.length} unidades · dados demonstrativos</p></div>
        <button type="button" className="secondary-button" aria-expanded={addingUnit} aria-controls="new-unit"
          onClick={()=>setAddingUnit(!addingUnit)}>{addingUnit?'Cancelar cadastro':'Adicionar filial'}</button>
      </header>
      {addingUnit&&<div id="new-unit"><UnitForm units={units} onSave={unit=>{onSaveUnit(unit);setAddingUnit(false);}}/></div>}
      <ul className="business-units">
        {units.map(unit=><li key={unit.id}>
          <details className="goal-details">
            <summary>{unit.name} · {unit.location}</summary>
            <UnitForm unit={unit} units={units} onSave={onSaveUnit}/>
          </details>
        </li>)}
      </ul>
    </section>
  </div>;
}

function UnitForm({ unit, units, onSave }: {
  unit?: BusinessUnit;
  units: BusinessUnit[];
  onSave: (unit: BusinessUnit) => void;
}) {
  const [feedback, setFeedback] = useState('');
  const [nameError, setNameError] = useState(false);
  const error = useId();
  function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const fields = new FormData(form);
    const name = String(fields.get('name')??'').trim();
    const location = String(fields.get('location')??'').trim();
    const owner = String(fields.get('owner')??'').trim();
    const reserved = name.toLocaleLowerCase('pt-BR')==='todas as unidades';
    const duplicate = units.some(item=>item.id!==unit?.id&&item.name.toLocaleLowerCase('pt-BR')===name.toLocaleLowerCase('pt-BR'));
    if (!name || reserved || duplicate) {
      setNameError(true);
      setFeedback('Informe um nome de unidade único e diferente de “Todas as unidades”.');
      form.querySelector<HTMLInputElement>('input[name="name"]')?.focus();
      return;
    }
    if (!location || !owner) {
      setFeedback('Preencha a localização e o responsável.');
      return;
    }
    onSave({...unit,id:unit?.id??crypto.randomUUID(),name,location,owner});
    setNameError(false);
    setFeedback('Unidade salva nesta sessão.');
  }
  return <form className="data-form goal-form" aria-label={unit?`Editar unidade ${unit.name}`:'Cadastrar filial'} onSubmit={save}>
    <p className="helper">Todos os campos são obrigatórios.</p>
    <div className="goal-fields">
      <label>Nome da unidade<input name="name" defaultValue={unit?.name} maxLength={80} required
        aria-invalid={nameError} aria-describedby={nameError?error:undefined}
        onInput={()=>{setNameError(false);setFeedback('');}}/></label>
      <label>Localização<input name="location" defaultValue={unit?.location} maxLength={120} required/></label>
      <label>Responsável<input name="owner" defaultValue={unit?.owner} maxLength={80} required/></label>
    </div>
    <button type="submit" className="secondary-button">{unit?'Salvar unidade':'Cadastrar filial'}</button>
    <p role="status" id={error} className="goal-feedback">{feedback}</p>
  </form>;
}
