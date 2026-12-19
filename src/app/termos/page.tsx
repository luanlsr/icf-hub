import type { Metadata } from 'next';
import Link from 'next/link';
import { controller } from '@/lib/legal';
import { Email, FictitiousNote, LegalShell, Pending } from '../legal-shell';

export const metadata: Metadata = { title: 'Termos de Uso | ICF Hub', description: 'Condições de uso da plataforma ICF Hub, da iLimit.' };

export default function TermsPage() {
  return <LegalShell document="terms" title="Termos de Uso" intro="Estes termos regulam o uso do ICF Hub. Ao acessar a plataforma você declara que leu e concorda com eles. O contrato comercial firmado entre a iLimit e a sua empresa prevalece sobre estes termos no que for diferente.">
    <h2>1. Partes e definições</h2>
    <p>O ICF Hub é oferecido pela <strong>{controller.brand}</strong> (<Pending value={controller.legalName} />, CNPJ <Pending value={controller.cnpj} />). <strong>Cliente</strong> é a empresa que contrata a plataforma. <strong>Usuário</strong> é a pessoa autorizada pelo Cliente ou pela iLimit a acessar o ICF Hub. <strong>ICF</strong> é a metodologia de diagnóstico e gestão da iLimit.</p>
    <FictitiousNote />

    <h2>2. O serviço</h2>
    <p>O ICF Hub reúne diagnóstico empresarial pela metodologia ICF, indicadores, metas, planos de ação, evidências, gamificação e recursos de apoio à decisão. Pontuações, rankings, XP e recomendações são instrumentos de gestão e não constituem garantia de resultado, nem consultoria jurídica, contábil ou financeira.</p>
    <p>Funcionalidades marcadas como prévia, demonstração ou roadmap podem mudar ou deixar de existir. O ambiente de demonstração usa somente dados fictícios.</p>

    <h2>3. Conta e acesso</h2>
    <ul>
      <li>O acesso é pessoal e intransferível. Mantenha a senha em sigilo e avise a iLimit sobre qualquer uso não autorizado.</li>
      <li>O Cliente é responsável por cadastrar, revisar e remover os seus usuários e por definir o que cada um pode ver.</li>
      <li>Acesso de suporte da iLimit aos dados do Cliente só ocorre com autorização temporária registrada na plataforma.</li>
    </ul>

    <h2>4. Uso permitido</h2>
    <p>Você se compromete a não:</p>
    <ul>
      <li>inserir dados pessoais sensíveis, dados de crianças e adolescentes ou dados de terceiros sem base legal para isso;</li>
      <li>tentar acessar dados de outras empresas, contornar controles de acesso ou testar vulnerabilidades sem autorização escrita;</li>
      <li>copiar, revender ou fazer engenharia reversa da plataforma ou da metodologia ICF;</li>
      <li>usar o serviço para fins ilícitos, discriminatórios ou que violem direitos de terceiros.</li>
    </ul>

    <h2>5. Dados do Cliente e proteção de dados</h2>
    <p>Os dados que o Cliente insere continuam sendo do Cliente. Para esses dados, o Cliente é o controlador e garante ter base legal para tratá-los e para compartilhá-los com a iLimit, que atua como operadora e segue as instruções do Cliente, nos termos da LGPD e do acordo de tratamento de dados que integra o contrato. Os demais tratamentos estão descritos na <Link href="/privacidade">Política de Privacidade</Link>.</p>
    <p>Ao fim do contrato, o Cliente pode exportar seus dados. Depois do prazo previsto na Política de Privacidade, os dados são eliminados ou anonimizados, salvo obrigação legal de guarda.</p>

    <h2>6. Propriedade intelectual</h2>
    <p>A plataforma, a marca ICF Hub, a metodologia ICF, os textos, o design e o software pertencem à iLimit ou aos seus licenciadores. O contrato concede ao Cliente uma licença de uso limitada, não exclusiva e intransferível pelo período contratado.</p>

    <h2>7. Disponibilidade e suporte</h2>
    <p>Trabalhamos para manter o serviço disponível e seguro, mas podem ocorrer interrupções para manutenção ou por fatores fora do nosso controle. Níveis de serviço específicos, quando houver, constam do contrato.</p>

    <h2>8. Responsabilidade</h2>
    <p>Cada parte responde pelos danos que causar, nos limites da lei e do contrato. A iLimit não responde por decisões de negócio tomadas pelo Cliente com base nas análises da plataforma, nem por dados inseridos de forma incorreta pelo Cliente.</p>

    <h2>9. Suspensão e encerramento</h2>
    <p>O acesso pode ser suspenso em caso de violação destes termos, risco à segurança ou inadimplência, com aviso sempre que possível. O Cliente pode encerrar o uso conforme o contrato.</p>

    <h2>10. Alterações</h2>
    <p>Podemos atualizar estes termos. Mudanças relevantes serão avisadas com antecedência na plataforma e a nova versão poderá exigir nova ciência.</p>

    <h2>11. Lei e foro</h2>
    <p>Aplica-se a lei brasileira. Fica eleito o foro da comarca de <Pending value={controller.forum} />, salvo disposição legal em contrário.</p>
    <FictitiousNote />

    <h2>12. Contato</h2>
    <p>Dúvidas sobre estes termos: <Email value={controller.supportEmail} />. Sobre privacidade: <Email value={controller.privacyEmail} />.</p>
    <FictitiousNote />
  </LegalShell>;
}
