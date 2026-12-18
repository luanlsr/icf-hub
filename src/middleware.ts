import { NextResponse, type NextRequest } from 'next/server';
import { demoHome, demoSessionCookie, verifyDemoSession, type DemoRole } from '@/lib/demo-session';

// Regras de acesso do modo demonstrativo (no modo conectado a API decide).
// /management: somente admin. /cliente: somente usuário de empresa.
// Sem sessão válida, qualquer rota protegida volta para o login em "/login".
// A página inicial "/" é a landing pública e fica fora destas regras.
const required: Record<string, DemoRole> = { '/management': 'admin', '/cliente': 'user' };
const loginPath = '/login';

export async function middleware(request: NextRequest) {
  if (process.env.NEXT_PUBLIC_DATA_MODE === 'api') return NextResponse.next();
  const { pathname } = request.nextUrl;
  const session = await verifyDemoSession(request.cookies.get(demoSessionCookie)?.value);
  const area = Object.keys(required).find(path => pathname === path || pathname.startsWith(`${path}/`));

  if (!area) {
    // Página de login: quem já entrou vai direto para a sua visão.
    return session ? NextResponse.redirect(new URL(demoHome[session.role], request.url)) : NextResponse.next();
  }
  if (!session) {
    const response = NextResponse.redirect(new URL(loginPath, request.url));
    response.cookies.delete(demoSessionCookie);
    return response;
  }
  if (session.role !== required[area]) {
    return NextResponse.redirect(new URL(demoHome[session.role], request.url));
  }
  return NextResponse.next();
}

export const config = {
  runtime: 'nodejs',
  matcher: ['/login', '/management/:path*', '/cliente/:path*'],
};
