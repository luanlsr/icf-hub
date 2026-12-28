import type { Metadata } from 'next';
import localFont from 'next/font/local';
import { LandingExperience } from '@/landing/LandingExperience';

const body = localFont({ src: '../landing/fonts/Inter.woff2', weight: '100 900', variable: '--lp-font-body', display: 'swap' });
const display = localFont({ src: '../landing/fonts/InterTight.woff2', weight: '500 700', variable: '--lp-font-display', display: 'swap' });

export const metadata: Metadata = {
  title: 'ICF Hub | Inteligência empresarial com a metodologia ICF',
  description: 'Diagnóstico, indicadores, metas e planos de ação da sua empresa num só lugar. Conheça o ICF Hub, da iLimit.',
  robots: process.env.VERCEL_ENV === 'preview' ? { index: false, follow: false } : { index: true, follow: true },
};

// Página inicial: landing pública de vendas (src/landing). O login fica em /login.
export default function Home() {
  return (
    <div className={`${body.variable} ${display.variable}`}>
      <LandingExperience />
    </div>
  );
}
