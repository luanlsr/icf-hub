import type { Metadata } from 'next';
import './globals.css';
import './hub-motion.css';
import './hub-studio.css';
import PwaRegister from './pwa-register';
import { CookieConsent } from './cookie-consent';
export const metadata: Metadata = { title: 'ICF Hub | iLimit', description: 'Protótipo do ICF Hub, plataforma da iLimit baseada na metodologia ICF.', manifest: '/manifest.webmanifest', applicationName: 'ICF Hub', appleWebApp: { capable: true, title: 'ICF Hub', statusBarStyle: 'black-translucent' }, icons: { icon: '/icons/ilimit.svg', apple: '/icons/ilimit-180.png' } };
export const viewport = { themeColor: '#00002D', width: 'device-width', initialScale: 1, viewportFit: 'cover' };
export default function RootLayout({children}:{children:React.ReactNode}) {
  return (
    <html lang="pt-BR">
      {/* Browser extensions can add body attributes such as cz-shortcut-listen before hydration. */}
      <body suppressHydrationWarning>
        <PwaRegister />
        {children}
        <CookieConsent />
      </body>
    </html>
  );
}
