import { accountApiConfig } from '@/lib/access-api';
import { HubAccount } from './hub-account';
import { DemoLogin } from './hub-demo-login';

// Modo demonstrativo: "/" é o login. Quem já entrou é levado pelo middleware
// para a sua visão (/management ou /cliente).
export default function Home() {
  return accountApiConfig ? <HubAccount config={accountApiConfig} /> : <DemoLogin />;
}
