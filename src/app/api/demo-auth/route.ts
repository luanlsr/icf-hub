import { NextResponse } from 'next/server';
import { demoHome, demoSessionCookie, demoSessionMaxAge, findDemoAccount, signDemoSession } from '@/lib/demo-session';

export async function POST(request: Request) {
  const body = await request.json().catch(() => null) as { email?: unknown; password?: unknown } | null;
  const session = typeof body?.email === 'string' && typeof body.password === 'string'
    ? findDemoAccount(body.email, body.password)
    : null;
  if (!session) {
    return NextResponse.json({ error: 'E-mail ou senha não conferem com uma conta de demonstração.' }, { status: 401 });
  }
  const response = NextResponse.json({ redirectTo: demoHome[session.role] });
  response.cookies.set(demoSessionCookie, await signDemoSession(session), {
    httpOnly: true,
    sameSite: 'lax',
    secure: process.env.NODE_ENV === 'production',
    path: '/',
    maxAge: demoSessionMaxAge,
  });
  return response;
}

export async function DELETE() {
  const response = NextResponse.json({ redirectTo: '/' });
  response.cookies.delete(demoSessionCookie);
  return response;
}
