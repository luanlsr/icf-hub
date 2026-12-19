import type { Metadata } from 'next';
import Link from 'next/link';
import { controller, dpo, legalBases, processingActivities, processors, responseDeadlineDays, rightsPage, subjectRights } from '@/lib/legal';
import { Email, FictitiousNote, LegalShell, Pending } from '../legal-shell';

export const metadata: Metadata = { title: 'Política de Privacidade | ICF Hub', description: 'Como o ICF Hub, da iLimit, trata dados pessoais conforme a LGPD.' };

export default function PrivacyPage() {
  return <LegalShell document="privacy" title="Política de Privacidade" intro="Esta política explica, em linguagem direta, quais dados pessoais o ICF Hub trata, para quê, com qual base legal, por quanto tempo, com quem compartilha e como você exerce seus direitos, conforme a Lei Geral de Proteção de Dados Pessoais (Lei nº 13.709/2018, LGPD).">
    <h2 id="quem-somos">1. Quem é responsável pelos seus dados</h2>
    <p>O ICF Hub é uma plataforma da <strong>{controller.brand}</strong>, razão social <Pending value={controller.legalName} />, CNPJ <Pending value={controller.cnpj} />, com sede em <Pending value={controller.address} />.</p>
    <FictitiousNote />
    <p>A iLimit atua em dois papéis, e isso muda quem responde por cada dado:</p>
    <ul>
      <li><strong>Controladora</strong> (art. 5º, VI) dos dados de cadastro, acesso, segurança, faturamento, suporte e comunicações comerciais. Aqui a iLimit decide como os dados são tratados.</li>
      <li><strong>Operadora</strong> (art. 5º, VII) dos dados que a sua empresa insere na plataforma, como indicadores, diagnósticos, planos de ação, evidências e nomes de colaboradores. Nesses casos a empresa cliente é a controladora, e a iLimit trata os dados conforme as instruções dela (art. 39). Pedidos sobre esses dados devem ser feitos primeiro à empresa, e nós a apoiamos na resposta.</li>
    </ul>

    <h2 id="encarregado">2. Encarregado pelo tratamento de dados (DPO)</h2>
    <p>{dpo.note} Fale com o encarregado: <strong><Pending value={dpo.name} /></strong>, e-mail <Email value={dpo.email} />. Você também pode usar a <Link href={rightsPage.path}>{rightsPage.title}</Link>.</p>
    <FictitiousNote />

    <h2 id="dados">3. Quais dados tratamos, para quê e com qual base legal</h2>
    <p>Tratamos apenas os dados necessários para cada finalidade (princípios da finalidade, adequação e necessidade, art. 6º). O ICF Hub não foi feito para tratar dados pessoais sensíveis (art. 5º, II) nem dados de crianças e adolescentes. Não insira esse tipo de dado na plataforma.</p>
    <div className="legal-table-wrap"><table className="legal-table">
      <thead><tr><th scope="col">Atividade</th><th scope="col">Dados</th><th scope="col">Finalidade</th><th scope="col">Base legal</th><th scope="col">Retenção</th></tr></thead>
      <tbody>{processingActivities.map(item => <tr key={item.id}>
        <th scope="row">{item.name}{item.role === 'processor' && <small> · iLimit como operadora</small>}</th>
        <td>{item.data.join(', ')}</td>
        <td>{item.purpose}</td>
        <td>{legalBases[item.basis]}{item.basisNote && <small>{item.basisNote}</small>}</td>
        <td>{item.retention}</td>
      </tr>)}</tbody>
    </table></div>

    <h2 id="origem">4. De onde vêm os dados</h2>
    <p>Do próprio titular, ao criar a conta ou preencher formulários; da empresa cliente, que cadastra usuários e insere dados de gestão; e gerados automaticamente pelo uso, como registros de acesso. Não compramos bases de dados.</p>

    <h2 id="compartilhamento">5. Com quem compartilhamos</h2>
    <p>Não vendemos dados pessoais. Compartilhamos somente o necessário com:</p>
    <ul>
      <li><strong>Fornecedores que operam a plataforma</strong> (suboperadores), sob contrato com obrigações de confidencialidade e segurança:</li>
    </ul>
    <div className="legal-table-wrap"><table className="legal-table">
      <thead><tr><th scope="col">Fornecedor</th><th scope="col">Serviço</th><th scope="col">Localização</th><th scope="col">Situação</th></tr></thead>
      <tbody>{processors.map(item => <tr key={item.name}><th scope="row">{item.name}</th><td>{item.service}</td><td>{item.country}</td><td>{item.status}</td></tr>)}</tbody>
    </table></div>
    <ul>
      <li><strong>A empresa cliente à qual você está vinculado</strong>, que administra os acessos e vê os dados da própria empresa.</li>
      <li><strong>Consultores da iLimit</strong> designados para acompanhar a sua empresa, com acesso limitado ao necessário.</li>
      <li><strong>Autoridades públicas</strong>, quando houver obrigação legal ou ordem judicial.</li>
    </ul>

    <h2 id="internacional">6. Transferência internacional</h2>
    <p>Alguns fornecedores armazenam ou processam dados fora do Brasil, principalmente nos Estados Unidos. Essas transferências se apoiam nas cláusulas-padrão contratuais aprovadas pela ANPD (art. 33, II, e Resolução CD/ANPD nº 19/2024) ou em outro mecanismo previsto no art. 33. Sempre que possível, escolhemos regiões de armazenamento no Brasil.</p>

    <h2 id="retencao">7. Por quanto tempo guardamos</h2>
    <p>Guardamos os dados pelo tempo da finalidade e pelos prazos legais indicados na tabela acima. Ao fim, eliminamos ou anonimizamos (art. 16). Podemos conservar dados para cumprir obrigação legal, para exercício regular de direitos em processos ou de forma anonimizada para estatísticas. Ao término do contrato, a empresa cliente pode exportar seus dados antes da eliminação.</p>

    <h2 id="direitos">8. Seus direitos</h2>
    <p>Você pode, gratuitamente, a qualquer momento:</p>
    <ul>{subjectRights.map(item => <li key={item.id}>{item.label} <small>({item.article})</small></li>)}</ul>
    <p>Faça seu pedido na <Link href={rightsPage.path}>{rightsPage.title}</Link>, pela área <em>Privacidade e governança</em> dentro da plataforma, ou pelo e-mail <Email value={controller.privacyEmail} />. Podemos pedir informações para confirmar a sua identidade, para proteger você. Respondemos em até {responseDeadlineDays} dias. Se o pedido for sobre dados que a sua empresa inseriu, nós o encaminhamos a ela. Você também pode peticionar à Autoridade Nacional de Proteção de Dados (ANPD) em <a href="https://www.gov.br/anpd" rel="noreferrer" target="_blank">gov.br/anpd</a>.</p>
    <FictitiousNote />

    <h2 id="consentimento">9. Consentimento e como revogá-lo</h2>
    <p>Quando a base legal é o consentimento, como cookies não necessários e comunicações de marketing, ele é opcional e você pode revogá-lo a qualquer momento, pelo mesmo caminho em que deu: o link <em>Preferências de cookies</em> no rodapé, o link de descadastro nos e-mails ou a área <em>Privacidade e governança</em>. A revogação não afeta o que foi feito antes dela. Não consentir não impede o uso do serviço contratado.</p>

    <h2 id="seguranca">10. Segurança</h2>
    <p>Adotamos medidas técnicas e administrativas para proteger os dados (art. 46), entre elas: tráfego criptografado (HTTPS/TLS), senhas guardadas apenas como hash, sessões assinadas e inacessíveis a scripts, isolamento dos dados de cada empresa, controle de acesso por perfil com o mínimo necessário, acesso de suporte só com autorização temporária do cliente, trilha de auditoria e cópias de segurança.</p>

    <h2 id="incidentes">11. Incidentes de segurança</h2>
    <p>Se ocorrer um incidente que possa trazer risco ou dano relevante aos titulares, comunicaremos a ANPD e as pessoas afetadas em até 3 dias úteis do conhecimento, como determina o art. 48 da LGPD e a Resolução CD/ANPD nº 15/2024, e informaremos as medidas tomadas.</p>

    <h2 id="decisoes">12. Decisões automatizadas e inteligência artificial</h2>
    <p>Pontuações de maturidade, recomendações e análises do ICF Coach são apoio à decisão e não substituem a análise humana. Você pode pedir a revisão de qualquer decisão tomada unicamente com base em tratamento automatizado e informações sobre os critérios usados (art. 20). Dados de clientes não são usados para treinar modelos de terceiros.</p>

    <h2 id="cookies">13. Cookies</h2>
    <p>Veja a <Link href="/cookies">Política de Cookies</Link> para a lista completa e para mudar suas escolhas.</p>

    <h2 id="alteracoes">14. Alterações desta política</h2>
    <p>Podemos atualizar esta política. Mudanças relevantes serão avisadas na plataforma ou por e-mail, e a versão e a data no topo serão atualizadas. Quando a mudança exigir, pediremos nova ciência ou novo consentimento.</p>
  </LegalShell>;
}
