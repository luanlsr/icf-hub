import type { Metadata } from 'next';
import { Inter, Inter_Tight } from 'next/font/google';
import { LandingExperience } from '@/landing/LandingExperience';

const body = Inter({ subsets: ['latin'], variable: '--lp-font-body', display: 'swap' });
const display = Inter_Tight({ subsets: ['latin'], weight: ['500', '600', '700'], variable: '--lp-font-display', display: 'swap' });

export const metadata: Metadata = {
  title: 'ICF Hub | Inteligência empresarial com a metodologia ICF',
  description: 'Diagnóstico, indicadores, metas e planos de ação da sua empresa num só lugar. Conheça o ICF Hub, da iLimit.',
  // Prévia: fora dos buscadores até a aprovação do conteúdo final.
  robots: { index: false, follow: false },
};

// Página inicial: landing pública de vendas (src/landing). O login fica em /login.
export default function Home() {
  return (
    <div className={`${body.variable} ${display.variable}`}>
      <LandingExperience />
    </div>
  );
}
