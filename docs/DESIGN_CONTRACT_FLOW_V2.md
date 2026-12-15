# ICF Hub — Contrato visual Flow v2

## Direção

O frontend deixa de se comportar como um CRM genérico e passa a representar o fluxo de evolução da empresa: perceber, escolher, agir e aprender.

Nome de trabalho: **ICF Flow Command Center**.

## Intocável

- ICF Hub é o produto; ICF é a metodologia; iLimit é a gestora.
- A interface deve funcionar primeiro com dados fictícios e estados simulados.
- Maturidade, performance e XP continuam sendo conceitos separados.
- O usuário da empresa conduz o processo sozinho; apoio consultivo é opcional.
- Acento visual amarelo-dourado, com mint e coral apenas como sinais auxiliares.
- Não exibir dados reais de clientes em demonstrações.

## O que foi removido

- Grade de três KPIs como elemento principal da home.
- Aparência de pipeline, carteira comercial ou painel administrativo genérico.
- Hierarquia baseada apenas em cartões iguais e tabelas.
- Linguagem de “controle” como centro da experiência.

## Princípios da nova experiência

1. **Fluxo antes de inventário:** mostrar o próximo avanço antes de listar registros.
2. **Sinais antes de números:** números precisam de contexto, origem e limitação.
3. **Uma decisão por vez:** cada tela deve conduzir a uma ação compreensível.
4. **Visual vivo, não barulhento:** animações curtas, progressivas e respeitando `prefers-reduced-motion`.
5. **Mobile como aplicativo:** navegação inferior, áreas de toque confortáveis e conteúdo em camadas.

## Vocabulário visual

- Fundo Graphite escuro com textura de grade discreta.
- Acento ouro para direção e foco.
- Mint para avanço/clareza.
- Coral para atenção, nunca como erro alarmista.
- Órbita, constelação, trilha e sinais como metáforas recorrentes.
- Bordas finas e superfícies profundas; cards só quando agruparem uma decisão.

## Estados obrigatórios

- Carregamento progressivo com skeleton.
- Dados insuficientes explicitamente identificados.
- Ação primária com resultado visual.
- Demonstração sem autenticação, integrações ou score oficial.
- Redução de movimento para usuários que solicitarem no sistema operacional.

## Limite desta versão

Este contrato orienta o frontend demonstrável. Não define fórmula ICF, pesos, regras de acesso, endpoints ou persistência.
