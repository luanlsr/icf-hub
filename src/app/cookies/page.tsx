import type { Metadata } from 'next';
import Link from 'next/link';
import { cookieCategories, cookieInventory, type CookieCategory } from '@/lib/legal';
import { CookiePreferencesLink } from '../cookie-consent';
import { LegalShell } from '../legal-shell';

export const metadata: Metadata = { title: 'Política de Cookies | ICF Hub', description: 'Quais cookies e armazenamentos locais o ICF Hub usa e como mudar suas escolhas.' };

export default function CookiesPage() {
  return <LegalShell document="cookies" title="Política de Cookies" intro="Cookies e armazenamento local são pequenos arquivos que o site guarda no seu navegador. Esta política lista todos os que usamos, para quê e por quanto tempo, seguindo a LGPD e o Guia Orientativo sobre Cookies da ANPD.">
    <h2>1. Suas escolhas</h2>
    <p>Na primeira visita mostramos um aviso para você escolher. Somente os itens estritamente necessários ficam ativos sem a sua permissão, porque sem eles o serviço não funciona (legítimo interesse e execução de contrato). As demais categorias usam o consentimento como base legal, começam desligadas e podem ser alteradas a qualquer momento.</p>
    <p><CookiePreferencesLink className="legal-cta" /></p>

    <h2>2. Categorias</h2>
    <ul>{(Object.keys(cookieCategories) as CookieCategory[]).map(key => <li key={key}><strong>{cookieCategories[key].label}.</strong> {cookieCategories[key].description}</li>)}</ul>

    <h2>3. Lista completa</h2>
    <div className="legal-table-wrap"><table className="legal-table">
      <thead><tr><th scope="col">Nome</th><th scope="col">Tipo</th><th scope="col">Categoria</th><th scope="col">Origem</th><th scope="col">Finalidade</th><th scope="col">Duração</th></tr></thead>
      <tbody>{cookieInventory.map(item => <tr key={item.name}><th scope="row"><code>{item.name}</code></th><td>{item.type}</td><td>{cookieCategories[item.category].label}</td><td>{item.provider}</td><td>{item.purpose}</td><td>{item.duration}</td></tr>)}</tbody>
    </table></div>
    <p>Hoje não usamos cookies de terceiros, de análise ou de publicidade. Se isso mudar, a lista acima será atualizada antes e pediremos o seu consentimento.</p>

    <h2>4. Como gerenciar pelo navegador</h2>
    <p>Você também pode bloquear ou apagar cookies nas configurações do navegador. Bloquear os necessários pode impedir o login.</p>

    <h2>5. Mais informações</h2>
    <p>Veja a <Link href="/privacidade">Política de Privacidade</Link> para saber como tratamos dados pessoais e como exercer seus direitos.</p>
  </LegalShell>;
}
