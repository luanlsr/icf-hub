import '../hub-motion.css';
import '../hub-studio.css';
import type { Metadata } from 'next';
import { accountApiConfig } from '@/lib/access-api';
import { HubAccount } from '../hub-account';
import { DemoLogin } from '../hub-demo-login';

export const metadata: Metadata = { title: 'Entrar | ICF Hub', robots: { index: false, follow: false } };

// Login em "/login". Quem já entrou é levado pelo middleware para a sua
// visão (/management ou /cliente). A página inicial "/" é a landing pública.
export default function LoginPage() {
  return accountApiConfig ? <HubAccount config={accountApiConfig} /> : <DemoLogin />;
}
