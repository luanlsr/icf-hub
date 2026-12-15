# Épico 1 — Acessos e suporte temporário

## Entrega

O frontend do Épico 1 agora reúne configuração da empresa, filiais, usuários, convites, escopos e suporte temporário no fluxo de Estrutura da empresa.

### História 1.6

- Usuários fictícios exibem nome, e-mail, role, filiais autorizadas e status.
- O convite valida e-mail, role, ao menos uma filial e validade futura.
- As roles demonstrativas são Administrador, Gestor, Analista e Visualizador.
- O usuário administrador pode suspender e reativar membros na sessão.
- Convites pendentes ficam visíveis com role e validade.

### História 1.8

- O administrador pode conceder suporte temporário com escopo de empresa, estrutura, dados ou governança.
- A justificativa e a data de expiração são obrigatórias.
- O acesso pode ser revogado na própria tela.
- As notificações demonstrativas registram criação e revogação.

## Arquivos

- src/app/hub-access.tsx
- src/app/page.tsx
- src/app/hub-studio.css

## Validação

- TypeScript passou com node_modules/.bin/tsc --noEmit.
- Build de produção passou com npm run build.
- O build continua emitindo o aviso preexistente do binário nativo SWC do Windows.
- O ESLint independente continua bloqueado pela dependência estraverse ausente no ambiente.
- O fluxo local é demonstrativo e usa useState. Convites, roles, expiração, suspensão, revogação, tenant e autorização server-side ainda precisam ser persistidos e validados no backend.

## Próximo passo

Completar o restante da experiência do Épico 1 com uma visão de pendências do onboarding e estados de ausência de dados. Depois disso, iniciar a fundação do backend com tenant, membership, role, escopo de filial e testes de isolamento antes de aceitar dados reais.
